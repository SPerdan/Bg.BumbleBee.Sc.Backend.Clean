using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Navigation
{
    [ExcludeFromCodeCoverage]
    public static class Constants
    {
        public static class SubmenuNames
        {
            public const string Development = "Development";
        }

        public static class SubmenuDevelopmentPaths
        {
            public static readonly string DevelopmentsMenuSettingsPath = "/Home/SiteSettings/NavigationSettings/DevelopmentsMenus/DevelopementPageMenu";

            public static readonly string PhasesMenuSettingsPath = "/Home/SiteSettings/NavigationSettings/DevelopmentsMenus/PhasePageMenu";

            public static readonly string PropertiesMenuSettngsPath = "/Home/SiteSettings/NavigationSettings/DevelopmentsMenus/PropertyPageMenu";

            public static readonly string CommercialUnitsMenuSettingsPath = "/Home/SiteSettings/NavigationSettings/DevelopmentsMenus/CommercialUnitsMenu";
        }

        public static class TopNavigation
        {
            public const string DevelopmentsMaxColumns = "DevelopmentsMaxColumns";
            public const int DevelopmentsMaxColumnsDefault = 3;
            public const string MaxColumns = "MaxColumns";
            public const int MaxColumnsDefault = 4;
            public const string NoOfItemsInSubmenuColumn = "NoOfItemsInSubmenuColumn";
            public const int NoOfItemsInSubmenuColumnDefault = 10;
            public const string MenuMaxElementsTakenThirdLevel = "MenuMaxElementsTakenThirdLevel";
            public const int MenuMaxElementsTakenThirdLevelDefault = 40;
            public const string GroupLogoPath = "/Home/SiteSettings/GlobalSettings/SiteLogo/SiteLogo";
            public const string DataImage = "data:image/gif;base64,R0lGODlhAQABAAD/ACwAAAAAAQABAAACADs=";
        }

        public static class SettingsItems
        {
            public const string MhpDevelopmentsRootPath = "MhpDevelopmentsRootPath";
            public const string NavigationSearchIcon = "NavigationSearchIcon";
        }

        public static class IndexFields
        {
            public const string PropertySiteCode = "property_sitecode_s";
            public const string PropertyPlotCode = "property_plotcode_s";
        }
    }
}