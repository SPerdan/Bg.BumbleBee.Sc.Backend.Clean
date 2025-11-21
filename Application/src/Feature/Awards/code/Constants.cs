using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Awards
{
    [ExcludeFromCodeCoverage]
    public static class Constants
    {
        public static class IndexFields
        {
            public const string AwardId = "id_1";

            public const string AwardDate = "awarddate_dt";

            public const string AllTemplates = "_templates";
        }

        public static class SettingsItems
        {
            public const string AwardsRootPath = "AwardsRootPath";
            public const int DefaultItemsPerPage = 6;
        }
    }
}