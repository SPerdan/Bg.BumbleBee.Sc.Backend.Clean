using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.PropertiesSearch
{
    [ExcludeFromCodeCoverage]
    public class PriceRange
    {
        public double? Minimum { get; set; }
        public double? Maximum { get; set; }
    }
}