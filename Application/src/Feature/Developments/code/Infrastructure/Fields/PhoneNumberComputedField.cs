using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data.Items;

namespace BG.Feature.Developments.Infrastructure.Fields
{
    public class PhoneNumberComputedField : AbstractComputedIndexField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            Item pageItem = (indexable as SitecoreIndexableItem);

            if (pageItem == null || (pageItem.TemplateID != Templates.Pages.DevelopmentPage.ID &&
                                     pageItem.TemplateID != Templates.Pages.PhasePage.ID))
            {
                return null;
            }

            if (pageItem.TemplateID == Templates.Pages.DevelopmentPage.ID)
            {
                return pageItem.Fields[Templates.CallTracking.Fields.PhoneNumber].Value;
            }

            return pageItem.TemplateID == Templates.Pages.PhasePage.ID ? pageItem.Parent?.Fields[Templates.CallTracking.Fields.PhoneNumber].Value : string.Empty;
        }
    }
}