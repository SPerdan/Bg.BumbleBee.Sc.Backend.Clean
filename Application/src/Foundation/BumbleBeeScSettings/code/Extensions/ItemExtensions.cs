using BG.Foundation.BumbleBeeScSettings.Attributes;
using BG.Foundation.BumbleBeeScSettings.Enums;
using BG.Foundation.BumbleBeeScSettings.Models;
using Sitecore;
using Sitecore.Configuration;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.Globalization;
using Sitecore.Links;
using Sitecore.Mvc.Presentation;
using Sitecore.Resources.Media;
using Sitecore.SecurityModel;
using Sitecore.Text;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Sitecore.Security.Accounts;
using Sitecore.Layouts;
using System.Configuration;
using Sitecore.Data.Managers;
using Sitecore.Data.Templates;

namespace BG.Foundation.BumbleBeeScSettings.Extensions
{
    public static class ItemExtensions
    {
        public static string BuildUrl(this string link, string domain = "")
        {
            var domainUrl = string.IsNullOrWhiteSpace(domain) ? GetDomainUrlFromRoot(false) : domain;
            var isAbsoluteUrl = new Regex(Constants.Paths.AbsoluteUrlPattern, RegexOptions.IgnoreCase);

            if (isAbsoluteUrl.IsMatch(link))
            {
                if (!string.IsNullOrWhiteSpace(domainUrl))
                {
                    return (new UriBuilder(link) { Host = domainUrl, Scheme = Constants.Paths.HttpsScheme }).Uri
                        .ToString();
                }
            }
            else
            {
                return (new UriBuilder() { Host = domainUrl, Path = link, Scheme = Constants.Paths.HttpsScheme }).Uri.ToString();
            }
            return string.Empty;
        }

        public static string Url(this Item item, UrlOptions options = null)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            if (options != null)
            {
                return LinkManager.GetItemUrl(item, options);
            }
            return !item.Paths.IsMediaItem ? LinkManager.GetItemUrl(item) : MediaManager.GetMediaUrl(item);
        }

        public static bool HasLayout(this Item item)
        {
            return item?.Visualization?.Layout != null;
        }

        public static RenderingReference[] GetItemRenderings(this Item item)
        {
            return GetArrayOfRenderings(item);
        }

        public static Item GetItemByPath(string itemPath, bool relativePath = true)
        {
            var path = relativePath ? Context.Site.RootPath + itemPath : itemPath;

            var item = Context.Database.GetItem(path);

            return item;
        }

        public static Item GetItemByPathWithoutSecurity(string itemPath, bool relativePath = true)
        {
            using (new SecurityDisabler())
            {
                return GetItemByPath(itemPath, relativePath);
            }
        }

        public static Item GetRenderingItemWithFallback(Rendering rendering, string fallbackItemPath)
        {
            return !string.IsNullOrEmpty(rendering?.DataSource) ? rendering.Item : GetItemByPath(fallbackItemPath);
        }

        public static Item GetHomeItemByPath()
        {
            var homePath = GetSiteStartPath();
            if (!string.IsNullOrWhiteSpace(homePath))
            {
                var item = Context.Database.GetItem(homePath);
                return item;
            }
            return null;
        }

        public static Item GetMyHomeItem()
        {
            var homeItem = GetHomeItemByPath();
            var myHomeItemId = homeItem[BaseTemplates.Templates.GroupWebsiteHomePage.Fields.MyHome];

            return !string.IsNullOrEmpty(myHomeItemId) ? Context.Database.GetItem(myHomeItemId) : null;
        }

        public static Item GetItemById(ID itemId)
        {
            var item = Context.Database.GetItem(itemId);

            return item;
        }

        public static string GetItemRelativePath(Item item)
        {
            if (Context.Data.Site == null)
            {
                return Constants.Paths.HomePath;
            }

            var itemPath = item.Paths.Path.ToLower().Replace(Context.Data.Site.RootPath.ToLower(), string.Empty);
            var indexStartItem = itemPath.IndexOf(Context.Data.Site.StartItem.ToLower());
            itemPath = (indexStartItem < 0)
                ? itemPath
                : itemPath.Remove(indexStartItem, (int)Context.Data.Site.StartItem.ToLower().Length);

            if (string.IsNullOrWhiteSpace(itemPath))
            {
                itemPath = Constants.Paths.HomePath;
            }

            return itemPath;
        }

