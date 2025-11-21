using BG.Foundation.Common.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.GlobalSearch.Models
{
    [ExcludeFromCodeCoverage]
    public class GlobalSearchItems : PaginationModel
    {
        [JsonProperty("items")]
        public IEnumerable<GlobalSearchItem> Items { get; set; }

        [JsonProperty("searchResultsMatches")]
        public string SearchResultsMatches { get; set; }

        [JsonProperty("searchResultsNoMatches")]
        public string SearchResultsNoMatches { get; set; }

        [JsonProperty("searchResultsEmpty")]
        public string SearchResultsEmpty { get; set; }

        [JsonProperty("searchResultsCta")]
        public string ButtonText { get; set; }

        [JsonProperty("keyword")]
        public string QueryString { get; set; }
    }
}