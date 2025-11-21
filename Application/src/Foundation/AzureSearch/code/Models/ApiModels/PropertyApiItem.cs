using Newtonsoft.Json;
using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.AzureSearch.Models.ApiModels
{
    [ExcludeFromCodeCoverage]
    public class PropertyApiItem 
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("siteCode")]
        public string SiteCode { get; set; }

        [JsonProperty("plotCode")]
        public string PlotCode { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonIgnore]
        public ID ItemId { get; set; }
    }
}