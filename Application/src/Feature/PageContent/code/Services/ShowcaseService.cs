using BG.Feature.PageContent.Models;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Utilities.Extensions;
using Sitecore.Data;
using Sitecore.Data.Fields;

namespace BG.Feature.PageContent.Services
{
    public class ShowcaseService : IShowcaseService
    {
        public ShowcaseModel GetShowcaseCard()
        {
            var model = new ShowcaseModel();

            var currentRenderingItem = ItemExtensions.GetRenderingDataSourceItem();
            if (currentRenderingItem == null)
            {
                return model;
            }

            model.RenderingItem = currentRenderingItem;

            ReferenceField referenceField = currentRenderingItem.Fields[Templates.Showcase.Fields.SourceItem];

            var referencedItem = referenceField?.TargetItem;

            if (referencedItem == null || !referencedItem.HasLayout())
            {
                return model;
            }

            model.Title = referencedItem.Fields[Templates.Showcase.Fields.PageTitle].Value;

            var referencedTypeValue = referencedItem.Fields[Templates.Showcase.Fields.ReferencedType].Value;
            if (!string.IsNullOrEmpty(referencedTypeValue))
            {
                ID.TryParse(referencedTypeValue, out var referencedType);
                var referencedTypeItem = ItemExtensions.GetItemById(referencedType);
                model.Type = referencedTypeItem != null ? referencedTypeItem[Templates.Showcase.Fields.ContentType] : string.Empty;
            }

            var itemDate = referencedItem.GetItemDate(Templates.Showcase.Fields.Date, Foundation.BumbleBeeScSettings.Templates.SitecoreStatistics.Fields.Updated);
            model.Date = itemDate.ToString(DatetimeHelper.GetLongSuffixedDateFormat(itemDate));

            model.Link = referencedItem.Url();

            return model;
        }
    }
}