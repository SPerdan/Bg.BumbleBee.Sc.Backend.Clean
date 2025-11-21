using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data.Items;
using Sitecore.ExperienceForms.Mvc.Constants;

namespace BG.Foundation.AzureSearch.Infrastructure.Fields
{
    public class FormDesignerSortOrderingComputedField : AbstractComputedIndexField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            string displayName = null;
            Item item = indexable as SitecoreIndexableItem;
            if (item != null && item.TemplateID == TemplateIds.FormTemplateId)
            {
                displayName = string.IsNullOrEmpty(item.DisplayName) ? item.Name.ToLower() : item.DisplayName.ToLower();
            }

            return displayName;
        }
    }
}