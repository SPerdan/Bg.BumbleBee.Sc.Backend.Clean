using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.Common
{
    [ExcludeFromCodeCoverage]
    public static class Constants
    {
        public const string MobilePropertyHeaderImageFolder = "Mobile";

        public static class Languages
        {
            public const string LanguagesPath = "LanguagesPath";
            public const string ChineseLanguageIsoCode = "ChineseLanguageIsoCode";
        }

        public static class EmailTemplate
        {
            public const string WelcomeEmailTemplate = "WelcomeEmailTemplate";
        }

        public static class MHPPageItemNames
        {
            public const string MHPAboutMyDevelopmentPageName = "About My Development";
        }

        public static class UserRoles
        {
            public const string Purchaser = "Purchaser";
            public const string Assignee = "Assignee";
        }

        public static class MyHomePage
        {
            public const string MyHomePageItem = "my-home";
        }

        public static class Media
        {
            public static class MimeTypes
            {
                public const string imageSVG = "image/svg+xml";
            }
        }

        public static class SettingsItems
        {
            public const string PropertyHeaderImageCarousel = "PropertyHeaderImageCarousel";
        }

        public static class Personalization
        {
            public static class MobileHeaderImageCarousel
            {
                public const string RenderingItem = "ImageCarousel";
            }
            public static class VideoHeroComponent
            {
                public const string RenderingItem = "VideoHeroComponent";
            }
        }

        public static class DeveloperLog
        {
            public static class Param
            {
                public const string Name = "addDeveloperLog";
            }

            public static class SessionVariable
            {
                public const string Name = "BgDeveloperLog";
            }
        }

        public static class TrackingQueryParameterValues
        {
            public const string Path = "UTMExceptionsPath";
            public const string ApplicationVariable = "UTMExceptions";
            public const string Any = "_any_";
            public const string UtmParameters = "UtmParameters";
            public static ID UtmParametersFolderId = new ID("{B2D2FDFF-04F1-4C25-80C0-B4C5A2968EBB}");
        }

        public const string Success = "<strong>SUCCESS</strong>";
    }
}