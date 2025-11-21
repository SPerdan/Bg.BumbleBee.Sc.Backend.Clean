using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Awards.Models
{
    [ExcludeFromCodeCoverage]
    public class AwardItem
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("imageUrl")]
        public string ImageUrl { get; set; }

        [JsonProperty("date")]
        public string Date { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }
}