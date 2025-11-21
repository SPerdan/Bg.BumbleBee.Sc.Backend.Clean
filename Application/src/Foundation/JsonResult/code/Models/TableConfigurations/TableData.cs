using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.JsonResults.Models.TableConfigurations
{
    [ExcludeFromCodeCoverage]
    public class TableData<T> : ITableData<T>
    {
        [JsonProperty("headings")]
        public IDictionary<string, string> Headings { get; set; }

        public ITableConfig Configuration { get; set; }

        [JsonProperty("items")]
        public IEnumerable<T> Items { get; set; }
    }
}