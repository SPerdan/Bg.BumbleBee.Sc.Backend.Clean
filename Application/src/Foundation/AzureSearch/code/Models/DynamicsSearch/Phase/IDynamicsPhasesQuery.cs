using BG.Foundation.AzureSearch.Models.AzureSearch;
using System.Collections.Generic;

namespace BG.Foundation.AzureSearch.Models.DynamicsSearch.Phase
{
    public interface IDynamicsPhasesQuery : IQuery
    {
        string DevelopmentId { get; set; }
        string PhaseId { get; set; }
        IEnumerable<string> PhaseIds { get; set; }
    }
}