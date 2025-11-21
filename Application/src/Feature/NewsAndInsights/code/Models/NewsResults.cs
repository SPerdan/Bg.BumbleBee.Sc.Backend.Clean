using BG.Foundation.Common.Models;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.NewsAndInsights.Models
{
    [ExcludeFromCodeCoverage]
    public class NewsResults : PaginationModel
    {
        public IEnumerable<NewsItem> NewsItems { get; set; }

        public Filters NewsFilters { get; set; }
    }
}