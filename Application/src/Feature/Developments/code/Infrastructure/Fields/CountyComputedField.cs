using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data.Items;

namespace BG.Feature.Developments.Infrastructure.Fields
{
    public class CountyComputedField : AbstractComputedIndexField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            Item developmentPageItem = (indexable as SitecoreIndexableItem);

            if (developmentPageItem == null)
            {
                return null;
            }

            return developmentPageItem.TemplateID != Templates.Pages.DevelopmentPage.ID ? null
                : developmentPageItem.Parent?.Parent?.Name.Replace(" ", string.Empty).Replace("-", string.Empty).ToLower();
        }
    }
}