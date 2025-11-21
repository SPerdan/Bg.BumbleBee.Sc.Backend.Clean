using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.AzureSearch.Models.ApiModels
{
    [ExcludeFromCodeCoverage]
    public class ExtendedPropertyApiModel : PropertyApiItem
    {
        [JsonProperty("hasChineseVersion")]
        public bool HasChineseVersion { get; set; }
    }
}