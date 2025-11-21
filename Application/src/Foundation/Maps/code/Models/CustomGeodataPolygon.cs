using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.Maps.Models
{
    [ExcludeFromCodeCoverage]
    public class CustomGeodataPolygon
    {
        public List<GeodataPoint> Polygon { get; set; }
    }
}