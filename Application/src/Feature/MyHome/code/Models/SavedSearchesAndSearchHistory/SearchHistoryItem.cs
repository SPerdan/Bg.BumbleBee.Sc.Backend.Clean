using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHome.Models.SavedSearchesAndSearchHistory
{
    [ExcludeFromCodeCoverage]
    public class SearchHistoryItem
    {
        [JsonProperty("fields")]
        public Dictionary<string, object> FieldItems { get; set; }

        [JsonProperty("actions")]
        public SearchHistoryItemAction Actions { get; set; }

        [JsonProperty("configuration")]
        public ItemConfiguration Configuration { get; set; }
    }
}