        /// <summary>
        /// Method used to get Relative Path from Index field 'urllink'
        /// </summary>
        /// <param name="itemPath"></param>
        /// <returns>The relative path of the item excluding /BGTenant/GroupWebsite/Home</returns>
        public static string GetItemRelativePathFromUrlLink(string itemPath)
        {
            if (Context.Data.Site == null)
            {
                return itemPath;
            }

            return !string.IsNullOrWhiteSpace(itemPath) ?
                itemPath.ToLower().Replace(Constants.SiteData.RootPath.ToLower(), string.Empty).Replace(Context.Data.Site?.StartItem.ToLower(), string.Empty) :
                itemPath;
        }

        public static string GetAbsolutePathFromFullUrl(string itemPath)
        {
            if (Context.Data.Site == null)
            {
                return itemPath;
            }

            var urlItem = new Uri(itemPath);

            return urlItem.AbsolutePath;
        }

        public static string LinkFieldUrl(this Item item, ID fieldId, UrlOptions options = null)
        {
            if (item == null || ID.IsNullOrEmpty(fieldId))
            {
                return null;
            }

            var field = item.Fields[fieldId];
            if (field == null)
            {
                return null;
            }

            LinkField linkField = field;

            switch (linkField.LinkType.ToLower())
            {
                case "internal":
                    // Use LinkMananger for internal links, if link is not empty
                    return GetUrlFromTargetItem(linkField.TargetItem, options);
                case "media":
                    // Use MediaManager for media links, if link is not empty
                    return linkField.TargetItem != null ? MediaManager.GetMediaUrl(linkField.TargetItem) : string.Empty;
                case "external":
                    // Just return external links
                    return linkField.Url;
                case "anchor":
                    // Prefix anchor link with # if link if not empty
                    return !string.IsNullOrEmpty(linkField.Anchor) ? "#" + linkField.Anchor : string.Empty;
                case "mailto":
                    // Just return mailto link
                    return linkField.Url;
                case "javascript":
                    // Just return javascript
                    return linkField.Url;
                default:
                    // Just please the compiler, this
                    // condition will never be met
                    return linkField.Url;
            }
        }

        public static LinkFieldModel GetLinkWithProperties(this Item item, ID fieldId, UrlOptions options = null)
        {
            if (item == null || ID.IsNullOrEmpty(fieldId))
            {
                return null;
            }

            var field = item.Fields[fieldId];
            if (field == null)
            {
                return null;
            }

            LinkField linkField = field;
            var linkModel = new LinkFieldModel();

            switch (linkField.LinkType.ToLower())
            {
                case "internal":

                    var menuTitle = linkField.TargetItem != null
                        ? linkField.TargetItem.Fields[Templates.PageTemplatesIds.Fields.MenuTitle].Value
                        : string.Empty;
                    var pageTitle = linkField.TargetItem != null
                        ? linkField.TargetItem.Fields[Templates.PageTemplatesIds.Fields.PageTitle].Value
                        : string.Empty;
                    linkModel.Tooltip = GetTooltip(linkField.Title, pageTitle, menuTitle);
                    linkModel.Text = !string.IsNullOrWhiteSpace(menuTitle) ? menuTitle : pageTitle;
                    linkModel.Target = linkField.Target;
                    linkModel.TargetUrl = GetUrlFromTargetItem(linkField.TargetItem, options);
                    return linkModel;

                case "media":

                    linkModel.TargetUrl = linkField.TargetItem != null
                        ? MediaManager.GetMediaUrl(linkField.TargetItem)
                        : string.Empty;
                    return linkModel;

                case "external":
                    linkModel.Tooltip = linkField.Title;
                    linkModel.Text = linkField.Text;
                    linkModel.Target = linkField.Target;
                    linkModel.TargetUrl = linkField.Url;
                    return linkModel;

                case "anchor":
                    linkModel.TargetUrl =
                        !string.IsNullOrEmpty(linkField.Anchor) ? "#" + linkField.Anchor : string.Empty;
                    linkModel.Text = linkField.Text ?? string.Empty;
                    return linkModel;

                default:
                    linkModel.TargetUrl = linkField.Url;
                    return linkModel;
            }
        }

        public static Item GetLinkFieldTargetItem(this Item item, ID fieldId)
        {
            if (item == null || ID.IsNullOrEmpty(fieldId))
            {
                return null;
            }

            var field = item.Fields[fieldId];

            LinkField linkField = field;
            return linkField?.TargetItem;
        }

