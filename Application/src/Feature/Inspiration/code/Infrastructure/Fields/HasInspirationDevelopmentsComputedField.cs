using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;

namespace BG.Feature.Inspiration.Infrastructure.Fields
{
    public class HasInspirationDevelopmentsComputedField : AbstractComputedIndexField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            Item item = (indexable as SitecoreIndexableItem);

            if (item == null || item.TemplateID != Templates.InspirationArticle.ID)
            {
                return false;
            }

            MultilistField multiListItems = item.Fields[Templates.InspirationArticle.Fields.Developments];

            var selectedItems = multiListItems.GetItems();

            return selectedItems != null && selectedItems.Length > 0;
        }
    }
}