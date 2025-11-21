using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.LocalArea
{
    [ExcludeFromCodeCoverage]
    public class DevelopmentLocalArea
    {
        public string Name { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Icon { get; set; }
        public double MarketingLatitude { get; set; }
        public double MarketingLongitude { get; set; }
        public string MarketingIcon { get; set; }
    }
}