using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Metadata.Models
{
    [ExcludeFromCodeCoverage]
    public class Metadata
    {
        public string OgTitle { get; set; }
        public string OgDescription { get; set; }
        public string CanonicalLink { get; set; }
        public string OgUrl { get; set; }
        public string OgImage { get; set; }
        public string TwitterCard { get; set; }
        public string TwitterImageAlt { get; set; }
        public string OgSiteName { get; set; }
        public string TwitterSite { get; set; }
    }
}