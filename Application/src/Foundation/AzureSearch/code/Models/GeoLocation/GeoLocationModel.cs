using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.AzureSearch.Models.GeoLocation
{
    [ExcludeFromCodeCoverage]
    public class GeoLocationModel
    {
        [JsonProperty("coordinates")]
        public List<double> Coordinates { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        public bool WithinRadius(double latitude, double longitude, string fieldName, double distance, bool orderByDistance, int maxResults)
        {
            return true;
        }
    }
}