using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data.Items;

namespace BG.Feature.MyHomePlus.Infrastructure.Fields
{
    public class MhpIsFallbackComputedField : AbstractComputedIndexField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            Item item = (indexable as SitecoreIndexableItem);

            if (item == null || item.TemplateID != Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage)
            {
                return null;
            }

            return item.IsFallback;
        }
    }
}