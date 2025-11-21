using BG.Feature.Developments.Models.DynamicsPhasesSearch;
using System.Collections.Generic;

namespace BG.Feature.Developments.Services
{
    public interface IDynamicsPhasesSearchService
    {
        DynamicsPhaseItem SearchDynamicsPhase(IDynamicsPhasesQuery query);
        IEnumerable<DynamicsPhaseItem> SearchDynamicsPhases(IDynamicsPhasesQuery query);
    }
}