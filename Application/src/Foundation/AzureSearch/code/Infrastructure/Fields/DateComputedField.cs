using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data.Items;

namespace BG.Foundation.AzureSearch.Infrastructure.Fields
{
    public class DateComputedField : AbstractComputedIndexField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            Item item = (indexable as SitecoreIndexableItem);

            return item?.GetItemDate(Templates.PageTemplate.Fields.Date,
                BumbleBeeScSettings.Templates.SitecoreStatistics.Fields.Updated);
        }
    }
}
