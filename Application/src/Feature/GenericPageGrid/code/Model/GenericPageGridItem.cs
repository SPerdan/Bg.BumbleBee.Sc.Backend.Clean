using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.GenericPageGrid.Model
{
    [ExcludeFromCodeCoverage]
    public class GenericPageGridItem
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("imageUrl")]
        public string ImageUrl { get; set; }

        [JsonProperty("date")]
        public string Date { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        [JsonProperty("linkText")]
        public string LinkText { get; set; }

        [JsonProperty("tooltip")]
        public string LinkTootltip { get; set; }

    }
}