using Sitecore.Data;
using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.AzureSearch.Models.AzureSearch
{
    [ExcludeFromCodeCoverage]
    public class SearchSettingsBase : ISearchSettings
    {
        public Item Root { get; set; }
        public IEnumerable<ID> Templates { get; set; }
    }
}