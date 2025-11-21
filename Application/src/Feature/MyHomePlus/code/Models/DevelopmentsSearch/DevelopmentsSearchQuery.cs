using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.DevelopmentsSearch
{
    [ExcludeFromCodeCoverage]
    public class DevelopmentsSearchQuery : IDevelopmentsSearchQuery
    {
        public IEnumerable<string> DevelopmentsIds { get; set; }
        public string QueryText { get; set; }
        public int NoOfResults { get; set; }
        public int Page { get; set; }
    }
}