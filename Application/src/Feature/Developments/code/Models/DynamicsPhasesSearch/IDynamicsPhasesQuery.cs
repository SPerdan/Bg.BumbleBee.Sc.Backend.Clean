using BG.Foundation.AzureSearch.Models.AzureSearch;
using System.Collections.Generic;

namespace BG.Feature.Developments.Models.DynamicsPhasesSearch
{
    public interface IDynamicsPhasesQuery : IQuery
    {
        string DevelopmentId { get; set; }
        string PhaseId { get; set; }
        IEnumerable<string> PhaseIds { get; set; }
    }
}