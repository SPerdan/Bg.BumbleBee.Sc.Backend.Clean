using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Metadata
{
    [ExcludeFromCodeCoverage]
    public static class Templates
    {
        public static class Metadata
        {
            public static readonly ID ID = new ID("{30BCA75D-FD05-40F3-9BF6-4E357921ABCD}");

            public static class Fields
            {
                public static readonly ID BrowserTitle = new ID("{6D3BD9C9-859F-4148-8384-8CBC5C7C5AE9}");
                public static readonly ID OgTitle = new ID("{C68BBFF6-636B-4CF6-ACE9-76C3537CAD33}");
                public static readonly ID Description = new ID("{6E391BB2-590A-4C07-81C3-678DC3E309F3}");
                public static readonly ID OgUrl = new ID("{8177C366-DD69-404C-9D20-76ACFE06DEE9}");
                public static readonly ID OgImage = new ID("{A6BB5A51-5331-4AA4-B636-103DDA617BE3}");
                public static readonly ID CanonicalUrl = new ID("{7D41B848-44B4-4B27-9A95-82C404A4980C}");
                public static readonly ID TwitterCard = new ID("{122E4A28-A950-44DE-9BE8-5AD1C526B4F6}");
                public static readonly ID TwitterImageAlt = new ID("{CE2CAAB3-2DF1-4DF4-B2B2-D8B69CCF3959}");
            }
        }

        public static class WebsiteMetadata
        {
            public static readonly ID ID = new ID("{83B34FFF-0BAB-4CAC-ABE9-871A29DFE638}");

            public static class Fields
            {
                public static readonly ID OgSiteName = new ID("{7E55AF21-D8AA-432B-8BE3-56125D57825A}");
                public static readonly ID TwitterSiteName = new ID("{9AD9F113-F8C7-4873-A4B7-8CBD41601949}");
                public static readonly ID GoogleTagScript = new ID("{61844663-0940-4CDD-B15D-51202A1E9D1C}");
                public static readonly ID GoogleTagNoScript = new ID("{363D9094-0035-409B-A6C4-98A74D393E22}");
                public static readonly ID ABTestScript = new ID("{79288EFA-0E39-4FD8-95F7-2B28A6E0A854}");
            }
        }

        public static class NewsArticle
        {
            public static readonly ID ID = new ID("{346B0B29-2FA5-4B2F-8963-7EA1279FA2FD}");

            public static class Fields
            {
                public static readonly ID ImageRequired = new ID("{74E5866F-8F75-4837-8091-3026A4476403}");
            }
        }

        public static class Pages
        {
            public static class PropertyPage
            {
                public static readonly ID ID = new ID("{ECE328B4-D2D9-4024-BF86-B64114B33566}");
            }

            public static class DevelopmentPage
            {
                public static readonly ID ID = new ID("{6C0DA616-AE70-4E5B-AEED-77AFDCC38728}");
                public static class Fields
                {
                    public static readonly ID PageTitle = new ID("{99CE1D83-F80D-4A03-9BC4-E9986A9ADDF0}");
                }
            }

            public static class PhasePage
            {
                public static readonly ID ID = new ID("{37469EDA-3FB1-4500-B023-1E809E900E2B}");
            }
        }

        public static class DynamicsData
        {
            public static class Property
            {
                public static readonly ID ID = new ID("{22E4BFA4-C6E8-40F0-AC36-2CE86CF3B9CD}");
            }

            public static class Phase
            {
                public static readonly ID ID = new ID("{B84F509E-0CB6-468D-9F8F-37AF1CA0ED00}");
            }
        }

        public static class Renderings
        {
            public static readonly ID ImageCarouselID = new ID("{7530B9D8-E424-4204-8F47-FC5506D180C4}");
        }

        public static class ImageCarousel
        {
            public static readonly ID ID = new ID("{64CDF156-2DCA-49BA-9017-7B58A07B0361}");
            public static class Fields
            {
                public static readonly ID ImageItems = new ID("{84D862A9-4237-4992-97FB-23AC21788009}");
            }
        }

        public static class ImageCarouselSlide
        {
            public static readonly ID ID = new ID("{89398406-A647-4675-A6B6-23CA93D3379A}");
            public static class Fields
            {
                public static readonly ID Image = new ID("{910F47A8-7FD1-4F48-BADD-1508BAB84213}");
            }
        }
    }
}