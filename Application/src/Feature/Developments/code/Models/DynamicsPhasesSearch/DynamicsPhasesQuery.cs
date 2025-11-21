using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.DynamicsPhasesSearch
{
    [ExcludeFromCodeCoverage]
    public class DynamicsPhasesQuery : IDynamicsPhasesQuery
    {
        public string QueryText { get; set; }
        public int NoOfResults { get; set; }
        public int Page { get; set; }
        public string DevelopmentId { get; set; }
        public string PhaseId { get; set; }
        public IEnumerable<string> PhaseIds { get; set; }
    }
}