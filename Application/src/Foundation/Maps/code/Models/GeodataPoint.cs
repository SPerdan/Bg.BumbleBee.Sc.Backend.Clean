using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.Maps.Models
{
    [ExcludeFromCodeCoverage]
    public class GeodataPoint
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public GeodataPoint(double latitude, double longitude)
        {
            Latitude = latitude;
            Longitude = longitude;
        }
    }
}