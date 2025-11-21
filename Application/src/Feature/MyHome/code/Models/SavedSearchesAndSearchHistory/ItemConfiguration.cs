using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHome.Models.SavedSearchesAndSearchHistory
{
    [ExcludeFromCodeCoverage]
    public class ItemConfiguration
    {
        [JsonProperty("isSaved")]
        public bool IsSaved { get; set; }
    }
}