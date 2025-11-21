using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data.Items;

namespace BG.Feature.Developments.Infrastructure.Fields
{
    public class DevelopmentNameComputedField : AbstractComputedIndexField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            Item phasePageItem = (indexable as SitecoreIndexableItem);

            if (phasePageItem == null || phasePageItem.TemplateID != Templates.Pages.PhasePage.ID)
            {
                return null;
            }

            return phasePageItem.TemplateID != Templates.Pages.PhasePage.ID ? string.Empty
                : phasePageItem.Parent?.Fields[Templates.Pages.DevelopmentPage.Fields.PageTitle]?.Value;
        }
    }
}