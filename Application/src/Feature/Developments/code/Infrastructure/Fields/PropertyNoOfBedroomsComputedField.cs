using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data.Items;

namespace BG.Feature.Developments.Infrastructure.Fields
{
    public class PropertyNoOfBedroomsComputedField : AbstractComputedIndexField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            Item dynamicsPropertyItem = (indexable as SitecoreIndexableItem);

            if (dynamicsPropertyItem == null || dynamicsPropertyItem.TemplateID != Templates.DynamicsData.Property.ID)
            {
                return null;
            }

            var propertyNoOfBedrooms = dynamicsPropertyItem.Fields[Templates.DynamicsData.Property.Fields.NoOfBedrooms].Value;

            if (!string.IsNullOrWhiteSpace(propertyNoOfBedrooms) && int.TryParse(propertyNoOfBedrooms, out var noOfBedrooms))
            {
                return noOfBedrooms;
            }

            return null;
        }
    }
}