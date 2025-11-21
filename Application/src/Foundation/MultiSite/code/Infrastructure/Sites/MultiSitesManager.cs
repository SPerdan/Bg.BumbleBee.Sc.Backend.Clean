using Sitecore;
using Sitecore.Configuration;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.Data.Managers;
using Sitecore.Diagnostics;
using Sitecore.Pipelines.HttpRequest;
using Sitecore.Publishing;
using Sitecore.SecurityModel;
using Sitecore.Sites;
using Sitecore.Web;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Xml;
using Constants = BG.Foundation.MultiSite.Constants;

namespace BG.Foundation.Multisite.Infrastructure.Sites
{
    public class MultiSitesManager
    {
        private static readonly string PreviewPrefix = Settings.GetSetting(Constants.Settings.PreviewPrefix, Constants.Fields.HostNamePrefix);

        private static readonly bool IsContentDelivery = ConfigurationManager
            .AppSettings[BumbleBeeScSettings.Constants.SitecoreConfigurationSettings.DefineRole]
            .Contains(BumbleBeeScSettings.Constants.SitecoreTerms.ContentDelivery);

        private static readonly Database ContentDatabase =
            ConfigurationManager.AppSettings[BumbleBeeScSettings.Constants.SitecoreConfigurationSettings.DefineRole].Contains(BumbleBeeScSettings.Constants.SitecoreTerms.ContentDelivery)
                ? Factory.GetDatabase(BumbleBeeScSettings.Constants.SitecoreTerms.Web)
                : Factory.GetDatabase(Settings.GetSetting(Constants.Items.MultiSitesContentDatabase, BumbleBeeScSettings.Constants.SitecoreTerms.Master));

        private static readonly bool UseRegionalIsoCodeForEnglish = Settings.GetBoolSetting(nameof(UseRegionalIsoCodeForEnglish), true);
        private static readonly string[] SystemSitesNames = {
              Constants.Sites.Website,
              Constants.Sites.Scheduler,
              Constants.Sites.System,
              Constants.Sites.Publisher
        };

        private static bool _isFirstScan = true;

        public static Item SiteDefinitionsRoot => ContentDatabase.Items[Constants.Items.Sites];

        public static Item[] GetSiteDefinitions()
        {
            return SiteDefinitionsRoot != null ? SiteDefinitionsRoot.Children.Where(site => site.TemplateName == Constants.KeyWords.SiteDefinitionTemplateName || site.TemplateName == Constants.KeyWords.SiteReferenceTemplateName).ToArray() : Array.Empty<Item>();
        }

        public static Item[] GetSystemSiteDefinitions()
        {
            return GetSiteDefinitions().Where(siteDefinition => SystemSitesNames.Contains(siteDefinition.Name)).ToArray();
        }

        public static Hashtable SitesOrders { get; } = new Hashtable();

        public static void Flush()
        {
            _isFirstScan = true;
        }

        public static Handle PublishSites(List<Database> publishingTargets)
        {
            try
            {
                var database = Factory.GetDatabase(BumbleBeeScSettings.Constants.SitecoreTerms.Master);
                var obj = database.GetItem(SiteDefinitionsRoot.ID);
                var languages = LanguageManager.GetLanguages(database);
                return PublishManager.PublishItem(obj, publishingTargets.ToArray(), languages.ToArray(), true, true);
            }
            catch (Exception ex)
            {
                Log.Error("Multisites Manager exception", ex, new object());
                return null;
            }
        }

        public static void ArrangeSitesContext(Item[] newItem = null)
        {
            if (newItem != null)
            {
                var moveUpSteps = GetSystemSiteDefinitions().Length;
                for (var i = 0; i < moveUpSteps; i++)
                {
                    Sitecore.Shell.Framework.Items.MoveUp(newItem);
                }
            }

            SitesOrders.Clear();
            foreach (var siteDefinition in GetSiteDefinitions())
            {
                var order = siteDefinition["__Sortorder"];
                SitesOrders[siteDefinition.Name] = MainUtil.GetInt(order, 0);
                if (siteDefinition[Constants.Fields.DisablePreview] != "1")
                {
                    SitesOrders[Constants.Fields.PreviewPrefix + siteDefinition.Name] = MainUtil.GetInt(order, 0) + 1;
                }
            }

            lock (SiteContextFactory.Sites)
                SiteContextFactory.Sites.Sort(new SiteComparer());
        }

