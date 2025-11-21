using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models
{
    [ExcludeFromCodeCoverage]
    public class DevelopmentBaseData
    {
        public string DevelopmentName { get; set; }

        public string DevelopmentAddress { get; set; }

        public string PriceRange { get; set; }

        public string ImageUrl { get; set; }

        public string DevelopmentUrl { get; set; }
    }
}