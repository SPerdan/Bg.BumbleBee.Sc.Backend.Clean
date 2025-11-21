using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.InteractiveBrochuresImport
{
    [ExcludeFromCodeCoverage]
    public static class Constants
    {
        public static class Settings
        {
            public static class InteractiveBrochuresImportSettings
            {
                private static string _defaultImportInteractiveBrochuresDatabase;

                private static string _interactiveBrochuresBlobStorageUrl;

                private static string _interactiveBrochuresBlobStorageContainer;

                private static string _interactiveBrochuresDefaultPage;

                private static string _interactiveBrochuresRootPath;

                public static string DefaultImportInteractiveBrochuresDatabase =>
                    _defaultImportInteractiveBrochuresDatabase ?? (_defaultImportInteractiveBrochuresDatabase =
                        Sitecore.Configuration.Settings.GetSetting("DefaultImportInteractiveBrochuresDatabase"));

                public static string InteractiveBrochuresRootPath =>
                    _interactiveBrochuresRootPath ?? (_interactiveBrochuresRootPath = 
                        Sitecore.Configuration.Settings.GetSetting("InteractiveBrochuresRootPath"));
                
                public static string InteractiveBrochuresDefaultPage =>
                    _interactiveBrochuresDefaultPage ?? (_interactiveBrochuresDefaultPage =
                        Sitecore.Configuration.Settings.GetSetting("InteractiveBrochuresDefaultPage"));

                public static string InteractiveBrochuresBlobStorageContainer =>
                    _interactiveBrochuresBlobStorageContainer ?? (_interactiveBrochuresBlobStorageContainer =
                        Sitecore.Configuration.Settings.GetSetting("InteractiveBrochuresBlobStorageContainer"));

                public static string InteractiveBrochuresBlobStorageUrl =>
                    _interactiveBrochuresBlobStorageUrl ?? (_interactiveBrochuresBlobStorageUrl =
                        Sitecore.Configuration.Settings.GetSetting("InteractiveBrochuresBlobStorageUrl"));
            }
        }

        public static class FeedbackMessages
        {
            public const string SwapToken = "{{swap-token-placeholder}}";
            public const string FileNotFound = "Brochure trigger file '{{swap-token-placeholder}}' was not found?";
            public const string CloudStorageConnectionFailure = "Failed to connect to the cloud storage container: {{swap-token-placeholder}}";
            public const string CloudStorageUploadFailure = "Failed to upload file(s) to the cloud storage container: {{swap-token-placeholder}}";
            public const string SitecoreItemCreationFailure = "Failed to create the Sitecore Interactive Brochure Item: {{swap-token-placeholder}}";
        }

    }
}