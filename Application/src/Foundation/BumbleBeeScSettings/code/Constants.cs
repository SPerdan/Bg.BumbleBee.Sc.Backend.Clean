using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.BumbleBeeScSettings
{
    [ExcludeFromCodeCoverage]
    public static class Constants
    {
        public static class SitecoreExposedApi
        {
            public const string SecurityTokenHeader = "Authorization";
            public const string SecurityTokenSetting = "apiToken";
        }
        public static class SitecoreTerms
        {
            public const string Master = "master";
            public const string Web = "web";
            public const string Core = "core";
            public const string StandardValue = "__Standard Values";
            public const string SiteNameQueryString = "sc_site";
            public const string ItemIdQueryString = "sc_itemid";
            public const string ContentDelivery = "ContentDelivery";
            public const string ShellContextName = "shell";
            public const string ShellModulesContextName = "modules_shell";
        }

        public static class SitecoreConfigurationSettings
        {
            public const string DefineRole = "role:define";
        }

        public static class Paths
        {
            public const string HomePath = "/";
            public const string UrlSchemeSlashes = "://";
            public const string SitePageUrlSettingsItem = "SitePageUrlSettingsItem";
            public const string HttpsScheme = "https";
            public const string AbsoluteUrlPattern = "^(?:[a-z]+:)?//";
        }

        public static class AnchorLinks
        {
            public const string AnchorPrefix = "a";
        }
        public static class QueryStrings
        {
            public const string DevelopmentId = "developmentid";
            public const string PropertyId = "propertyid";
            public const string FormMode = "sc_formmode";
            public const string SiteCode = "sitecode";
            public const string PlotCode = "plotcode";
        }

        public static class DefaultValues
        {
            public const string DefaultItemsToBeDisplayed = "DefaultItemsToBeDisplayed";
            public const string DefaultItemsToBeDisplayedForHighlights = "DefaultItemsToBeDisplayedForHighlights";
            public const string DefaultItemsToBeSlideby = "DefaultItemsToBeSlideby";
            public const string DefaultItemsToBeSlidebyForHighlights = "DefaultItemsToBeSlidebyForHighlights";
            public const string DefaultColumnCount = "DefaultColumnCount";
        }

        public static class SearchHistory
        {
            public const int DefaultItemsStoredInSearchHistoryCookie = 15;
        }

        public static class SavedFavoritePropertiesTypes
        {
            public const string Development = "development";
            public const string Phase = "phase";
            public const string Property = "property";
        }

        public static class HttpStatusCode
        {
            public const string Unauthorized = "401";
            public const string NotFound = "404";
        }
        public static class Separators
        {
            public const string Dash = "-";
            public const string Space = " ";
            public const string Underscore = "_";
        }

        public static class SiteData
        {
            public static readonly string SiteName = "BKWebsite";
            public static readonly string PreviewSiteName = "BKWebsitePreview";
            public static readonly string RootPath = "/BGTenant/GroupWebsite";
        }

        public static class CustomBucketsFolders
        {
            public const string MyHomePropertiesBuckets = "/props/";
        }

        public static class GenericNewsSettings
        {
            public const string RelatedArticlesSettingsPath = "RelatedArticlesSettingsPath";
        }

        public static class MathValues
        {
            public const int Zero = 0;
            public const int Two = 2;
            public const int Three = 3;
        }

        public static class AssetSettings
        {
	        public static readonly string AssetVersionParameter = "{assetVersion}";
	        public static readonly string PackageVersion = "PackageVersion";
        }

        public static class MachineRoles
        {
            public const string ContentManagement = "ContentManagement";
            public const string RoleAttribute = "role:define";
        }

        public static class PublicationStatus
        {
            public const string PublishingTargetsFolder = "{D9E44555-02A6-407A-B4FC-96B9026CAADD}";
            public const string TargetDatabaseField = "{39ECFD90-55D2-49D8-B513-99D15573DE41}";
        }

        public static class PublicationStatusIcons
        {
            public const string UnpublishedIcon = "Applications/32x32/bullet_ball_glass_red.png";
            public const string UnpublishedTooltip = "Not Published";

            public const string SemipublishedIcon = "Applications/32x32/bullet_ball_glass_yellow.png";
            public const string SemipublishedTooltip = "Not Published On All Targets";

            public const string ClickAction = "item:publish(id={0})";
        }

        public static class DevelopmentPageBranch
        {
            public const string BrachID = "{3C7496AB-8F05-42FA-9129-51FADFF44FB7}";
        }

    }
}