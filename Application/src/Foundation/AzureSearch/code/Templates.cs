using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.AzureSearch
{
    [ExcludeFromCodeCoverage]
    public static class Templates
    {
        public static class PageTemplate
        {
            public static readonly ID ID = new ID("{76FA0D8E-5E4B-4E77-B2FB-E134D6D09751}");

            public static class Fields
            {
                public static readonly ID Date = new ID("{6E8724D3-38F1-428F-99ED-8658FF001FF2}");
                public static readonly ID PageTitle = new ID("{99CE1D83-F80D-4A03-9BC4-E9986A9ADDF0}");
                public const string PageTitle_FieldName = "page_title_s";
            }
        }

        public static class DevelopmentsPage
        {
            public static readonly ID ID = new ID("{6C0DA616-AE70-4E5B-AEED-77AFDCC38728}");

            public static class Fields
            {
                public static readonly ID Latitude = new ID("{7757E381-9FD7-4183-877A-F1BF34216369}");
                public static readonly ID Longitude = new ID("{661A1757-573A-49BE-A1FC-1D5E68E9B3E3}");
            }
        }

        public static class InspirationArticle
        {
            public static readonly ID ID = new ID("{6557848E-7A5A-4A69-8EA9-C33D94120E5B}");
        }
        
        public static class PhasePage
        {
            public static readonly ID ID = new ID("{37469EDA-3FB1-4500-B023-1E809E900E2B}");
        }

        public static class Status
        {
            public static readonly ID Item = new ID("{E4BEE86C-465E-455B-8825-58CA58B1CEF7}");

            public static class Fields
            {
                public static readonly ID Value = new ID("{70DA1EE2-A107-49BC-A873-B5133F307CFB}");
            }
        }

        public static class DynamicsData
        {
            public static class Phase
            {
                public static readonly ID ID = new ID("{B84F509E-0CB6-468D-9F8F-37AF1CA0ED00}");
            }
        }
    }
}