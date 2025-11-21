using Newtonsoft.Json;
using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.AzureSearch.Models.GeoLocation
{
    [ExcludeFromCodeCoverage]
    public class GeoLocationSearchResultItem
    {
        [JsonProperty(Constants.IndexFields.GeoLocation)]
        public GeoLocationModel GeoLocation { get; set; }

        [JsonProperty(Constants.IndexFields.DevelopmentId)]
        public ID DevelopmentId { get; set; }

        [JsonProperty(Constants.IndexFields.DynamicsRelatedDevelopmentId)]
        public string DynamicsRelatedDevelopmentId { get; set; }
    }
}