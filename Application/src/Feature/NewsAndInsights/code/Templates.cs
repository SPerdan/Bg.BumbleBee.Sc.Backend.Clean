using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.NewsAndInsights
{
    [ExcludeFromCodeCoverage]
    public static class Templates
    {
        public static class CommonFields
        {
            public static class Fields
            {
                public static readonly ID PageTitle = new ID("{99CE1D83-F80D-4A03-9BC4-E9986A9ADDF0}");
            }
        }

        public static class NewsArticle
        {
            public static readonly ID ID = new ID("{346B0B29-2FA5-4B2F-8963-7EA1279FA2FD}");

            public static class Fields
            {
                public static readonly ID Link = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
                public static readonly ID ImageRequired = new ID("{49E51E0C-ABEF-4B49-A8CD-3B2BA2F6BD4F}");
                public static readonly ID TextContent = Foundation.BaseTemplates.Templates.Base.RichText;
                public static readonly ID AfterTextContent = new ID("{275EB201-58E7-4981-A78A-666A4AC144E6}");
                public static readonly ID PreviewTextContent = new ID("{D042C6C9-5B42-45EB-9CE7-3AEE564FF5CE}");
                public static readonly ID Date = new ID("{6E8724D3-38F1-428F-99ED-8658FF001FF2}");
                public static readonly ID ContentType = new ID("{D6F3DE56-BBD1-4244-B92C-EDD895385835}");
                public static readonly ID Brands = new ID("{5A38C67A-793C-4F3E-AF4C-7A0DAE33BE7B}");
                public static readonly ID Developments = new ID("{A56ADE2B-67C8-4DA8-A44B-343D2C2ED90A}");
                public static readonly ID Categories = new ID("{1EFD6AF1-C82C-4F2C-B489-C2990DBD3C63}");
                public static readonly ID IsPinned = new ID("{D5224DB9-7DAB-49AA-9E9C-4A9213CC7CE2}");
            }
        }

        public static class InspirationArticle
        {
            public static readonly ID ID = new ID("{6557848E-7A5A-4A69-8EA9-C33D94120E5B}");

            public static class Fields
            {
                public static readonly ID ImageRequired = new ID("{910F47A8-7FD1-4F48-BADD-1508BAB84213}");
                public static readonly ID IsPinned = new ID("{624A65CE-1211-44FE-BBDA-ACBD3009EEE1}");
                public static readonly ID Text = new ID("70B45366-EEA9-4AEB-B3AB-0BF847897C1F");
            }
        }

        public static class BlogPage
        {
            public static readonly ID ID = new ID("{63FD6B81-A899-48D6-970D-21E5173A6271}");

            public static class Fields
            {
                public static readonly ID IsBlog = new ID("{B8FFC1F3-EAA1-4880-9EF9-7622F6EC1DBB}");
                public static readonly ID IsPinned = new ID("{85D4395E-B075-48F1-8723-71FA8DB3CCDC}");
            }
        }

        public static class NewsFilter
        {
            public static readonly ID ID = new ID("{DCD1E38D-9937-4553-AF1F-BD6059B4D785}");

            public static class Fields
            {
                public static readonly ID Text = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
            }
        }

        public static class DevelopmentsNewsFilter
        {
            public static readonly ID ID = new ID("{541ECC67-2BFF-425E-97D4-56DF2F921370}");

            public static class Fields
            {
                public static readonly ID Text = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
                public static readonly ID Development = new ID("{C6A4DC7D-27D1-493E-AFC0-C49D730F6EDB}");
            }
        }
        public static class DevelopmentsInspirationFilter
        {
            public static readonly ID ID = new ID("{014B661D-2466-46DE-8A77-7846018DC22E}");

            public static class Fields
            {
                public static readonly ID Development = new ID("{745B362A-790D-477D-8A18-23B40C674168}");
            }
        }

        public static class AllNewsFilters
        {
            public static readonly ID ID = new ID("{5EAE8660-5AD7-412D-B9A9-891F074E04CA}");

            public static class Fields
            {
                public static readonly ID Text = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
                public static readonly ID FilterValue = new ID("{0B8C9E19-F859-402A-A12C-51264F5FFCA0}");
            }
        }

        public static class LatestNews
        {
            public static readonly ID ID = new ID("{47837C05-10AF-472D-8C2F-0D83E33F88B7}");

            public static class Fields
            {
                public static readonly ID Title = new ID("{62D54E62-1D97-4389-A27F-80FB17BE44F3}");
                public static readonly ID Link = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
                public static readonly ID Text = new ID("{70B45366-EEA9-4AEB-B3AB-0BF847897C1F}");
                public static readonly ID NewsArticlesList = new ID("{4C63A76A-A4B7-4BFB-8E12-CBFCA6C6EFD8}");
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

        public static class RssNewsFeedPage
        {
            public static readonly ID ID = new ID("{9635F877-1D09-4C97-9F33-5F81A3C5A511}");

            public static class Fields
            {
                public static readonly ID Source = new ID("{A61728CB-4045-43EC-8141-E2475ED82A9A}");
                public static readonly ID Title = new ID("{62D54E62-1D97-4389-A27F-80FB17BE44F3}");
                public static readonly ID Description = new ID("{D61C420D-C437-4473-8ED6-B3ED5B2C852F}");
                public static readonly ID Link = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
            }
        }

        public static class RssFeedComponent
        {
            public static readonly ID ID = new ID("{624A8EA2-8E83-4DBE-9BFC-E5C857EF159C}");

            public static class Fields
            {
                public static readonly ID Link = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
            }
        }

        public static class BrandPage
        {
            public static readonly ID ID = new ID("{B9F43B88-D268-420A-9D8B-1C3B5DF0EAD2}");
        }

        public static class DevelopmentPage
        {
            public static readonly ID ID = new ID("{6C0DA616-AE70-4E5B-AEED-77AFDCC38728}");
        }

        public static class Page
        {
            public static readonly ID ID = new ID("{76FA0D8E-5E4B-4E77-B2FB-E134D6D09751}");

            public static class Fields
            {
                public static readonly ID PageTitle = new ID("{99CE1D83-F80D-4A03-9BC4-E9986A9ADDF0}");
            }
        }

        public static class NavigationSettings
        {
            public static class Fields
            {
                public static readonly ID LinkID = new ID("{2F421820-E735-4D12-BAAF-9F091A09A119}");
            }
        }
    }
}