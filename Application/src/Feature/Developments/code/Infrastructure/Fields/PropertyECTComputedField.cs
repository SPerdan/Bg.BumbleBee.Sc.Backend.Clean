using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data.Items;

namespace BG.Feature.Developments.Infrastructure.Fields
{
    public class PropertyECTComputedField : AbstractComputedIndexField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            Item dynamicsPropertyItem = (indexable as SitecoreIndexableItem);

            if (dynamicsPropertyItem == null || dynamicsPropertyItem.TemplateID != Templates.DynamicsData.Property.ID)
            {
                return null;
            }

            var propertyECT = dynamicsPropertyItem[Templates.DynamicsData.Property.TradingStandardsFields.PropertyECT];

            if (int.TryParse(propertyECT, out var cleanPrice))
            {
                return cleanPrice;
            }

            return null;
        }
    }
}