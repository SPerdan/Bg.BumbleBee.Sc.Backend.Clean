using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.DevelopmentsSearchPage
{
    [ExcludeFromCodeCoverage]
    public class DevelopmentsSearchResults
    {
        [JsonProperty("configuration")]
        public DevelopmentsConfiguration Configuration { get; set; }
        public IEnumerable<DevelopmentsSearchPageItem> Items { get; set; }
    }
}