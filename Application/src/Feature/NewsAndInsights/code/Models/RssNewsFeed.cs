using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.NewsAndInsights.Models
{
    [ExcludeFromCodeCoverage]
    public class RssNewsFeed
    {
        public IEnumerable<RssNewsFeedItem> FeedItems { get; set; }

        public string Source { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string Link { get; set; }

        public string Language { get; set; }
    }
}