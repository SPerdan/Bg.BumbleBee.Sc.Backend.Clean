using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.NewsAndInsights
{
    [ExcludeFromCodeCoverage]
    public static class Constants
    {
        public static class IndexFields
        {
            public const string NewsId = "id_1";

            public const string UpdatedDate = "updateddate_dt";

            public const string ContentTypeId = "content_type_s";

            public const string ContentTypes = "contenttypes_sm";

            public const string HasTypes = "hastypes_b";

            public const string Brands = "brands";

            public const string HasBrands = "hasbrands_b";

            public const string Developments = "developments";

            public const string Categories = "categories";

            public const string HasCategories = "hascategories_b";

            public const string AllTemplates = "_templates";

            public const string NewsImageDetails = "articleimageurl_s";

            public const string NewsTitle = "page_title_s";

            public const string NewsDescription = "short_description_s";

            public const string NewsArticleUrl = "itemurl_s";

            public const string IsPinned = "ispinned_b";

            public const string IsBlog = "isblog_b";

            public const string BlogImage = "blogImage_s";

            public const string InspirationArticleId = "id_1";

            public const string InspirationDevelopments = "inspiration_developments_sm";
            public const string HasInspirationDevelopments = "inspiration_developments_assigned_b";
        }

        public static class FilterCategories
        {
            public const string Brands = "brands";

            public const string Developments = "developments";

            public const string Categories = "categories";

            public const string Types = "contenttypes";

            public const string DevelopmentPage = "?dev=1";
        }

        public static class AllFilters
        {
            public const string AllNews = "0";

            public const string AllBrands = "1";

            public const string AllCategories = "2";

            public const string AllTypes = "3";

            public const string NonCorporate = "4";
        }

        public static class SettingsItems
        {
            public const string DefaultNumberOfNewsItemsPerPage = "DefaultNumberOfNewsItemsPerPage";

            public const string MaxNumberOfNewsItemsPerPage = "MaxNumberOfNewsItemsPerPage";

            public const string NewsRootPath = "NewsRootPath";

            public const string NewsBrandsFilterFolderPath = "NewsBrandsFilterFolderPath";

            public const string NewsDevelopmentsFilterFolderPath = "NewsDevelopmentsFilterFolderPath";

            public const string InspirationDevelopmentsFilterFolderPath = "InspirationDevelopmentsFilterFolderPath";

            public const string NewsCategoriesFilterFolderPath = "NewsCategoriesFilterFolderPath";

            public const string NewsTypesFilterFolderPath = "NewsTypesFilterFolderPath";

            public const string NewsAllFiltersFolderPath = "NewsAllFiltersFolderPath";

            public const string HomePath = "/home";
        }

        public static class CodeSettings
        {
            public const string DefaultNoOfArticlesPerPage = "9";
            public const string URLParamNameSource = "source";
        }

        public static class RssFeedSettings
        {
            public const string RssFeedContentType = "text/xml; charset=utf-8";
            public const char ImageSplitter = '|';
            public const string DateFormat = "r";
            public const string WhiteSpaceCharacter = " ";
            public const string DashCharacter = "-";
            public const string FeedTitle = "Feed Title";
            public const string FeedDescription = "Feed Description";
            public const string PubDateXmlElement = "pubDate";
            public const string EnclosureXmlElement = "enclosure";
            public const string UrlXmlAttribute = "url";
            public const string LengthXmlAttribute = "length";
            public const string TypeXmlAttribute = "type";
        }

        public static class RelatedLatestNews
        {
            public const int MaxItems = 5;
            public const int MinCategories = 1;
        }

        public static class BusinessSchema
        {
            public const string TitleToken = "{{pageTitle}}";
            public const string URLToken = "{{friendlyURL}}";
            public const string ModifiedToken = "{{dateModified}}";
            public const string PublishedToken = "{{datePublished}}";
            public const string DecscriptionToken = "{{shortDescription}}";
            public const string ImageToken = "{{imageURL}}";
            public const string ImageHeightToken = "{{imageHeight}}";
            public const string ImageWidthToken = "{{imageWidth}}";
            public const string BrandLogoToken = "{{brandLogoURL}}";
            public const string BrandLogoHeightToken = "{{brandLogoHeight}}";
            public const string BrandLogoWidthToken = "{{brandLogoWidth}}";
        }

        public static class BerkeleyInspirationPage
        {
            public static readonly ID ID = new ID("{C4A92585-17F7-41A0-8D72-7513A7822E8A}");
        }
    }
}