        public static void Process(HttpRequestArgs args)
        {
            using (new SecurityDisabler())
            {
                if (!_isFirstScan)
                    return;
                AddCustomSites();
                ArrangeSitesContext();
                lock (SiteContextFactory.Sites)
                {
                    foreach (var site in SiteContextFactory.Sites)
                        Log.Info("The site name:  " + site.Name, new object());
                }
                _isFirstScan = false;
            }
        }

        private static void AddCustomSites()
        {
            using (new SecurityDisabler())
            {
                lock (SiteContextFactory.Sites)
                {
                    foreach (var siteDefinition in GetSiteDefinitions())
                    {
                        if (!string.Equals(siteDefinition.TemplateName, Constants.KeyWords.SiteDefinitionTemplateName))
                            continue;

                        foreach (var site in SiteContextFactory.Sites.Where(site => string.Equals(site.Name.ToLower(), siteDefinition[Constants.KeyWords.Name].ToLower())).ToList())
                        {
                            SiteContextFactory.Sites.Remove(site);
                        }

                        if (!SiteContextFactory.Sites.Any(site => string.Equals(site.Name, siteDefinition[Constants.KeyWords.Name], StringComparison.CurrentCultureIgnoreCase)))
                        {
                            var siteInfo = CreateSiteInfo(siteDefinition, false);
                            SiteContextFactory.Sites.Add(siteInfo);
                        }

                        if (SiteContextFactory.Sites.Any(site => string.Equals(Constants.Fields.PreviewPrefix + siteDefinition[Constants.KeyWords.Name], site.Name, StringComparison.CurrentCultureIgnoreCase)))
                        {
                            continue;
                        }

                        if (!IsContentDelivery && siteDefinition[Constants.Fields.DisablePreview] != "1")
                        {
                            var previewSiteInfo = CreateSiteInfo(siteDefinition, true);
                            SiteContextFactory.Sites.Add(previewSiteInfo);
                        }
                    }
                }
            }
        }

        private static SiteInfo CreateSiteInfo(Item item, bool preview)
        {
            var doc = new XmlDocument();
            var stringWriter = new StringWriter();
            var writer = new XmlTextWriter(stringWriter);
            writer.WriteStartElement(Constants.KeyWords.Site);
            ConvertSection(item, item.Template.GetSection(Constants.KeyWords.Data), writer, preview);
            ConvertSection(item, item.Template.GetSection(Constants.KeyWords.Caching), writer, false);
            ConvertSection(item, item.Template.GetSection(Constants.KeyWords.Additional), writer, false);
            ConvertSection(item, item.Template.GetSection(Constants.KeyWords.Options), writer, preview);
            AddCustomAttributes(item, writer);
            writer.WriteEndElement();
            doc.LoadXml(stringWriter.GetStringBuilder().ToString());
            FormatSiteInfo(doc);
            return new SiteInfo(doc.DocumentElement);
        }

        private static void FormatSiteInfo(XmlDocument doc)
        {
            if (doc.DocumentElement?.Attributes[Constants.KeyWords.StartItem] == null || doc.DocumentElement.Attributes[Constants.KeyWords.RootPath] == null)
                return;
            var innerText1 = doc.DocumentElement.Attributes[Constants.KeyWords.StartItem].InnerText;
            var innerText2 = doc.DocumentElement.Attributes[Constants.KeyWords.RootPath].InnerText;
            if (innerText1.Length <= 0 || innerText2.Length <= 0)
                return;

            var startIndex = innerText1.IndexOf(innerText2.Trim(), StringComparison.Ordinal);
            if (startIndex != 0)
                return;

            var str = innerText1.Remove(startIndex, innerText2.Length);
            doc.DocumentElement.Attributes[Constants.KeyWords.StartItem].InnerText = str;
        }

