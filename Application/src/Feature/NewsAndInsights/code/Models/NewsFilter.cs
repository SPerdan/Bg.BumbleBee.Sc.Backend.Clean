using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.NewsAndInsights.Models
{
    [ExcludeFromCodeCoverage]
    public class NewsFilter
    {
        [JsonProperty("id")]
        public string FilterId { get; set; }

        [JsonProperty("opt")]
        public string FilterValue { get; set; }
    }
}