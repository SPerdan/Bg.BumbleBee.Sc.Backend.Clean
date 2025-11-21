using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models
{
    [ExcludeFromCodeCoverage]
    public class PropertyFloorPlan
    {
        public IEnumerable<PropertyFloorPlanItem> PropertyFloorPlanItems { get; set; }
        public Item DataSourceItem { get; set; }

        public PropertyFloorPlan()
        {
            PropertyFloorPlanItems = new List<PropertyFloorPlanItem>();
        }
    }
}