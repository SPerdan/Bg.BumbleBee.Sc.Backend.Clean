using BG.Foundation.ContentImport.Models;
using BG.Foundation.ContentImport.Services;
using Sitecore.Data;
using Sitecore.Data.Items;
using System.Collections.Generic;

namespace BG.Foundation.ContentImport.Mappers
{
    public class PropertyMapper
    {
        private readonly PropertyDataService _propertyDataService;

        public PropertyMapper()
        {
            _propertyDataService = new PropertyDataService();
        }

        public void MapPropertyFields(PropertyItem propertyItem)
        {
            this.ResolvePropertyParentItem(propertyItem);
            this.ResolvePropertyId(propertyItem);
            this.ResolvePropertyMediaHeader(propertyItem);
            this.ResolvePropertyBrochureArticles(propertyItem);
            this.ResolvePropertyMarketingMediaCards(propertyItem);
        }

        private void ResolvePropertyParentItem(PropertyItem propertyItem)
        {
            if (string.IsNullOrEmpty(propertyItem.SourceFieldDevelopmentArticleId))
            {
                return;
            }

            var dynamicsDevelopment = _propertyDataService.GetItemByField(Constants.Settings.PropertyImportSettings.DynamicDevelopmentsRootPath,
                Templates.DynamicDevelopment.Id,
                Templates.DynamicDevelopment.Fields.DevelopmentIdFieldName,
                propertyItem.SourceFieldDevelopmentArticleId);

            if (dynamicsDevelopment == null)
            {
                return;
            }

            propertyItem.DevelopmentName = dynamicsDevelopment.Name;

            var mhpDevelopment = _propertyDataService.GetItemByField(
                Constants.Settings.PropertyImportSettings.MHPDevelopmentsRootPath,
                Templates.MhpDevelopmentPage.Id,
                Templates.MhpDevelopmentPage.Fields.DynamicDevelopmentFieldName,
                dynamicsDevelopment.ID.ToString());

            if (mhpDevelopment == null)
            {
                return;
            }

            var propertiesDataFolder = Sitecore.Context.Database.GetItem(
                $"{Constants.Settings.PropertyImportSettings.MHPDevelopmentsRootPath}/{mhpDevelopment.Name}/Properties");

            if (propertiesDataFolder == null)
            {
                return;
            }

            propertyItem.ParentId = propertiesDataFolder.ID;
            propertyItem.ParentItem = propertiesDataFolder;
        }

        private void ResolvePropertyId(PropertyItem propertyItem)
        {
            if (propertyItem.ParentItem == null)
            {
                return;
            }

            var propertyPage = _propertyDataService.GetItemByName(
                propertyItem.ParentItem.Paths.FullPath,
                Templates.PropertyPage.Id,
                propertyItem.ItemName);

            if (propertyPage == null)
            {
                return;
            }

            propertyItem.Id = propertyPage.ID;
        }

        private void ResolvePropertyBrochureArticles(PropertyItem propertyItem)
        {
            if (string.IsNullOrEmpty(propertyItem.SourceFieldBrochureArticles))
            {
                return;
            }

            propertyItem.BrochureArticleItems = new Dictionary<string, ID>();
            var ids = propertyItem.SourceFieldBrochureArticles.Split('|');

            foreach (var id in ids)
            {
                if (string.IsNullOrEmpty(id))
                {
                    continue;
                }

                Item item = null;
                ID.TryParse(id, out var itemId);

                if (!ID.IsNullOrEmpty(itemId))
                {
                    item = Sitecore.Context.Database.GetItem(itemId, propertyItem.Language);
                }

                if (!propertyItem.BrochureArticleItems.ContainsKey(id))
                {
                    propertyItem.BrochureArticleItems.Add(id, item?.ID);
                }
            }
        }

        private void ResolvePropertyMarketingMediaCards(PropertyItem propertyItem)
        {
            if (string.IsNullOrEmpty(propertyItem.SourceFieldMarketingMediaItems))
            {
                return;
            }

            propertyItem.MarketingMediaItems = new Dictionary<string, ID>();
            var marketingMediaIds = propertyItem.SourceFieldMarketingMediaItems.Split('|');

            foreach (var id in marketingMediaIds)
            {
                if (string.IsNullOrEmpty(id))
                {
                    continue;
                }

                Item item = null;
                ID.TryParse(id, out var itemId);

                if (!ID.IsNullOrEmpty(itemId))
                {
                    item = Sitecore.Context.Database.GetItem(itemId, propertyItem.Language);
                }

                if (!propertyItem.MarketingMediaItems.ContainsKey(id))
                {
                    propertyItem.MarketingMediaItems.Add(id, item?.ID);
                }
            }
        }

        private void ResolvePropertyMediaHeader(PropertyItem propertyItem)
        {
            ID.TryParse(propertyItem.SourceFieldHeaderMediaItem, out var headerMediaId);

            if (ID.IsNullOrEmpty(headerMediaId))
            {
                return;
            }

            MediaItem headerMedItem = Sitecore.Context.Database.GetItem(headerMediaId, propertyItem.Language);

            if (headerMedItem != null && headerMedItem.MimeType.StartsWith(Constants.MimeType.Image))
            {
                propertyItem.TargetFieldHeaderMediaItemId = headerMediaId;
            }
        }
    }
}