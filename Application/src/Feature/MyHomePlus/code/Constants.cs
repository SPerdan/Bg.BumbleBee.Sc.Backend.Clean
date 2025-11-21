using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus
{
    [ExcludeFromCodeCoverage]
    public static class Constants
    {
        public const string DefaultBrowserTitle = "Berkeley Group";
        
        public static class PropertyTable
        {
            public const string ActionRequiredIcons = "ActionRequiredIcons";
            public const string BuyingGuideIcons = "BuyingGuideIcons";
            public const string FilingCabinetIcons = "FilingCabinetIcons";
            public const string LivingGuideIcons = "LivingGuideIcons";
            public const string OptionsAndChoicesIcons = "OptionsAndChoicesIcons";
            public const string UpgradesIcons = "UpgradesIcons";
            public const string ActiveState = "active";
            public const string DisabledState = "disabled";
            public const string FilingCabinetAnchor = "#filingCabinet";
        }

        public static class IndexFields
        {
            public const string DynamicsDevelopmentId = "dynamicsdevelopmentid_s";
            public const string ItemId = "id_1";
        }

        public static class SettingsItems
        {
            public const string DefaultPropertiesPerPage = "DefaultPropertiesPerPage";
            public const string DefaultNoOfItemsPerPage = "DefaultNoOfItemsPerPage";
            public const string RegexRuleForFilterValue = @"^[{(]?[0-9A-F]{8}[-]?(?:[0-9A-F]{4}[-]?){3}[0-9A-F]{12}[)}]?$|^([a-zA-Z0-9-\s]+)$";
            public const string All = "All";
            public const string MyHomeItemPath = "MyHomeItemPath";
            public const string MhpDevelopmentsRootPath = "MhpDevelopmentsRootPath";
            public const string PropertyPurchaseStatusesPath = "PropertyPurchaseStatusesPath";
            public const string BuyingGuidePreviewItemPath = "BuyingGuidePreviewItemPath";
            public const string LivingGuidePreviewItemPath = "LivingGuidePreviewItemPath";
            public const string UpgradesPreviewItemPath = "UpgradesPreviewItemPath";
        }

        public static class ConstructionProgressFilterTypes
        {
            public const int ByPhase = 0;
            public const int ByYear = 1;
            public const int ByMonth = 2;
            public const int ByQuarter = 3;
        }

        public static class ErrorMessages
        {
            public const string InternalErrorMessage = "Unexpected error occurred.";
            public const string UnauthorizedErrorMessage = "Unauthorized request.";
            public const string BadRequestMissingSiteCode = "Bad request. Sitecode parameter is mandatory.";
        }

        public static class ApiMessages
        {
            public const string NoResults = "no results";
            public const string Success = "success";
            public const string BadRequest = "bad request";
        }

        public static class ApiRoutes
        {
            public const string PropertiesRoutePrefix = "api/mhp/properties/";
        }

        public static class HttpProtocol
        {
            public const string Secured = "https://";
        }

        public static class FilingCabinet
        {
            public const string FilingCabinetDictionaryPath = "FilingCabinetDictionaryPath";
            public const string DefaultNoOfFilingDocumentsPerPage = "DefaultNoOfFilingDocumentsPerPage";
            public const string FilingCabinetIconsPath = "FilingCabinetIconsPath";
            public const string FilingCabinetItemsPath = "FilingCabinetItemsPath";
            public const string FilingCabinetEmptyIcon = "FilingCabinetEmptyIcon";
            public const string DocumentCountDefault = "0";
        }

        public static class Guide
        {
            public const string HiddenCssClass = "hidden";
        }

        public static class OptionsAndChoices
        {
            public const string DataTypeSchemes = "schemes";
            public const string DataTypeStyles = "styles";
            public const string DataTypeScheme = "scheme";
            public const string DataTypeStyle = "style";

            public const string OptionsAndChoicesPreviewApiPath = "OptionsAndChoicesPreviewApiPath";
            public const string OptionPreviewApiPath = "OptionsAndChoicesPreview_OptionApiPath";

            public const string OptionsAndChoicesApiPath = "OptionsAndChoicesApiPath";
            public const string OptionApiPath = "OptionsAndChoices_OptionApiPath";

            public const string OptionsAndChoicesPageItemPath = "OptionsAndChoicesPageItemPath";
            public const string OptionsAndChoicesPreviewPageItemPath = "OptionsAndChoicesPreviewPageItemPath";

            public const string MeetTheTeamToken = "{{MeetTheTeam}}";
            public const string MhpDevelopmentLinkToken = "{{MhpDevelopmentLink}}";
            public const string MhpPropertyLinkToken = "{{MhpPropertyLink}}";
            public const int NotEditableOption = 0;
            public const int EditableOption = 1;
            public const string IsConfirmed = "1";
            public const string IsSavedAsDraft = "0";
        }
        public static class Upgrades
        {
	        public const string UpgradesItemPath = "UpgradesItemPath";
            public const string StatusPending = "pending";
            public const string StatusConfirmed = "confirmed";
        }

        public static class LivingGuide
        {
            public const string LivingGuideItemPath = "LivingGuideItemPath";
        }

        public static class BuyingGuide
        {
            public const string BuyingGuideItemPath = "BuyingGuideItemPath";
        }

        public static class PageMode
        {
            public const string PreviewPageMode = "preview";
        }
    }
}