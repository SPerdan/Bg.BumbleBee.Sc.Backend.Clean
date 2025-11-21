using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.CookiesManager
{
    [ExcludeFromCodeCoverage]
    public static class Constants
    {
        public static class CookieSettings
        {
            public static class TrackingDetailsCookie {
                public const string Name = "trackingDetailsCookie";
                public const int ExpireDays = 84;
                public const string RegexRuleForTrackingCookie = @"[^&=._\-()0-9a-zA-Z\s,]";
            }
            
            public const int TrackingDetailsCookieNameExpireDays = 84;
            public const string SearchHistoryCookieName = "_bgsh";
            
            public const string MhpLanguageCookieName = "_mhplang";
            public const int MhpLanguageCookieExpirationTime = 1;

            public const string GoogleAnalyticsUniqueUserTracker = "_ga";

            public static class OneTrust
            {
                public static class OptanonConsent
                {
                    public const string Name = "OptanonConsent";
                    public const string FunctionalCookies = "C0003";
                    public static class Params
                    {
                        public const string Groups = "groups";
                    }
                }
            }
        }

        public static class CookieKeys
        {
            public const string CookieLaw = "cookie-law";
        }
    }
}