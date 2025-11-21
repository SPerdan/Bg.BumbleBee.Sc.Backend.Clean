using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHome
{
    public static class Constants
    {
        [ExcludeFromCodeCoverage]
        public static class AdB2CSettings
        {
            public const string SignInPolicyId = "Berkeley_SignInPolicyId";
            public const string IdentityProviderId = "xp0.azureAD.Berkeley";
        }

        public static class MyHomePage
        {
            public const string MyHomePageNode = "my-home";
            public const string PropertiesPath = "properties/props/";
        }

        public static class SavedSearchesAndSearchHistory
        {
            public const string SearchHistoryActionsDictionaryPath = "SearchHistoryActionsDictionaryPath";
            public const string SearchHistorySaveActionDefaultText = "Save search";
            public const string SearchHistoryViewActionDefaultText = "View result";
            public const string SearchHistoryDeleteActionDefaultText = "Delete";
            public const string SearchHistoryActionsDefaultText = "Actions";
            public const string SavedSearchesDictionaryPath = "SavedSearchesDictionaryPath";
            public const string SearchHistoryCreateActionDefaultText = "Create";
            public const string SearchHistoryRemoveActionDefaultText = "Remove";
            public const string SearchHistoryDictionaryPath = "SearchHistoryDictionaryPath";
            public const string SearchHistoryDeleteActionDictionaryPath = "SearchHistoryDeleteActionDictionaryPath";
            public const string SearchHistorySaveActionDictionaryPath = "SearchHistorySaveActionDictionaryPath";
            public const string SearchHistoryViewActionDictionaryPath = "SearchHistoryViewActionDictionaryPath";

            public const string SearchHistoryCreateActionDictionaryPath = "SearchHistoryCreateActionDictionaryPath";
            public const string SearchHistoryRemoveActionDictionaryPath = "SearchHistoryRemoveActionDictionaryPath";

            public const string NoSearchHistoryTextDictionaryPath = "NoSearchHistoryTextDictionaryPath";
            public const string NoSearchHistoryDefaultTextDictionaryValue = "You have no search history to display.";
            public const string NoSavedSearchesTextDictionaryPath = "NoSavedSearchesTextDictionaryPath";
            public const string NoSavedSearchesDefaultTextDictionaryValue = "You have no saved searches to display.";

            public const string SearchHistoryType = "searchhistory";
            public const string SavedSearchType = "savedsearch";

            public const string ErrorMsgWhenRetrievingData = "Unexpected error getting search data.";

            public const string DefaultValueWhenAllOptionIsSelected = "All";
            public const string BedroomsTypeStudio = "Studio";
            public const string BedroomsTypeStudioValue = "0";

            public const string SaveSearchApiPath = "SaveSearchApiPath";
            public const string DeleteSearchApiPath = "DeleteSearchApiPath";
            public const string DeleteSearchGetPath = "DeleteSearchGetPath";
            public const string ManageAlertSearchApiPath = "ManageAlertSearchApiPath";
            public const string ManageAlertSearchGetPath = "ManageAlertSearchGetPath";
            public const string SearchFilterPrices = "SearchFilterPrices";
        }

        public static class Help
        {
            public const string HelpItemPath = "HelpItemPath";
        }
    }
}