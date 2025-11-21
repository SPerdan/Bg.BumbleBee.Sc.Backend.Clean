using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Inspiration.Models
{
    [ExcludeFromCodeCoverage]
    public class InspirationFilter
    {
        [JsonProperty("id")]
        public string FilterId { get; set; }

        [JsonProperty("opt")]
        public string FilterValue { get; set; }
    }
}