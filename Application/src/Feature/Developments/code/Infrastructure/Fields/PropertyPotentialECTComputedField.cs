using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data.Items;

namespace BG.Feature.Developments.Infrastructure.Fields
{
    public class PropertyPotentialECTComputedField : AbstractComputedIndexField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            Item dynamicsPropertyItem = (indexable as SitecoreIndexableItem);

            if (dynamicsPropertyItem == null || dynamicsPropertyItem.TemplateID != Templates.DynamicsData.Property.ID)
            {
                return null;
            }

            var propertyECTPotential = dynamicsPropertyItem[Templates.DynamicsData.Property.TradingStandardsFields.PropertyPotentialECT];

            if (int.TryParse(propertyECTPotential, out var cleanValue))
            {
                return cleanValue;
            }

            return null;
        }
    }
}