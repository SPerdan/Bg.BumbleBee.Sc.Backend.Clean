using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.JsonResults.Models.TableConfigurations
{
    [ExcludeFromCodeCoverage]
    public class TableFieldsData
    {
        [JsonProperty("fields")]
        public IDictionary<string, object> Fields { get; set; } = new Dictionary<string, object>();
    }
}