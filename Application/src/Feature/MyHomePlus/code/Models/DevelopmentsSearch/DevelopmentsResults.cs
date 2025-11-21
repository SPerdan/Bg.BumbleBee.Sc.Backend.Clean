using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.DevelopmentsSearch
{
    [ExcludeFromCodeCoverage]
    public class DevelopmentsResults
    {
        public IEnumerable<DynamicsDevelopments> Items { get; set; }
    }
}