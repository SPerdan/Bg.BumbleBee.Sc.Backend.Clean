using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;

namespace BG.Feature.NewsAndInsights.Infrastructure.Fields
{
    public class BlogImageComputedField : AbstractComputedIndexField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            Item item = (indexable as SitecoreIndexableItem);

            if (item == null || item.TemplateID != Templates.BlogPage.ID)
            {
                return false;
            }

            return item[Foundation.BaseTemplates.Templates.Base.SingleImage] ?? string.Empty;
        }
    }
}