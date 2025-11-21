using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Brand
{
    [ExcludeFromCodeCoverage]
    public static class Templates
    {
        public static class AnchorNavigation
        {
            public static readonly ID ID = new ID("{F71621AC-8706-4161-9CDB-8E2CE1F7E0F1}");

            public static class Fields
            {
                public static readonly ID Brands = new ID("{118E6DDF-5061-4A71-8586-44F64629CF71}");
                public static readonly ID Text = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
                public static readonly ID LogoGroupImage = new ID("{ED2A0428-E48C-4B81-9E2B-11F36142994F}");
            }
        }

        public static class Brand
        {
            public static readonly ID ID = new ID("{027EF0B8-4F30-47BE-9D82-9AE8DE1856E4}");

            public static class Fields
            {
                public static readonly ID Logo = new ID("{E64EABBD-B7B3-43D4-ABB7-E7403F7425BA}");

                public static readonly ID Title = new ID("{62D54E62-1D97-4389-A27F-80FB17BE44F3}");

                public static readonly ID Description = new ID("{E12E7B47-8AC4-48CB-B7AC-CE76E14F42BE}");

                public static readonly ID ImageRight = new ID("{2CFEC0B0-9A7E-4F7E-85A2-254DEEDADDD9}");
                public static readonly ID LinkImageRight = new ID("{0F563AA0-10BD-4190-A039-C384B192271A}");

                public static readonly ID ImageLeft = new ID("{7E8F255F-7390-4FDA-9B8A-B10D0E0ECA7F}");
                public static readonly ID LinkImageLeft = new ID("{16D7A034-F88C-40C5-B6EA-6FC19B850F45}");

                public static readonly ID LinkButtonOurDevelopment = new ID("{3ACBC458-D80F-447F-8586-8CD1B7677760}");
                public static readonly ID LinkButtonExploreMore = new ID("{3ABB8832-BC0A-4793-965A-65DA8CAFCA9D}");
            }
        }

        public static class BrandsList
        {
            public static readonly ID ID = new ID("{027EF0B8-4F30-47BE-9D82-9AE8DE1856E4}");

            public static class Fields
            {
                public static readonly ID Brands = new ID("{7959395D-071B-4935-AB17-514BEB8ED9C4}");
            }
        }
    }
}