using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.GlobalSearch.Models
{
    [ExcludeFromCodeCoverage]
    public class GlobalSearchItem
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("description")]
        public string ShortDescription { get; set; }

        [JsonProperty("url")]
        public string ItemUrl { get; set; }

        [JsonProperty("relevanceValue")]
        public string RelevanceValue { get; set; }

        [JsonProperty("relevanceText")]
        public string RelevanceText { get; set; }
    }
}