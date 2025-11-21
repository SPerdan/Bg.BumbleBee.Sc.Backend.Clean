using Sitecore.ContentSearch;
using Sitecore.Data.Items;

namespace BG.Feature.Developments.Infrastructure.Fields
{
    public class CityComputedField : CityRawComputedField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            Item developmentPageItem = (indexable as SitecoreIndexableItem);

            return base.ComputeFieldValue(indexable) == null ? null
                : developmentPageItem.Parent?.Name.Replace(" ", string.Empty).Replace("-", string.Empty).ToLower();
        }
    }
}