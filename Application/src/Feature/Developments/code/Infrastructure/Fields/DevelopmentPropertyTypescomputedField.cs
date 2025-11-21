using BG.Feature.Developments.Models.PropertiesSearch;
using Sitecore.ContentSearch;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.Developments.Infrastructure.Fields
{
    public class DevelopmentPropertyTypesComputedField : BaseReleasedWithPricePropertiesComputedField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            var propertiesResults = (List<PropertyItem>)base.ComputeFieldValue(indexable);

            if (propertiesResults == null || !propertiesResults.Any())
            {
                return null;
            }
            var propertyTypes = new List<string>();

            foreach (var property in propertiesResults)
            {
                if (!propertyTypes.Contains(property.PropertyType))
                {
                    propertyTypes.Add(property.PropertyType);
                }
            }

            return propertyTypes;
        }
    }
}