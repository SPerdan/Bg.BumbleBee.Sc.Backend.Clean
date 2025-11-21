using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.GenericPageGrid
{
    [ExcludeFromCodeCoverage]
    public static class Constants
    {
        public static class IndexFields
        {
            public const string ID = "id_1";

            public const string Date = "date_dt";

            public const string UpdatedDate = "updateddate_dt";

            public const string AllTemplates = "_templates";

            public const string Title = "page_title_s";

            public const string Description = "short_description_s";

            public const string Url = "itemurl_s";
        }

        public static class Fields
        {
            public const string FallbackSourcePageID = "{89BD9CCB-0445-43DA-82C0-6EB9F9022776}";
        }

        public static class SettingsItems
        {
            public const string GenericPageGridRoot = "GenericPageGridRoot";
            public const string GenericPageGridNoOfItemsPerPage = "GenericPageGridNoOfItemsPerPage";
        }
    }
}