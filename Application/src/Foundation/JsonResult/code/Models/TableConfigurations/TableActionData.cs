using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.JsonResults.Models.TableConfigurations
{
    [ExcludeFromCodeCoverage]
    public class TableActionData
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("timedouturl")]
        public string TimedOutUrl { get; set; }
    }
}