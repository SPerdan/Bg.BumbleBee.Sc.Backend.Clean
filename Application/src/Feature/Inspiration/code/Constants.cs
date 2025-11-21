using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Inspiration
{
    [ExcludeFromCodeCoverage]
    public static class Constants
    {
        public static class CodeSettings
        {
            public const string DefaultNoOfArticlesPerPage = "9";
            public const string URLParamNameSource = "source";
        }

        public static class AllFilters
        {
            public const string AllDevelopments = "1";
            public const string AllCategories = "2";
        }

        public static class SettingsItems
        {
            public const string InspirationArticlesPerPageDefaultNumber = "InspirationArticlesPerPageDefaultNumber";
            public const string InspirationRootPath = "InspirationRootPath";
            public const string InspirationAllFiltersFolderPath = "InspirationAllFiltersFolderPath";
            public const string InspirationDevelopmentsFilterFolderPath = "InspirationDevelopmentsFilterFolderPath";
            public const string InspirationCategoryGroupsFilterFolderPath = "InspirationCategoryGroupsFilterFolderPath";
            public const string InspirationCategoriesFilterFolderPath = "InspirationCategoriesFilterFolderPath";
            public const string HomePath = "/home";
        }

        public static class IndexFields
        {
            public const string InspirationArticleId = "id_1";

            public const string InspirationDevelopments = "inspiration_developments_sm";
            public const string HasInspirationDevelopments = "inspiration_developments_assigned_b";

            public const string InspirationCategories = "inspiration_categories_sm";
            public const string HasInspirationCategories = "inspiration_categories_assigned_b";

            public const string UpdatedDate = "updateddate_dt";
            public const string AllTemplates = "_templates";
            public const string InspirationImageDetails = "baseimage_s";
            public const string InspirationTitle = "page_title_s";
            public const string InspirationDescription = "short_description_s";
            public const string InspirationArticleUrl = "itemurl_s";
        }

        public static class FilterCategories
        {
            public const string InspirationDevelopments = "inspiration_developments";
            public const string InspirationCategories = "inspiration_categories";
        }

        public static class InspirationJSONIDSchema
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

        public static class TopNavigation
        {
            public const string GroupLogoPath = "/Home/SiteSettings/GlobalSettings/SiteLogo/SiteLogo";
        }
    }
}