using BG.Foundation.AzureSearch.Models.AzureSearch;
using System.Collections.Generic;

namespace BG.Feature.Developments.Models.PhasesSearch
{
    public interface IPhasesQuery : IQuery
    {
        IEnumerable<string> DynamicsPhaseIds { get; set; }
    }
}
