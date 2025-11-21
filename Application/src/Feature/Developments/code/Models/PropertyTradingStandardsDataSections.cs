using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models
{
    [ExcludeFromCodeCoverage]
    public class PropertyTradingStandardsDataSections
    {
        public List<string[]> TenureData { get; set; }
        public List<string[]> CouncilData { get; set; }
        public List<string[]> ServiceChargeData { get; set; }

        public PropertyTradingStandardsDataSections()
        {
            TenureData = new List<string[]>();
            CouncilData = new List<string[]>();
            ServiceChargeData = new List<string[]>();
        }
    }
}