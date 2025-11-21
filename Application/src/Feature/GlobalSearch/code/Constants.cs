using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.GlobalSearch
{
    [ExcludeFromCodeCoverage]
    public static class Constants
    {
        public static class IndexFields
        {
            public const string IncludeInSearchResultsAndSitemap = "includeinsearchresultsandsitemap_b";

            public const string PageTitle = "page_title_s";

            public const string ShortDescription = "short_description_s";

            public const string ItemUrl = "itemurl_s";

            public const string IsPublic = "is_public";

            public const string WhitelistIp = "whitelist_ip_s";

            public const string Description = "seo_description_s";

            public const string GlobalSearchText = "global_search_text_s";
        }

        public static class SettingsItems
        {
            public const string GlobalSearchRootPath = "GlobalSearchRootPath";
            public const int DefaultItemsPerPage = 10;
        }
    }
}