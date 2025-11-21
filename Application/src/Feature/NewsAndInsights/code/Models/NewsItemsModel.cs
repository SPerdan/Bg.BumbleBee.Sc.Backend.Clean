using BG.Foundation.Common.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.NewsAndInsights.Models
{
    [ExcludeFromCodeCoverage]
    public class NewsItemsModel : PaginationModel
    {
        public IEnumerable<NewsItem> NewsItems { get; set; }

        public Filters NewsFilters { get; set; }

        public string CurrentBrand { get; set; }

        public string CurrentCategory { get; set; }

        public string CurrentType { get; set; }

        [JsonProperty("keyword")]
        public string QueryString { get; set; }
    }
}