using BG.Foundation.Common.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Inspiration.Models
{
    [ExcludeFromCodeCoverage]
    public class InspirationItemsModel : PaginationModel
    {
        public IEnumerable<InspirationItem> InspirationItems { get; set; }

        public InspirationFilters InspirationFilters { get; set; }

        public string CurrentDevelopment { get; set; }

        public string CurrentCategory { get; set; }

        [JsonProperty("keyword")]
        public string QueryString { get; set; }
    }
}