        private static void AddCustomAttributes(Item item, XmlTextWriter writer)
        {
            if (!item.HasChildren)
                return;
            foreach (Item child in item.Children)
            {
                Field field = child.Fields[Constants.KeyWords.Value];
                if (field == null || field.Value == string.Empty)
                    continue;
                writer.WriteStartAttribute(child.Name, string.Empty);
                writer.WriteString(field.Value);
                writer.WriteEndAttribute();
            }
        }

        private static void ConvertSection(
          Item item,
          TemplateSectionItem section,
          XmlTextWriter writer, bool isPreview)
        {
            if (section == null)
                return;

            foreach (var field1 in section.GetFields())
            {
                Field field2 = item.Fields[field1.ID];
                if (field2 != null)
                    ConvertField(item, field2, writer, isPreview);
            }
        }

        private static void ConvertField(Item item, Field field, XmlTextWriter writer, bool isPreview)
        {
            var lower = field.Type.ToLower();

            if (lower != Constants.KeyWords.Lookup)
            {
                ConvertFieldType(item, field, writer, isPreview, lower);
            }
            else
            {
                ConvertLookupFieldType(field, writer);
            }
        }

        private static void ConvertLookupFieldType(Field field, XmlTextWriter writer)
        {
            var lookupField = new LookupField(field);

            if (lookupField.TargetItem == null)
            {
                return;
            }
                
            var text = lookupField.TargetItem[Constants.KeyWords.RegionalIsoCode];

            if (string.IsNullOrEmpty(text) || !UseRegionalIsoCodeForEnglish)
            {
                text = lookupField.TargetItem[Constants.KeyWords.Iso];
            }

            if (string.IsNullOrEmpty(text))
            {
                return;
            }

            WriteAttribute(field.Name, text, writer);
        }

        private static void ConvertFieldType(Item item, Field field, XmlTextWriter writer, bool isPreview, string lower)
        {
            switch (lower)
            {
                case Constants.KeyWords.Link:
                    {
                        WriteLinkField(field, writer);
                        break;
                    }
                case Constants.KeyWords.Checkbox:
                    {
                        WriteCheckboxField(field, writer);
                        break;
                    }
                default:
                    {
                        WriteDefaultField(field, writer, isPreview, item);
                        break;
                    }
            }
        }

        private static void WriteDefaultField(Field field, XmlTextWriter writer, bool isPreview, Item item)
        {
            if (field.Value == string.Empty || field.Name == Constants.Fields.PreviewHostName)
            {
                return;
            }
                
            var fieldValue = field.Value;
            
            if (isPreview)
            {
                switch (field.Name)
                {
                    case Constants.Fields.Name:
                        fieldValue = Constants.Fields.PreviewPrefix + fieldValue;
                        break;
                    case Constants.Fields.Database:
                        fieldValue = Constants.Fields.MasterDatabase;
                        break;
                    case Constants.Fields.HostName:
                    case Constants.Fields.TargetHostName:
                        {
                            var previewHostName = item[Constants.Fields.PreviewHostName];
                            if (!string.IsNullOrEmpty(previewHostName))
                            {
                                fieldValue = previewHostName;
                            }
                            else
                            {
                                fieldValue = PreviewPrefix + fieldValue;
                            }
                            break;
                        }
                }
            }

            WriteAttribute(field.Name, fieldValue, writer);
        }

        private static void WriteCheckboxField(Field field, XmlTextWriter writer)
        {
            var checkboxField = new CheckboxField(field);

            if (field.Name == Constants.KeyWords.Mode)
            {
                if (checkboxField.Checked)
                {
                    return;
                }
                WriteAttribute(field.Name, Constants.KeyWords.Off, writer);
            }
            else if (checkboxField.Checked)
            {
                WriteAttribute(field.Name, Constants.KeyWords.True, writer);
            }
        }

        private static void WriteLinkField(Field field, XmlTextWriter writer)
        {
            var linkField = new LinkField(field);

            if (linkField.InternalPath == string.Empty)
            {
                return;
            }

            WriteAttribute(field.Name, linkField.InternalPath, writer);
        }

        private static void WriteAttribute(string fieldName, string value, XmlTextWriter writer)
        {
            writer.WriteStartAttribute(fieldName, string.Empty);
            writer.WriteString(value);
            writer.WriteEndAttribute();
        }
    }
}