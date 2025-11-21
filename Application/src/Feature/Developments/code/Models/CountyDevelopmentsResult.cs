using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models
{
    [ExcludeFromCodeCoverage]
    public class CountyDevelopmentsResult
    {
        public IEnumerable<CountyDevelopmentsItem> Items { get; set; }
    }
}