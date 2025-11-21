using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Sitemap.Models
{
    [ExcludeFromCodeCoverage]
    public class SitemapResult
    {
        public string ChangeFreq { get; set; }

        public string Priority { get; set; }

        public string LastModified { get; set; }

        public string ItemUrl { get; set; }
    }
}