using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Sitemap
{
    [ExcludeFromCodeCoverage]
    public static class Templates
    {
        public static class HomePage
        {
            public static readonly ID ID = new ID("{5A1D0367-7514-48BB-8202-8413A0986EBD}");
        }

        public static class NewsAndInsights
        {
            public static readonly ID ID = new ID("{70BC68D0-2E5D-4F10-BED7-B6631CAE964C}");
        }

        public static class NewsLandingPage
        {
            public static readonly ID ID = new ID("{FA2AA10D-9397-436A-8D74-B04BBB9B125D}");
        }

        public static class NewsArticles
        {
            public static readonly ID ID = new ID("{346B0B29-2FA5-4B2F-8963-7EA1279FA2FD}");
        }

        public static class BerkeleyInspirationArticles
        {
            public static readonly ID ID = new ID("{6557848E-7A5A-4A69-8EA9-C33D94120E5B}");
        }

        public static class OtherDevelopmentsProjects
        {
            public static readonly ID ID = new ID("{A0C54AED-9948-473D-B665-2491DADA89A1}");
        }

        public static class DevelopmentCityPage
        {
            public static readonly ID ID = new ID("{3E5944D8-921E-4A53-AD96-8664D5EDB525}");
        }

        public static class DevelopmentAreaPage
        {
            public static readonly ID ID = new ID("{7C9A78B1-C65D-44AC-A024-42758F997313}");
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
            public static readonly ID ID = new ID("{0ED64CCD-CB1E-4AD6-BB65-EC463178B203}");
        }

        public static class SitemapIndex
        {
            public static readonly ID ID = new ID("{B533B148-EE92-42D3-AD71-68140DD7FF8E}");
        }

        public static class SitemapItem
        {
            public static readonly ID ID = new ID("{A28B3E4D-DCF0-4F0C-93E9-CF1F714C4EF4}");

            public static class Fields
            {
                public static readonly ID SitemapRoot = new ID("{BF2FA850-B578-4ADB-80D1-569DC71B5C4D}");
            }
        }

        public static class Sitemaps
        {
            public static readonly ID ID = new ID("{4CC72F5E-4530-41C7-8E54-09644DA70676}");

            public static class Fields
            {
                public static readonly ID GeneralSitemap = new ID("{4ED807C6-9AE4-4447-BE0A-4A595165C6A3}");
            }
        }
    }
}