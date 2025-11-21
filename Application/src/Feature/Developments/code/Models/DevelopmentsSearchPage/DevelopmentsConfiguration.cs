using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.DevelopmentsSearchPage
{
    [ExcludeFromCodeCoverage]
    public class DevelopmentsConfiguration
    {
        [JsonProperty("normalIconPin")]
        public string NormalIconPin { get; set; }
        [JsonProperty("hoverIconPin")]
        public string HoverIconPin { get; set; }
        [JsonProperty("searchItemHasAlert")]
        public bool SearchItemHasAlert { get; set; }
        [JsonProperty("searchItemWasSaved")]
        public bool SearchItemWasSaved { get; set; }
    }
}