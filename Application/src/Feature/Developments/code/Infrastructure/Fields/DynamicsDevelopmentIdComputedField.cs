using BG.Feature.Developments.Utils;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data.Items;

namespace BG.Feature.Developments.Infrastructure.Fields
{
    public class DynamicsDevelopmentIdComputedField : AbstractComputedIndexField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            Item developmentItem = (indexable as SitecoreIndexableItem);

            if (developmentItem == null || developmentItem.TemplateID != Templates.Pages.DevelopmentPage.ID)
            {
                return null;
            }

            var relatedDynamicsItem = Helper.GetRelatedDynamicsItem(developmentItem);

            return relatedDynamicsItem?.Fields[Templates.DynamicsData.Development.Fields.DevelopmentID]?.Value;
        }
    }
}