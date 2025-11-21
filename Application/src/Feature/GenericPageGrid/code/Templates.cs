using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.GenericPageGrid
{
    [ExcludeFromCodeCoverage]
    public static class Templates
    {
        public static class GenericPageGrid
        {
            public static readonly ID ID = new ID("{75B2A0DC-189A-4ADA-B11E-0B12CA3BDB4C}");

            public static class Fields
            {
                public static readonly ID Source = new ID("{554ED10A-D02E-42B7-9E7B-8FFBC5E71668}");
                public static readonly ID Title = new ID("{99CE1D83-F80D-4A03-9BC4-E9986A9ADDF0}");
                public static readonly ID Image = new ID("{910F47A8-7FD1-4F48-BADD-1508BAB84213}");
                public static readonly ID DescriptionText = new ID("{D042C6C9-5B42-45EB-9CE7-3AEE564FF5CE}");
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