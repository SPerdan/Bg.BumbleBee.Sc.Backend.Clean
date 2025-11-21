using BG.Feature.Developments.Utils;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data.Items;

namespace BG.Feature.Developments.Infrastructure.Fields
{
    public class DynamicsPhaseIdComputedField : AbstractComputedIndexField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            Item phaseItem = (indexable as SitecoreIndexableItem);

            if (phaseItem == null || phaseItem.TemplateID != Templates.Pages.PhasePage.ID)
            {
                return null;
            }

            var relatedDynamicsItem = Helper.GetRelatedDynamicsItem(phaseItem);

            return relatedDynamicsItem?.Fields[Templates.DynamicsData.Phase.Fields.PhaseID]?.Value;
        }
    }
}