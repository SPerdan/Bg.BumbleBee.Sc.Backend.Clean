using BG.Foundation.JsonResults.Models.TableConfigurations;
using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHome.Models.SavedSearchesAndSearchHistory
{
    [ExcludeFromCodeCoverage]
    public class SearchHistoryItemAction
    {
        [JsonProperty("save")]
        public TableActionData SaveSearch { get; set; }

        [JsonProperty("view")]
        public TableActionData View { get; set; }
    }
}