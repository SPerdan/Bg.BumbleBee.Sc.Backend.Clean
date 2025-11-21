using BingMapsSDSToolkit;
using System.Collections.Generic;

namespace BG.Foundation.Maps.Utils
{
    public interface IBoundaryAlgorithm
    {
        bool IsInside(GeodataLocation p, IEnumerable<GeodataLocation> polygon);
    }
}
