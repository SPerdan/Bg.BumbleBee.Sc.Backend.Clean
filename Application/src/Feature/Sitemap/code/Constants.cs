using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Sitemap
{
    [ExcludeFromCodeCoverage]
    public static class Constants
    {
        public static class IndexFields
        {
            public const string ChangeFreq = "change_frequency_s";
            public const string Priority = "priority_s";
            public const string LastModified = "compat_prefix___updated_dt";
            public const string ItemUrl = "itemurl_s";
            public const string IncludeInSearchResultsAndSitemap = "includeinsearchresultsandsitemap_b";
        }

        public static class SettingsItems
        {
            public const string SitemapRootPath = "SitemapRootPath";
        }

        public static class XmlSettings
        {
            public const string ContentType = "text/xml; charset=utf-8";
            public const string XmlVersion = "1.0";
            public const string XmlEncoding = "UTF-8";
            public const string UrlSet = "urlset";
            public const string XmlnsAttribute = "xmlns";
            public const string XmlnsAttributeValue = "http://www.sitemaps.org/schemas/sitemap/0.9";
            public const string UrlNode = "url";
            public const string LocNode = "loc";
            public const string LastModNode = "lastmod";
            public const string ChangeFreqNode = "changefreq";
            public const string PriorityNode = "priority";
            public const string SitemapIndexElement = "sitemapindex";
            public const string SitemapNode = "sitemap";
        }

        public static class GeneralSettings
        {
            public const string WhiteSpaceCharacter = " ";
            public const string DashCharacter = "-";
            public const string StringFormat = "yyyy-MM-ddTHH:mm:ssK";
        }
    }
}