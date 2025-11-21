using BG.Foundation.AzureSearch.Models.AzureSearch;
using System.Collections.Generic;

namespace BG.Feature.MyHomePlus.Models.DevelopmentsSearch
{
    public interface IDevelopmentsSearchQuery : IQuery
    {
        IEnumerable<string> DevelopmentsIds { get; set; }
    }
}
