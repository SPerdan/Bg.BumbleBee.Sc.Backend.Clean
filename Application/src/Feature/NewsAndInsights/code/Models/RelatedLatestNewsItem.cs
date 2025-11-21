using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.NewsAndInsights.Models
{
    [ExcludeFromCodeCoverage]
    public class RelatedLatestNewsItem
    {
        public string Title { get; set; }
        public string ShortDescription { get; set; }
        public string Date { get; set; }
        public string LinkHref { get; set; }
    }
}