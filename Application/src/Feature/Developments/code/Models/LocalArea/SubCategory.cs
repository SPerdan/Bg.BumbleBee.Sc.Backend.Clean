using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.LocalArea
{
    [ExcludeFromCodeCoverage]
    public class SubCategory
    {
        public string Title { get; set; }
        public string Icon { get; set; }
        public IEnumerable<Place> Places { get; set; }
    }
}