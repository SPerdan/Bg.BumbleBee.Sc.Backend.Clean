using BG.Feature.Developments.Models.PhasesSearch;
using System.Collections.Generic;

namespace BG.Feature.Developments.Services
{
    public interface IPhasesSearchService
    {
        IEnumerable<PhaseItem> SearchPhases(IPhasesQuery query);
    }
}
