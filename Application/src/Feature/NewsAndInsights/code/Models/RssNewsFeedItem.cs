using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.NewsAndInsights.Models
{
    [ExcludeFromCodeCoverage]
    public class RssNewsFeedItem
    {
        public string Title { get; set; }

        public string PubDate { get; set; }

        public string Link { get; set; }

        public string Description { get; set; }

        public string ImageUrl { get; set; }

        public string ImageType { get; set; }

        public string ImageSize { get; set; }
    }
}