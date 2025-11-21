using BG.Foundation.JsonResults.Models.TableConfigurations;
using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHome.Models.SavedSearchesAndSearchHistory
{
    [ExcludeFromCodeCoverage]
    public class SearchHistoryData : TableFieldsData
    {
        [JsonProperty("actions")]
        public SearchHistoryItemAction Actions { get; set; }

        [JsonProperty("configuration")]
        public ItemConfiguration Configuration { get; set; }
    }
}