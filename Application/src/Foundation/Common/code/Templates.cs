using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.Common
{
    [ExcludeFromCodeCoverage]
    public static class Templates
    {
        public static class ErrorPage
        {
            public static readonly ID ID = new ID("{2F82E494-A50D-4104-A762-E131247BABC5}");
        }

        public static class Robots
        {
            public static readonly ID ID = new ID("{3C0EAC7A-CED9-487B-8AD3-D1E7157C196F}");

            public static class Fields
            {
                public static readonly ID RobotsTxt = new ID("{943BF3A4-CA28-4A37-9228-24C443733209}");
            }
        }

        public static class BingApiDown
        {
            public static class Fields
            {
                public static readonly ID ApiDownMessage = new ID("{6CCD2245-CD8F-45F3-B996-3144409268B0}");
                public static readonly ID ApiDownImage = new ID("{7024ACF2-EC62-4F30-B207-8D7BC93ECACD}");
            }
        }

        public static class DevelopmentPage
        {
            public static readonly ID ID = new ID("{6C0DA616-AE70-4E5B-AEED-77AFDCC38728}");
        }

        public static class PhasePage
        {
            public static readonly ID ID = new ID("{37469EDA-3FB1-4500-B023-1E809E900E2B}");
        }

        public static class PropertyPage
        {
            public static readonly ID ID = new ID("{ECE328B4-D2D9-4024-BF86-B64114B33566}");

            public static class Fields
            {
                public static readonly ID DevelopmentId = new ID("{CC25395B-F6C9-422F-A277-8E31E01D6A02}");
                public static readonly ID PhaseId = new ID("{CC25395B-F6C9-422F-A277-8E31E01D6A02}");
                public static readonly ID SiteCode = new ID("{E88EB565-FA67-4C98-B5FD-56FE73B04CF6}");
                public static readonly ID PlotCode = new ID("{93C75C5C-28D7-4FB6-AE86-A1941FF7322B}");
            }
        }

        public static class ImageCarousel
        {
            public static readonly ID ID = new ID("{64CDF156-2DCA-49BA-9017-7B58A07B0361}");
            public static class Fields
            {
                public static readonly ID ImageItems = new ID("{84D862A9-4237-4992-97FB-23AC21788009}");
            }
        }

        public static class VideoHeader
        {
            public static readonly ID ID = new ID("{C8D9B9C6-796D-4473-983D-39730D6399B2}");
            public static class Fields
            {
                public static readonly ID FullViewVideo = new ID("{3066CB5A-3658-42E1-8C95-1B488625ACB1}");
            }
        }

        public static class ImageCarouselSlide
        {
            public static readonly ID ID = new ID("{89398406-A647-4675-A6B6-23CA93D3379A}");
        }

        public static class DeveloperLog
        {
            public static readonly ID ID = new ID("{1332E7CF-C8F8-4B2C-8B25-FEFA637FD521}");

            public static class Fields
            {
                public static readonly ID EnableDeveloperLog = new ID("{CF447A6A-7CF8-4D6E-BEB8-F2A29BDE3F15}");
            }
        }

        public static class WebsiteMetadata
        {
            public static readonly ID ID = new ID("{83B34FFF-0BAB-4CAC-ABE9-871A29DFE638}");

            public static class Fields
            {
                public static readonly ID GoogleTagScript = new ID("{61844663-0940-4CDD-B15D-51202A1E9D1C}");
                public static readonly ID GoogleTagNoScript = new ID("{363D9094-0035-409B-A6C4-98A74D393E22}");
            }
        }

        public static class APISettings
        {
            public static class Fields
            {
                public static readonly ID IpAddresses = new ID("{3B902930-D63F-4004-94C4-911FDD4068D1}");
                public static readonly ID HashKey = new ID("{24C3FB4C-D29C-41F9-B059-A4EF6CD7BD97}");
                public static readonly ID Username = new ID("{915859F1-1EE3-4652-956D-9D0F9996D445}");
            }
        }

        public static class BrightEdge
        {
            public static readonly ID ID = new ID("{6166240D-A4B6-43CB-8B83-DE133AE8C64B}");

            public static class Fields
            {
                public static readonly ID Enable = new ID("{9E1E01F9-FA20-4376-8DB1-A07CBC1E338D}");
                public static readonly ID Script = new ID("{F53D98B2-70B4-4F3B-8CB1-FF248B1011DD}");
                public static readonly ID FooterMarkup = new ID("{72E0D4E9-88B4-4C1F-B3DD-E502553D84A6}");
            }
        }

        public static class TrackingDetailCookieAPISettings
        {
            public static class Fields
            {
                public static readonly ID IpAddresses = new ID("{3B902930-D63F-4004-94C4-911FDD4068D1}");
                public static readonly ID HashKey = new ID("{24C3FB4C-D29C-41F9-B059-A4EF6CD7BD97}");
                public static readonly ID Username = new ID("{915859F1-1EE3-4652-956D-9D0F9996D445}");
            }
        }

        public static class TrackingQueryParameter
        {
            public static readonly ID ID = new ID("{802CF7FE-AE78-46A0-9905-A7D97ED90EEE}");

            public static class Fields
            {
                public static readonly ID TrackingQueryParameterValues = new ID("{E6A42EBC-0EF9-49DC-AD1F-430DBEEA9DAA}");
            }
        }

        public static class UtmParams
        {
            public static readonly ID ID = new ID("{E4BEE86C-465E-455B-8825-58CA58B1CEF7}");

            public static class Fields
            {
                public static readonly ID Value = new ID("{70DA1EE2-A107-49BC-A873-B5133F307CFB}");
            }
        }
    }
}