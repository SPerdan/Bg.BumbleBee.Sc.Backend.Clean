using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;

namespace BG.Feature.NewsAndInsights.Infrastructure.Fields
{
    public class HasCategoriesComputedField : AbstractComputedIndexField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            Item item = (indexable as SitecoreIndexableItem);

            if (item == null || item.TemplateID != Templates.NewsArticle.ID)
            {
                return false;
            }

            MultilistField multiListItems = item.Fields[Templates.NewsArticle.Fields.Categories];

            var selectedItems = multiListItems.GetItems();

            return selectedItems != null && selectedItems.Length > 0;
        }
    }
}