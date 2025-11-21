using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.AzureSearch
{
    [ExcludeFromCodeCoverage]
    public static class Constants
    {
        public static class IndexFields
        {
            public const string AllTemplates = "_templates";
            public const string IsLatestVersion = "_latestversion";
            public const string HasSearchResultFormatter = "has_search_result_formatter";
            public const string ContentType = "content_type";
            public const string SearchResultFormatter = "search_result_formatter";

            //geo location search constants
            public const string GeoLocation = "geo_location";
            public const string DevelopmentId = "id_1";
            public const string DynamicsRelatedDevelopmentId = "dynamicsdevelopmentid_s";

            //properties search constants
            public const string PropertySiteCode = "property_sitecode";
            public const string PropertyPlotCode = "property_plotcode";
            public const string PropertyMarketingNumber = "property_marketingnumber";
            public const string ItemId = "id_1";
            public const string IsFallback = "isfallback_b";
            public const string DomainUrl = "domainurl";

            // Dynamics Phase Search Constants
            public static class DynamicsSearch
            {
                public static class Phase
                {
                    public const string PhaseId = "phase_id_s";
                    public const string UpdateDate = "update_date_dt";
                }
            }
        }

        public static class IndexSettings
        {
            public const string ApiKey = "apiKey";
            public const string ServiceUrl = "serviceUrl";
            public const string IndexCatalog = "index-catalog";
            public const string IndexCatalogSearch = "-SEARCH";
            public const string ServiceName = "servicename";
        }

        public static class Geolocation
        {
            public const string DevelopmentCompletedStatusPath = "DevelopmentCompletedStatusPath";
            public const string GeoLocationIndexName = "bgwebsite_developments_{0}_geo_index";
            public const int NodeLatitudeIndex = 0;
            public const int NodeLongitudeIndex = 1;
            public const int FieldNameIndex = 2;
            public const int NodeRadiusIndex = 3;
            public const int NodeSortByDistanceIndex = 4;
            public const int MaxResultsIndex = 5;
            public const string TraceExpression = "Expression";
            public const string TraceRawQuery = "Raw query:";
            public const string TraceOptimizedQuery = "Optimized query:";
            public const string TraceNativeQuery = "Native query:";
            public const string Index = "index";
            public const string Options = "options";
            public const string GetGlobalLinqFiltersPipeline = "contentSearch.getGlobalLinqFilters";
            public const string GeoLocationJsonFieldName = "GeoLocationJsonFieldName";
            public const string HttpsScheme = "https://";
            public const string SearchWindowsNet = ".search.windows.net";
        }

        public static class ErrorMessages
        {
            public const string UnsupportedExtensionMethod = "Unsupported extension method: ";
        }

        public static class SettingsItems
        {
            public const string MhpDevelopmentsRootPath = "MhpDevelopmentsRootPath";
            public const string ChineseLanguageIsoCode = "ChineseLanguageIsoCode";
        }

        public static class DynamicsData
        {
            public const string PhasesFolder = "DynamicsDataPhasesPath";
            public const string PropertiesFolder = "DynamicsDataPropertiesPath";
        }
    }
}