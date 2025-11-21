using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data.Items;

namespace BG.Feature.Developments.Infrastructure.Fields
{
    public class ServiceChargeRateComputedField : AbstractComputedIndexField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            Item dynamicsPropertyItem = (indexable as SitecoreIndexableItem);

            if (dynamicsPropertyItem == null || dynamicsPropertyItem.TemplateID != Templates.DynamicsData.Property.ID)
            {
                return null;
            }

            var serviceChargeRate = dynamicsPropertyItem[Templates.DynamicsData.Property.TradingStandardsFields.ServiceChargeRate];

            if (double.TryParse(serviceChargeRate, out var cleanValue))
            {
                return cleanValue;
            }

            return null;
        }
    }
}