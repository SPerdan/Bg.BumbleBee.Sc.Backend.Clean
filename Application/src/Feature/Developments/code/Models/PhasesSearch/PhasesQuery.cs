using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.PhasesSearch
{
    [ExcludeFromCodeCoverage]
    public class PhasesQuery : IPhasesQuery
    {
        public string QueryText { get; set; }
        public int NoOfResults { get; set; }
        public int Page { get; set; }
        public IEnumerable<string> DynamicsPhaseIds { get; set; }

        public PhasesQuery()
        {
            DynamicsPhaseIds = new List<string>();
        }


    }
}