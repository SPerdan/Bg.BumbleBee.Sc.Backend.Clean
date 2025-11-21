using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data;
using Sitecore.Data.Items;

namespace BG.Feature.NewsAndInsights.Infrastructure.Fields
{
    public class HasTypesComputedField : AbstractComputedIndexField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            Item item = (indexable as SitecoreIndexableItem);

            if (item == null || item.TemplateID != Templates.NewsArticle.ID)
            {
                return false;
            }

            var contentTypeIdValue = item.Fields[Templates.NewsArticle.Fields.ContentType]?.Value;

            if (string.IsNullOrWhiteSpace(contentTypeIdValue) || !ID.TryParse(contentTypeIdValue, out var contentTypeId))
            {
                return false;
            }

            return contentTypeId != ID.Null;
        }
    }
}