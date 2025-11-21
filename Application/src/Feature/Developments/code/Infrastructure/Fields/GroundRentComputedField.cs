using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data.Items;

namespace BG.Feature.Developments.Infrastructure.Fields
{
    public class GroundRentComputedField : AbstractComputedIndexField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            Item dynamicsPropertyItem = (indexable as SitecoreIndexableItem);

            if (dynamicsPropertyItem == null || dynamicsPropertyItem.TemplateID != Templates.DynamicsData.Property.ID)
            {
                return null;
            }

            var groundRent = dynamicsPropertyItem[Templates.DynamicsData.Property.TradingStandardsFields.GroundRent];

            if (double.TryParse(groundRent, out var cleanValue))
            {
                return cleanValue;
            }

            return null;
        }
    }
}