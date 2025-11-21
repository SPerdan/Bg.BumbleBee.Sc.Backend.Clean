using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.BumbleBeeScSettings
{
    [ExcludeFromCodeCoverage]
    public static class Templates
    {
        public static class PageTemplatesIds
        {
            public static readonly ID RedirectPageTemplateID = new ID("{9642AF58-42BF-4E6D-95D8-B6AADC8D419E}");
            public static readonly ID ContentPageTemplateID = new ID("{76FA0D8E-5E4B-4E77-B2FB-E134D6D09751}");
            public static class Fields
            {
                public static readonly ID WhitelistIP = new ID("{21386046-F912-49A9-A688-FC649B65274A}");
                public static readonly ID WhitelistIPRegexRule = new ID("{B97B2835-659A-459B-A569-66ACC2BA2759}");
                public static readonly ID Public = new ID("{C346EF22-3766-4860-9E15-9651BC07B961}");
                public static readonly ID MenuTitle = new ID("{1D143F12-07DB-4633-AB06-54207E71D8E7}");
                public static readonly ID PageTitle = new ID("{99CE1D83-F80D-4A03-9BC4-E9986A9ADDF0}");
            }
        }

        public static class Home
        {
            public static class Fields
            {
                public static readonly ID DomainUrlId = new ID("{C020E73C-0EF6-4E3A-8E7C-10394ABFD854}");
            }
        }

        public static class MediaIconItem
        {
            public static readonly ID ID = new ID("{A9FDF552-5108-4679-8BC9-76329BC3A054}");

            public static class Fields
            {
                public static readonly ID Icon = new ID("{910F47A8-7FD1-4F48-BADD-1508BAB84213}");
            }
        }

        public static class SpecificTimeFrameTaskCommand
        {
            public static readonly ID ID = new ID("{8AA58400-53C1-4A5C-8B53-5F643D453200}");

            public static class Fields
            {
                public static readonly ID TimeFrameStart = new ID("{96D27092-3E84-4FA7-84B5-487F33A10D63}");
                public static readonly ID TimeFrameEnd = new ID("{D69517EB-1FC7-4AD4-BF8D-8D12469FB436}");
            }
        }

        public static class SpecificTimeFrameTaskCommandPortalFeed
        {
            public static readonly ID ID = new ID("{DCFF76B2-7FD3-43B5-AD27-94550FD77E65}");
        }

        public static class ErrorPage
        {
            public static readonly ID ID = new ID("{2F82E494-A50D-4104-A762-E131247BABC5}");
        }

        public static class RenderingDatasourceSetting
        {
            public static readonly ID ID = new ID("{EBD50489-5D8F-44C1-8F18-CBCCF0D2C0EB}");

            public static class Fields
            {
                public static readonly ID DefaultDatasource = new ID("{A58A3908-DFD6-48A0-ADD6-26195ECC4E7E}");
            }
        }

        public static class SitecoreStatistics
        {
            public static class Fields
            {
                public static readonly ID Updated = new ID("{D9CF14B1-FA16-4BA6-9288-E8A174D4D522}");
            }
        }

        public static class Robots
        {
            public static readonly ID ID = new ID("{3C0EAC7A-CED9-487B-8AD3-D1E7157C196F}");

            public static class Fields
            {
                public static readonly ID RobotsTxt = new ID("{943BF3A4-CA28-4A37-9228-24C443733209}");
            }
        }

        public static class RelatedArticlesParameterSettings
        {
            public static readonly ID ID = new ID("{5ACDFE5F-4368-4388-8DC3-9C1862091CE4}");

            public static class Fields
            {
                public static readonly ID HideRelatedArticles = new ID("{AE200672-2086-43B5-853A-7E7E025CF807}");
                public static readonly string HideRelatedArticles_FieldName = "Hide Related Articles";
            }
        }

        public static class LanguageItem
        {
            public static readonly ID ID = new ID("{9714FE63-7786-4C95-B1B7-113CB125BF5F}");

            public static class Fields
            {
                public static readonly ID Language = new ID("{3F76B937-364B-40B1-820D-391A15EC0B9E}");

                public static readonly ID Flag = new ID("{45E6B586-F47C-402C-9B4F-27B6ADDC34A7}");
            }
        }

        public static class NewsAndInsights
        {
            public static readonly ID ID = new ID("{70BC68D0-2E5D-4F10-BED7-B6631CAE964C}");
        }
        
        public static class CommercialUnitPage
        {
            public static readonly ID ID = new ID("{79BAC52C-EE0E-49F8-9563-527201E66D37}");
        }

        public static class SettingItem
        {
            public static class Fields
            {
                public static readonly ID Value = new ID("{70DA1EE2-A107-49BC-A873-B5133F307CFB}");
            }
        }

        public static class Caching
        {
            public static class Fields
            {
                public static readonly string VaryByItem = "VaryByItem";
                public static readonly string VaryByPersonalization = "VaryByPersonalization";
            }
        }

        public static class ComponentAssetControl
        {
            public static readonly ID ID = new ID("{A9D61125-F8C3-476B-8E4A-B6385D29F4EC}");

            public static class Fields
            {
                public static readonly ID EnableComponentAssets = new ID("{284A24DF-07AC-47C3-9B62-7642BC458FCD}");
                public static readonly ID ComponentAssetsList = new ID("{64A5D4A7-8A07-42C3-A807-C4C809671664}");
            }
        }

        public static class ComponentAssets
        {
            public static readonly ID ID = new ID("{A33AA1C3-8B52-4678-8FCA-E3FF3639A0E7}");

            public static class Fields
            {
                public static readonly ID Name = new ID("{EAD9B15F-603C-4A45-8E4E-0F89E462C38C}");
                public static readonly ID Script = new ID("{2CCA5A4C-FFD2-4381-BFE4-D67FB05B8A10}");
                public static readonly ID Css = new ID("{70A30149-4390-477A-9B55-CE250048EC0C}");
            }
        }

    }
}