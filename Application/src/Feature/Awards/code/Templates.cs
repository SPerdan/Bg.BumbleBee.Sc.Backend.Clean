using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Awards
{
    [ExcludeFromCodeCoverage]
    public static class Templates
    {
        public static class Award
        {
            public static readonly ID ID = new ID("{BE939125-C967-4628-A4CB-62600B819CC8}");

            public static class Fields
            {
                public static readonly ID AwardTitle = new ID("{62D54E62-1D97-4389-A27F-80FB17BE44F3}");
                public static readonly ID AwardDate = new ID("{6E8724D3-38F1-428F-99ED-8658FF001FF2}");
                public static readonly ID AwardImage = new ID("{910F47A8-7FD1-4F48-BADD-1508BAB84213}");
                public static readonly ID AwardContentText = new ID("{AA893A36-F848-4646-A301-11B9BBCF48B0}");
            }
        }

        // This is the SettingItem Template
        public static class AwardYear
        {
            public static readonly ID ID = new ID("{E4BEE86C-465E-455B-8825-58CA58B1CEF7}");

            public static class Fields
            {
                public static readonly ID Value = new ID("{70DA1EE2-A107-49BC-A873-B5133F307CFB}");
            }
        }

        public static class ItemsPerPage
        {
            public static readonly ID ID = new ID("{6020E878-9CE0-42C9-A6F8-0255931F7731}");

            public static class Fields
            {
                public static readonly ID NoOfItemPerPage = new ID("{CD0EED71-05D9-4C30-9781-210060C64AB5}");
                public static readonly string NoOfItemPerPage_FieldName = "Number Of Items Per Page";
            }
        }
    }
}