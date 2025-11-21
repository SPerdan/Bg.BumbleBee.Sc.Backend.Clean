using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models
{
    [ExcludeFromCodeCoverage]
    public class CountyDevelopmentsItem
    {
        public string Title { get; set; }

        public string CityUrl { get; set; } = string.Empty;

        public IEnumerable<string> DevelopmentIds { get; set; }
    }
}