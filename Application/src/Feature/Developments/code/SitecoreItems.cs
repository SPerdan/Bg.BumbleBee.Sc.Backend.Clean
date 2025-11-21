using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments
{
    [ExcludeFromCodeCoverage]
    public static class SitecoreItems
    {
        public static class QuickAccessMenuMobileItemTypes
        {
            public static readonly ID PhoneItem = new ID("{FC5B74B3-5E5D-4078-91CF-AD8235372C13}");

            public static class Fields
            {
                public static readonly ID CssClass = new ID("{909562EA-AE82-4994-A7DF-F1CB82855F62}");
            }
        }
        public static class QuickAccessMenuItemTypes
        {
            public static readonly ID ButtonItem = new ID("{1F14F630-E5D4-4AB0-9F51-FDC2878029DA}");

            public static class Fields
            {
                public static readonly ID Value = new ID("{70DA1EE2-A107-49BC-A873-B5133F307CFB}");
                public static readonly string ButtonType = "button";
            }
        }

        public static class PropertyItem
        {
            public static readonly ID ID = new ID("{C052BC83-B5FE-40D6-B8A9-62411DD07EF1}");
        }

        public static class Renderings
        {
            public static readonly ID GalleryID = new ID("{74AEA31F-E9E3-4A03-BAB5-1F7721A67D01}");
            public static readonly ID ImageCarouselID = new ID("{7530B9D8-E424-4204-8F47-FC5506D180C4}");
            public static readonly ID DevelopmentLogoID = new ID("{A6EFBD33-D03C-4FF6-9755-5D8268C30A77}");
            public static readonly ID RegisterInterestContainerID = new ID("{C2D9E913-BE69-4DD9-8E6D-8B654EEECD0F}");
            public static readonly ID VideoHeroComponentID = new ID("{DABD5F4D-1221-4223-B348-07D4646291EB}");
            public static readonly ID DevelopmentLocalAreaId = new ID("{8F4B4A8C-8937-4DBE-B209-DBF46C29ECBC}");
        }

        public static class AvailableUnitsSettings
        {
            public static readonly ID Key = new ID("{69ECF786-F332-4F17-AAB8-88D80A3C48F4}");
        }

        public static class PropertyEnergyEfficiencyBandsFolder
        {
            public static readonly ID ID = new ID("{F7F5C8AC-808C-4911-BA91-CA0529829E1F}");
        }

        public static class DownloadContentCard
        {
            public static readonly ID ID = new ID("{61E4B390-FD84-4BF9-8377-4135B69DEB16}");
        }
    }
}