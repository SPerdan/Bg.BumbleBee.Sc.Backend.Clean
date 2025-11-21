using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.LocalArea
{
    [ExcludeFromCodeCoverage]
    public class Place
    {
        public string Title { get; set; }
        public string Address { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string PostCode { get; set; }
    }
}