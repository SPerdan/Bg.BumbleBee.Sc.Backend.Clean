using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Metadata
{
    [ExcludeFromCodeCoverage]
    public static class Constants
    {
        public static class DynamicsData
        {
            public const string PhasesFolder = "DynamicsDataPhasesPath";
            public const string PropertiesFolder = "DynamicsDataPropertiesPath";
        }

        public static class Property
        {
            public const string TitleFormat = "Property {0}, {1}";
        }

        public static class IndexFields
        {
            public const string ItemId = "id_1";
            public const string PropertyId = "property_id_s";
            public const string PropertyNumber = "property_number_s";
            public const string PhaseId = "phase_id_s";
            public const string PhaseMarketingName = "phase_marketing_name_s";
            public const string UpdateDate = "update_date_dt";
        }
    }
}