        public static int IdHashAsInt(this Item item)
        {
            var hash = MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(item.ID.ToString()));
            return Math.Abs(BitConverter.ToInt32(hash, 0));
        }

        public static string ResolveDomain()
        {
            var domain = HttpContext.Current?.Request?.Url?.Host;

            if (string.IsNullOrWhiteSpace(domain))
            {
                return GetDomainUrlFromRoot();
            }

            var scheme = GetCurrentSiteHttpsScheme();

            return scheme + Constants.Paths.UrlSchemeSlashes + domain;
        }

        public static string GetDomainUrlFromRoot(bool includeSchema = true)
        {
            var rootItem = Context.Database.GetItem(Context.Site.RootPath);
            var domainUrlValue = rootItem?.Fields[Templates.Home.Fields.DomainUrlId]?.Value;

            var scheme = GetCurrentSiteHttpsScheme();

            if (rootItem == null || string.IsNullOrWhiteSpace(domainUrlValue))
            {
                return (includeSchema ? scheme + Constants.Paths.UrlSchemeSlashes : string.Empty) + Context.Site.SiteInfo.TargetHostName;
            }

            return (includeSchema ? scheme + Constants.Paths.UrlSchemeSlashes : string.Empty) + domainUrlValue;
        }


        public static Item GetReferencedItem(ID fieldId, string settingsPath)
        {
            var path = string.IsNullOrWhiteSpace(settingsPath) ? settingsPath : Settings.GetSetting(settingsPath);
            var settingItem = GetItemByPath(path);
            ReferenceField referenceField = settingItem?.Fields[fieldId];

            if (referenceField?.TargetItem != null)
            {
                return referenceField.TargetItem;
            }

            using (new SecurityDisabler())
            {
                var hasValue = settingItem?.Fields[fieldId].HasValue;
                return hasValue != null && (bool)hasValue ? Context.Database.GetItem(settingItem.Fields[fieldId]?.Value) : null;
            }
        }

        public static string GetPageUrlFromReferencedItem(ID templateId, string settingPath)
        {
            var referencedItem = GetReferencedItem(templateId, settingPath);

            if (referencedItem != null && referencedItem.HasLayout())
            {
                return referencedItem.Url();
            }

            return "/";
        }

        public static bool HasLanguageVersion(this Item item, Language language)
        {
            if (Context.Database == null)
            {
                Context.Database = item.Database;
            }

            var languageItemVersion = Context.Database.GetItem(item.ID, language);

            return !languageItemVersion.IsFallback && languageItemVersion.Versions?.Count > default(int);
        }

        private static string GetSiteStartPath()
        {
            var homePath = Context.Site.StartPath;
            if (!string.IsNullOrEmpty(homePath))
            {
                return homePath;
            }

            return string.Empty;
        }

        private static string GetUrlFromTargetItem(Item targetItem, UrlOptions options)
        {
            if (targetItem == null)
            {
                return string.Empty;
            }

            return options == null ? LinkManager.GetItemUrl(targetItem) : LinkManager.GetItemUrl(targetItem, options);
        }

        private static string GetTooltip(string linkTitle, string pageTitle, string menuTitle)
        {
            if (!string.IsNullOrWhiteSpace(linkTitle))
            {
                return linkTitle;
            }

            return !string.IsNullOrWhiteSpace(menuTitle) ? menuTitle : pageTitle;
        }

        public static DateTime GetItemDate(this Item item, ID dateTimeFieldId, ID fallbackDateTimeFieldId, bool useServerTime = true)
        {
            if (item != null)
            {
                var dateTimeFieldValue = !string.IsNullOrEmpty(item.Fields[dateTimeFieldId]?.Value)
                    ? item.Fields[dateTimeFieldId].Value
                    : item.Fields[fallbackDateTimeFieldId].Value;

                if (!string.IsNullOrEmpty(dateTimeFieldValue))
                {
                    var date = DateUtil.IsoDateToDateTime(dateTimeFieldValue);
                    if (useServerTime)
                    {
                        date = DateUtil.ToServerTime(date);
                    }

                    return date;
                }
            }

            return new DateTime();

        }

        public static Item GetRenderingDataSourceItem()
        {
            try
            {
                return RenderingContext.CurrentOrNull.Rendering.Item;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, "Get Rendering DataSource Items");
            }

            return null;
        }

        public static string GetRenderingDatasourceField()
        {
            try
            {
                return RenderingContext.CurrentOrNull.Rendering.DataSource;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, "Get Rendering DataSource");
            }

            return string.Empty;
        }

        public static IEnumerable<Item> GetMultilistItems(Item dataSourceComponent, ID fieldId)
        {
            try
            {
                MultilistField items = dataSourceComponent.Fields[fieldId];
                return items?.GetItems();
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, "Get Multilist Items");
            }

            return new List<Item>();
        }

        public static bool IsMyHomePlusItem(Item currentItem)
        {
            if (currentItem == null)
            {
                return false;
            }

            return currentItem.TemplateID == BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentPage ||
                   currentItem.TemplateID == BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyDetailsPage ||
                   currentItem.TemplateID == BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage ||
                   currentItem.TemplateID == BaseTemplates.Templates.MyHomePlusPages.MyHomePlusGenericPage ||
                   currentItem.TemplateID == BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentsPage ||
                   currentItem.TemplateID == BaseTemplates.Templates.MyHomePlusPages.MyHomePlusConstructionProgressPage ||
                   currentItem.TemplateID == BaseTemplates.Templates.MyHomePlusPages.MyHomePlusConstructionProgressArticlePage ||
                   currentItem.TemplateID == BaseTemplates.Templates.MyHomePlusPages.MyHomePlusMeetTheTeamPage ||
                   currentItem.TemplateID == BaseTemplates.Templates.MyHomePlusPages.MyHomePlusOptionsAndChoicesPage ||
                   currentItem.TemplateID == BaseTemplates.Templates.MyHomePlusPages.MyHomePlusUpgradesPage;
        }

        public static bool IsMyHomePlusExtendedItem(Item currentItem)
        {
            if (currentItem == null)
            {
                return false;
            }

            return Sitecore.Context.User.IsInRole(
                       Role.FromName(
                           Settings.GetSetting(BG.Foundation.Utilities.Constants.SettingsItems.MhpUserRole))) &&
                   ((currentItem.TemplateID == BaseTemplates.Templates.MyHomePages.MyHomeSubPage) ||
                    (currentItem.TemplateID == BaseTemplates.Templates.MyHomePages.SavedPropertiesPage) ||
                    (currentItem.TemplateID == BaseTemplates.Templates.MyHomePages.SearchAndAlertsPage));
        }

        public static string GetItemMonthYearDate(this Item item, ID fieldId)
        {
            var itemDate = DateUtil.IsoDateToDateTime(item[fieldId]);
            return itemDate.ToString("MMMM") + "-" + itemDate.ToString("yyyy");
        }

        public static int GetQuarter(this Item item, ID fieldId)
        {
            try
            {
                var itemDate = DateUtil.IsoDateToDateTime(item[fieldId]);

                return (itemDate.Month + Constants.MathValues.Two) / Constants.MathValues.Three;
            }
            catch
            {
                return Constants.MathValues.Zero;
            }
        }

        public static int GetItemYear(this Item item, ID fieldId)
        {
            return DateUtil.IsoDateToDateTime(item[fieldId]).Year;
        }

        public static bool TryGetFieldValue(this Item item, ID fieldId, out string fieldValue)
        {
            fieldValue = string.Empty;

            while (item.TemplateID != BaseTemplates.Templates.LayoutTheme.TemplateId)
            {
                if (item.Fields[fieldId.ToString()] == null)
                {
                    item = item.Parent;
                    continue;
                }

                fieldValue = item.Fields[fieldId].Value;

                if (!string.IsNullOrWhiteSpace(fieldValue))
                {
                    return true;
                }

                item = item.Parent;
            }

            return false;
        }

        public static Item GetAncestorItem(Item currentItem, ID templateId)
        {
            return currentItem.Axes
                .GetAncestors().FirstOrDefault(q => q.TemplateID.ToString().Equals(templateId.ToString()));
        }

        public static bool IsOfTemplate(Item currentItem, ID templateToCheck)
        {
            return currentItem.TemplateID.Equals(templateToCheck);
        }

        public static void PopulateFromModel<TEntity>(this Item item, TEntity model)
        {
            PropertyInfo[] properties = model.GetType().GetProperties();

            foreach (PropertyInfo property in properties)
            {
                object[] attrs = property.GetCustomAttributes(true);
                foreach (object attr in attrs)
                {
                    SitecoreFieldNameAttribute attribute = attr as SitecoreFieldNameAttribute;
                    if (attribute != null)
                    {
                        var objectValue = property.GetValue(model);
                        if (objectValue != null)
                        {
                            switch (attribute.Type)
                            {
                                case FieldTypes.Reference:
                                case FieldTypes.RichText:
                                    item[attribute.Name] = objectValue.ToString();
                                    break;
                                case FieldTypes.SimpleText:
                                    item[attribute.Name] = objectValue.ToString();
                                    break;
                                case FieldTypes.Image:
                                    ImageField imageFiled = item.Fields[attribute.Name];
                                    imageFiled.MediaID = (ID)objectValue;
                                    break;
                                case FieldTypes.MultiList:
                                    var itemList = (objectValue as IEnumerable<ID>).Select(x => x.ToString()).ToList();
                                    item[attribute.Name] = (new ListString(itemList)).ToString();
                                    break;
                                case FieldTypes.Date:
                                    item[attribute.Name] = Sitecore.DateUtil.ToIsoDate((DateTime)objectValue);
                                    break;
                                default:
                                    break;
                            }
                        }
                    }
                }
            }
        }

        public static string GetItemCurrentLanguage(Item item)
        {
            return item.Language?.ToString();
        }

        private static string GetCurrentSiteHttpsScheme()
        {
            var scheme = Context.Site.SiteInfo.Scheme;

            if (string.IsNullOrWhiteSpace(scheme))
            {
                scheme = Constants.Paths.HttpsScheme;
            }

            return scheme;
        }

        public static string GetReturnUrlAfterException(bool isAuthenticated)
        {
            return isAuthenticated ?
                GetPageUrlFromReferencedItem(Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterSignIn,
                    Constants.Paths.SitePageUrlSettingsItem) :
                GetPageUrlFromReferencedItem(Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.MyHome,
                    Constants.Paths.SitePageUrlSettingsItem);
        }

        public static string CanonicalLink(string domainUrl, Item item, ID canonicalLinkField)
        {
            var canonicalLinkLeftPart = string.IsNullOrWhiteSpace(domainUrl) ? string.Empty : domainUrl;
            if (string.IsNullOrWhiteSpace(item.LinkFieldUrl(canonicalLinkField)))
            {
                if (Sitecore.Context.Item?.ID == BG.Foundation.BaseTemplates.Templates.PropertyItem.ID)
                {
                    return canonicalLinkLeftPart + HttpContext.Current.Request.RawUrl;
                }
                else
                {
                    return new Uri(canonicalLinkLeftPart + HttpContext.Current.Request.RawUrl).GetLeftPart(UriPartial.Path);
                }
            }

            return canonicalLinkLeftPart + item.LinkFieldUrl(canonicalLinkField).Replace(Constants.Separators.Space, Constants.Separators.Dash);
        }

        public static List<ComponentAssetItem> GetComponentAssets(Item settingsItem, Item contextItem)
        {
            var componentScripts = new List<ComponentAssetItem>();
            var pageRenderings = GetArrayOfRenderings(contextItem);

            if (pageRenderings == null)
            {
                return componentScripts;
            }

            var activeComponenetControls = GetMultilistItems(settingsItem, Templates.ComponentAssetControl.Fields.ComponentAssetsList);

            var query = pageRenderings
            .Join(
                activeComponenetControls,
                comp => comp.WebEditDisplayName,
                control => control.Name,
                (comp, control) => new 
                { 
                    Script = control.Fields[Templates.ComponentAssets.Fields.Script].Value,
                    Css = control.Fields[Templates.ComponentAssets.Fields.Css].Value
                }
            )
            .Distinct();

            if (query.Count() > 0)
            {
                var assetVersion = ConfigurationManager.AppSettings[Constants.AssetSettings.PackageVersion];

                foreach (var script in query)
                {
                    componentScripts.Add(new ComponentAssetItem()
                    {
                        Script = script.Script.ToString().Trim().Replace(Constants.AssetSettings.AssetVersionParameter, assetVersion),
                        Css = script.Css.ToString().Trim().Replace(Constants.AssetSettings.AssetVersionParameter, assetVersion)
                    });
                }
            }

            return componentScripts;
        }

        private static RenderingReference[] GetArrayOfRenderings(Item targetItem)
        {
            RenderingReference[] renderings = null;

            if (targetItem != null)
            {
                renderings = targetItem.Visualization.GetRenderings(Context.Device, false);
            }

            return renderings;
        }

        public static bool IsDerived(this Template template, ID templateId) => template.ID == templateId || template.GetBaseTemplates().Any<Template>((Func<Template, bool>)(baseTemplate => baseTemplate.IsDerived(templateId)));

        public static bool IsDerived(this Item item, ID templateId) => TemplateManager.GetTemplate(item).IsDerived(templateId);
    }
}