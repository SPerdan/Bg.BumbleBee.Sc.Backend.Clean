using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ContentImport
{
    [ExcludeFromCodeCoverage]
    public static class Constants
    {
        public static class MimeType
        {
            public const string Image = "image/";
        }

        public static class QueryTemplates
        {
            public const string GetItemByFieldValueQuery = "{0}/*[@@templateid='{1}' and CompareCaseInsensitive(@{2},'{3}')]";

            public const string GetItemByNameValueQuery = "{0}//*[@@templateid='{1}' and @@name='{2}']";
        }

        public static class Settings
        {
            public static class PropertyImportSettings
            {
                private static string _importDatabase;

                private static string _dynamicDevelopmentsRootPath;

                private static string _mhpDevelopmensRootPath;

                public static string DefaultImportDatabase =>
                    _importDatabase ?? (_importDatabase =
                        Sitecore.Configuration.Settings.GetSetting("defaultImportDatabase"));

                public static string DynamicDevelopmentsRootPath =>
                    _dynamicDevelopmentsRootPath ?? (_dynamicDevelopmentsRootPath = 
                        Sitecore.Configuration.Settings.GetSetting("dynamicDevelopmentsRootPath"));

                public static string MHPDevelopmentsRootPath =>
                    _mhpDevelopmensRootPath ?? (_mhpDevelopmensRootPath =
                        Sitecore.Configuration.Settings.GetSetting("mhpDevelopmentsRootPath"));
            }
        }
    }
}