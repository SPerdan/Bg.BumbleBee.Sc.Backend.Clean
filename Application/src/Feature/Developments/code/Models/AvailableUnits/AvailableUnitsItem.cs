using BG.Foundation.BumbleBeeScSettings.Models;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.AvailableUnits
{
    [ExcludeFromCodeCoverage]
    public class AvailableUnitsItem
    {
        public string UnitBlock { get; set; }
        public string UnitName { get; set; }
        public string UnitStatus { get; set; }
        public string UnitSquareFootage { get; set; }
        public Button UnitOccupiersButton { get; set; }
        public IEnumerable<AvailableUnitsType> UnitTypes { get; set; }
    }
}