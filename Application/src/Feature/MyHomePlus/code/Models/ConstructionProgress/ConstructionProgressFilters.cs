using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.ConstructionProgress
{
    [ExcludeFromCodeCoverage]
    public class ConstructionProgressFilters
    {
        public IEnumerable<Filter> FilterValues { get; set; }
        public int FilterType { get; set; }
        public string PageId { get; set; }
    }
}