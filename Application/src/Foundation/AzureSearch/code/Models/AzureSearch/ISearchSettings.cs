using Sitecore.Data;
using System.Collections.Generic;

namespace BG.Foundation.AzureSearch.Models.AzureSearch
{
    public interface ISearchSettings : IQueryRoot
    {
        IEnumerable<ID> Templates { get; }
    }
}
