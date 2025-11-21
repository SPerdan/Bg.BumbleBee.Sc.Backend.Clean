using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data.Items;

namespace BG.Feature.MyHomePlus.Infrastructure.Fields
{
    public class MhpDynamicsDevelopmentIdComputedField : AbstractComputedIndexField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            Item developmentItem = (indexable as SitecoreIndexableItem);

            if (developmentItem == null || developmentItem.TemplateID != Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentPage)
            {
                return null;
            }

            var relatedDynamicsItem = Helper.GetRelatedDynamicsItem(developmentItem);

            return relatedDynamicsItem?.Fields[Foundation.BaseTemplates.Templates.DynamicsData.Development.Fields.DevelopmentID]?.Value;
        }
    }
}