using System.Diagnostics.CodeAnalysis;

namespace BG.Project.BGWebsite
{
    [ExcludeFromCodeCoverage]
    public static class Constants
    {
        public static class SitecoreData
        {
            public const string WebDatabase = "web";
            public const string ItemNotFoundUrl = "ItemNotFoundUrl";
            public const string DefaultPageNotFoundUrl = "/404";
            public const string PropertyNotReleasedNotFoundPage = "PropertyNotReleasedNotFoundPage";
            public const string MhpPath = "/my-home/developments";
        }

        public static class ApiPaths
        {
            public const string SearchApi = "search_api/";
            public const string Api = "api/";
            public const string FormBuilder = "/formbuilder";
            public const string SitecoreApi = "sitecore/api";
            public const string ApiSitecore = "api/sitecore";
            public const string LayoutsSystem = "layouts/system";
        }

        public static class SettingsItems
        {
            public const string MapIntegrationScript = "MapIntegrationScript";

            public static class SettingsItemField
            {
                public const string Value = "Value";
            }

            public static class MinificationProcessControl
            {
                public const string ExcludedUrlPaths = "{B5ADFB76-37D6-4E11-85FF-32C416F3BA75}";
                public const string ProcessEnabled = "{A4D1793E-7655-4A98-A02B-F02D6EEFE558}";
            }
        }

        public static class CharactersSettings
        {
            public const string DashCharacter = "-";
            public const string WhitespaceCharacter = " ";
        }

        public static class PortalFeedData
        {
            public const string PriceQualifierDefaultValue = "none";
            public const string DefaultDevice = "default";
            public const string Sitemap = "sitemap";
            public const string Floorplan = "floorplan";
            public const string Pattern = "[*,%#^]";
            public const string Apostrophe = "'";
            public const string Backtick = "`";
            public const string Ampersand = "&";
            public const string AmpersandAMP = "&amp;";
            public const string Dash = "-";
            public const string CurrencyRegex = @"\p{Sc}";

        }

        public static class AssetsVersions
        {
            public const string JSJQueryVersion = "jquery-3.4.1.min.js";
        }

        public static class Redirect
        {
            public static class GlobalSettings
            {
                public const string Settings = "Redirect.GlobalSettings";
                public const string DefaultSettings = "/sitecore/content/Redirect/GlobalSettings";
            }
        }
    }
}