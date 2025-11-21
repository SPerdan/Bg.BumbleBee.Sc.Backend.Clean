using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.NewsAndInsights.Models
{
    [ExcludeFromCodeCoverage]
    public class DevelopmentNewsModel
    {
        public IEnumerable<NewsItem> NewsItems { get; set; }
        public List<string> ViewAllText { get; set; }
        public List<string> ViewAllLink { get; set; }

        public DevelopmentNewsModel()
        {
            ViewAllText = new List<string>();
            ViewAllLink = new List<string>();
        }
    }
}