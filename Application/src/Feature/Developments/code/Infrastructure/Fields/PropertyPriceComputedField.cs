using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data.Items;

namespace BG.Feature.Developments.Infrastructure.Fields
{
    public class PropertyPriceComputedField : AbstractComputedIndexField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            Item dynamicsPropertyItem = (indexable as SitecoreIndexableItem);

            if (dynamicsPropertyItem == null || dynamicsPropertyItem.TemplateID != Templates.DynamicsData.Property.ID)
            {
                return null;
            }

            var propertyPrice = dynamicsPropertyItem.Fields[Templates.DynamicsData.Property.Fields.Price].Value;

            if (!string.IsNullOrWhiteSpace(propertyPrice) && double.TryParse(propertyPrice, out var cleanPrice))
            {
                return cleanPrice;
            }

            return null;
        }
    }
}