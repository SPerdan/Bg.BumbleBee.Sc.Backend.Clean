using System.Diagnostics.CodeAnalysis;

namespace BG.Project.BGWebsite.PortalFeed.Models
{
    [ExcludeFromCodeCoverage]
    public class PortalFeedBuilderSettings
    {
        public string FeedName { get; set; }
        public string FeedVersion { get; set; }
        public string FilterByStatus { get; set; }
        public string FileName { get; set; }        
        public int MaximumNumberOfImagesPerDevelopment { get; set; }
    }
}