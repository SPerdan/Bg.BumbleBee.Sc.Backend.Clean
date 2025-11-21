using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data;
using Sitecore.Data.Items;
using System.Collections.Generic;

namespace BG.Feature.NewsAndInsights.Infrastructure.Fields
{
    public class ContentTypesComputedField : AbstractComputedIndexField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            Item item = (indexable as SitecoreIndexableItem);

            if (item != null && item.TemplateID == Templates.NewsArticle.ID)
            {
                var contentTypes = new List<ID>();

                var contentTypeIdValue = item.Fields[Templates.NewsArticle.Fields.ContentType]?.Value;

                if (string.IsNullOrWhiteSpace(contentTypeIdValue) || !ID.TryParse(contentTypeIdValue, out var contentTypeId))
                {
                    return contentTypes;
                }

                if (contentTypeId != ID.Null)
                {
                    contentTypes.Add(contentTypeId);
                }

                return contentTypes;
            }

            return null;
        }
    }
}