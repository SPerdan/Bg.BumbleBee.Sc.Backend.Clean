using BingMapsSDSToolkit;
using System;
using System.Collections.Generic;
using System.Linq;
namespace BG.Foundation.Maps.Utils
{
    public class BoundaryAlgorithm3 : IBoundaryAlgorithm
    {
        public bool IsInside(GeodataLocation p, IEnumerable<GeodataLocation> polygon)
        {
            var (px, py) = ToCartesian(p.Latitude, p.Longitude);
            bool isInside = false;
            int n = polygon.Count();
            for (int i = 0; i < n; i++)
            {
                var lat1 = polygon.ElementAt(i).Latitude;
                var lon1 = polygon.ElementAt(i).Longitude;
                // Wrap around to the first point for the last edge
                var lat2 = polygon.ElementAt((i + 1) % n).Latitude;
                var lon2 = polygon.ElementAt((i + 1) % n).Longitude;
                // Convert the polygon points to Cartesian coordinates
                var (x1, y1) = ToCartesian(lat1, lon1);
                var (x2, y2) = ToCartesian(lat2, lon2);
                // Ray-casting algorithm
                if (((y1 > py) != (y2 > py)) && (px < (x2 - x1) * (py - y1) / (y2 - y1) + x1))
                {
                    isInside = !isInside;
                }
            }
            return isInside;
        }
        private static (double, double) ToCartesian(double lat, double lon)
        {
            // Convert latitude/longitude to 2D Cartesian coordinates (simple projection)
            // Convert degrees to radians
            double latRad = lat * Math.PI / 180.0;
            double lonRad = lon * Math.PI / 180.0;
            // Approximate radius of the Earth in meters
            double R = Constants.GeoSettings.EarthRadius;
            // Convert to Cartesian coordinates
            double x = R * Math.Cos(latRad) * Math.Cos(lonRad);
            double y = R * Math.Cos(latRad) * Math.Sin(lonRad);
            return (x, y);
        }
    }
}