using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Inspiration
{
    [ExcludeFromCodeCoverage]
    public static class Templates
    {
        public static class CommonFields
        {
            public static class Fields
            {
                public static readonly ID Link = BG.Foundation.BaseTemplates.Templates.Base.Link;
                public static readonly ID PageTitle = BG.Foundation.BaseTemplates.Templates.Base.PageTitle;
                public static readonly ID ShortDescription = BG.Foundation.BaseTemplates.Templates.Base.ShortDescription;
                public static readonly ID SingleImage = BG.Foundation.BaseTemplates.Templates.Base.SingleImage;
                public static readonly ID Text = BG.Foundation.BaseTemplates.Templates.Base.SingleText;
            }
        }

        public static class DevelopmentPage
        {
            public static readonly ID ID = new ID("{6C0DA616-AE70-4E5B-AEED-77AFDCC38728}");
        }

        public static class DevelopmentsInspirationFilter
        {
            public static readonly ID ID = new ID("{014B661D-2466-46DE-8A77-7846018DC22E}");

            public static class Fields
            {
                public static readonly ID Development = new ID("{745B362A-790D-477D-8A18-23B40C674168}");
            }
        }

        public static class InspirationArticle
        {
            public static readonly ID ID = new ID("{6557848E-7A5A-4A69-8EA9-C33D94120E5B}");

            public static class Fields
            {
                public static readonly ID Categories = new ID("{7DCCB23F-6558-42D2-BBEF-848CFAC061F0}");
                public static readonly ID Date = new ID("{6E8724D3-38F1-428F-99ED-8658FF001FF2}");
                public static readonly ID Developments = new ID("{2AD30EC7-C7F3-47EE-9D54-19CC5E0C187D}");
            }
        }

        public static class InspirationFiltersAll
        {
            public static readonly ID ID = new ID("{50318E9D-1EA8-47BE-9FE2-44C3824D1A86}");

            public static class Fields
            {
                public static readonly ID FilterValue = new ID("{70924184-8AE5-4DEC-971C-C3EFB2A9CA20}");
            }
        }

        public static class InspirationsFilterGroup
        {
            public static readonly ID ID = new ID("{9DE386CD-8288-433D-A0FA-ADA384597C85}");

            public static class Fields
            {
                public static readonly ID Categories = new ID("{25DE4A7C-8FD9-42A0-803C-E8C8261880E0}");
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