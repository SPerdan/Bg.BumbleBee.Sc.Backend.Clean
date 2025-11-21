using System;
using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.Layouts;
using Sitecore.Mvc.Presentation;
using System.Collections.Generic;
using System.Linq;
using BG.Foundation.BumbleBeeScSettings.Extensions;

namespace BG.Foundation.BumbleBeeScSettings.Repositories
{
    public class BaseSitecoreRepository : IBaseSitecoreRepository
    {
        private Database _database;
        public Database Database
        {
            get => _database ?? (_database = Context.Database);
            set => _database = value;
        }

        public Item GetItem(string itemPath)
        {
            return Database.GetItem(itemPath);
        }

        public Item GetItem(ID itemId)
        {
            return Database.GetItem(itemId);
        }

        public Item GetItemByField(string path, string fieldName, string fieldValue)
        {
            var query = $"fast:/{path}/*[@{fieldName}='%{fieldValue}%']";
            return Sitecore.Context.Database.SelectItems(query).FirstOrDefault();
        }

        public TemplateItem GetTemplate(ID templateId)
        {
            return Database.GetTemplate(templateId);
        }

        public IEnumerable<Item> GetTemplateReferralItems(string templateId)
        {
            if (string.IsNullOrWhiteSpace(templateId))
            {
                return new List<Item>();
            }

            var template = _database.Templates[templateId];
            if (template == null)
            {
                return new List<Item>();
            }

            // Get all items referring to the template
            var links = Globals.LinkDatabase.GetReferrers(template.InnerItem);

            // and filter the referrers - we don't need to include masters
            var result = links?.Where(link => link.SourceDatabaseName == _database.Name)
                .Select(link => _database.Items[link.SourceItemID])
                .Where(item => item != null && item.Name != Constants.SitecoreTerms.StandardValue);

            return result;
        }

        public IEnumerable<RenderingReference> GetRenderings(Item item)
        {
            var renderings = new List<RenderingReference>();

            if (item != null)
            {
                renderings = item.Visualization.GetRenderings(Context.Device, true).ToList();
            }

            return renderings;
        }

        public RenderingReference GetItemRendering(Item item, ID renderingId)
        {
            var renderings = GetRenderings(item).ToList();

            return renderings.FirstOrDefault(r => r.RenderingID == renderingId);
        }

        public IEnumerable<Item> GetItemsByRendering(RenderingReference renderingReference, ID multiListFieldId)
        {
            if (string.IsNullOrEmpty(renderingReference.Settings.DataSource) || string.IsNullOrWhiteSpace(renderingReference.Settings.DataSource))
            {
                return new List<Item>();
            }
            var dataSourceItem = GetItem(new ID(renderingReference.Settings.DataSource));

            if (dataSourceItem == null)
            {
                return new List<Item>();
            }

            return ItemExtensions.GetMultilistItems(dataSourceItem, multiListFieldId);
        }

        public IEnumerable<RenderingReference> GetItemRenderingsByPlaceholder(Item item, string placeholderKey)
        {
            var renderings = GetRenderings(item).ToList();

            return renderings.Where(r => r.Placeholder.Contains(placeholderKey));
        }

        public Item GetDropLinkItem(Item item, ID field)
        {
            LookupField dropLinkField = item?.Fields[field];

            return dropLinkField?.TargetItem;
        }

        public string GetCurrentRenderingDataSourceId()
        {
            
            return RenderingContext.CurrentOrNull?.Rendering?.DataSource;
        }
    }
}