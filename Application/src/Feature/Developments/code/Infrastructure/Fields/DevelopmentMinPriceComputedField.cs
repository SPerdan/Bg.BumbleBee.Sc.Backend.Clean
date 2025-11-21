using BG.Feature.Developments.Models.PropertiesSearch;
using Sitecore.ContentSearch;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.Developments.Infrastructure.Fields
{
    public class DevelopmentMinPriceComputedField : BaseReleasedWithPricePropertiesComputedField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            var propertiesResults = (List<PropertyItem>)base.ComputeFieldValue(indexable);

            if (propertiesResults == null || !propertiesResults.Any())
            {
                return null;
            }
            return propertiesResults.Min(p => p.PropertyPrice);
        }
    }
}