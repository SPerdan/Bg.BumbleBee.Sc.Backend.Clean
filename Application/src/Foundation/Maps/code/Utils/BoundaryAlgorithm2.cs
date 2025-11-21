using BingMapsSDSToolkit;
using System.Collections.Generic;
using System.Linq;

namespace BG.Foundation.Maps.Utils
{
    public class BoundaryAlgorithm2 : IBoundaryAlgorithm
    {
        public bool IsInside(GeodataLocation p, IEnumerable<GeodataLocation> polygon)
        {
            bool result = false;
            var a = polygon.Last();
            foreach (var b in polygon)
            {
                if ((b.Latitude == p.Latitude) && (b.Longitude == p.Longitude))
                    return true;

                if ((b.Longitude == a.Longitude) && (p.Longitude == a.Longitude) && (a.Latitude <= p.Latitude) && (p.Latitude <= b.Latitude))
                    return true;

                if ((b.Longitude < p.Longitude) && (a.Longitude >= p.Longitude) || (a.Longitude < p.Longitude) && (b.Longitude >= p.Longitude) && (b.Latitude + (p.Longitude - b.Longitude) / (a.Longitude - b.Longitude) * (a.Latitude - b.Latitude) <= p.Latitude))
                {
                    result = !result;
                }
                a = b;
            }
            return result;
        }
    }
}
