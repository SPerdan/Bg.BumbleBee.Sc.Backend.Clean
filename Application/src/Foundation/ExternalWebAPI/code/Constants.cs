using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ExternalWebAPI
{
    [ExcludeFromCodeCoverage]
    public static class Constants
    {
        public static class SaveToDynamics
        {
            public const string SaveToDynamicsRequestedUri = "enquiry";
            public const string DynamicsBaseUrl = "DynamicsBaseUrl";
            public const string DynamicsSubscriptionKey = "DynamicsSubscriptionKey";
            public const string DefaultNoOfRetries = "DefaultNoOfRetries";
            public const string DefaultRetryDelaySeconds = "DefaultRetryDelaySeconds";
            public const string ApiSubscriptionKeyHeader = "ApiSubscriptionKeyHeader";
        }

        public static class DynamicsOData
        {
            public static class ConnectionStrings
            {
                public const string DynamicsOdataConnectionStringName = "ConnectDynamicsOData";

                public static class Parameters
                {
                    public const string Authority = "Authority";
                    public const string Url = "Url";
                    public const string ClientId = "ClientId";
                    public const string RedirectUrl = "RedirectUrl";
                    public const string UserPrincipalName = "UserPrincipalName";
                    public const string CallerObjectId = "CallerObjectId";
                    public const string Version = "Version";
                    public const string MaxRetries = "MaxRetries";
                    public const string TimeoutInSeconds = "TimeoutInSeconds";
                    public const string Password = "Password";
                }

                public static class ConnectionStringSeparators
                {
                    public const char EqualMark = '=';
                    public const char SemicolonMark = ';';
                }
            }

            public static class Urls
            {
                public const string AuthorityUrl = "https://login.microsoftonline.com/common";
                public const string ApiSegmentUrl = "/api/data/v";
            }

            public static class ErrorHandling
            {
                public const string ErrorLabel = "error";
                public const string CodeLabel = "code";
                public const string MessageLabel = "message";
                public const string ErrorMessageNoContentReturned = "no content returned";

                public const string ContentTypeNotImplemented =
                    "Content type not implemented for HttpContent.Clone extension method.";
            }

            public static class DefaultRequestHeaders
            {
                public const string ODataMaxVersion = "OData-MaxVersion";
                public const string ODataVersion = "OData-Version";
                public const string CallerObjectId = "CallerObjectId";
            }

            public static class DefaultRequestHeadersValues
            {
                public const string ODataMaxVersionValue = "4.0";
                public const string ODataVersionValue = "4.0";
            }

            public static class ResponseHeaders
            {
                public const string RetryAfter = "Retry-After";
            }

            public static class RequestHeaders
            {
                public const string MscrmMergeLabels = "MSCRM.MergeLabels";
                public const string Consistency = "Consistency";
            }

            public static class RequestHeadersValues
            {
                public const string TrueValue = "true";
                public const string StrongValue = "Strong";
            }

            public static class AuthenticationHeader
            {
                public const string Bearer = "Bearer";
            }

            public static class GeneralSetting
            {
                public const string ApplicationJson = "application/json";
                public const string UserProfileSessionKey = "UserProfile";
            }
        }

        public static class SettingsItems
        {
            public const string DynamicsBaseUrl = "DynamicsBaseUrl";
            public const string UserApiSubscriptionKey = "UserApiSubscriptionKey";
        }

        public static class MhpSettings
        {
            public const string Property = "property";
            public const string MhpBaseUrl = "MhpBaseUrl";
            public const string MhpAuthorizationHeader = "MhpAuthorizationHeader";
            public const string MhpAuthorizationKey = "MhpAuthorizationKey";
            public const string MhpHostName = "MhpHostName";
            public const string MhpEnableProxy = "MhpEnableProxy";
        }

        public static class AdminPlusSettings
        {
	        public const string MhpBuyingGuideEndpoint = "buyingguide";
            public const string MhpBuyingGuideApi = "MhpBuyingGuideApi";
            public const string MhpLivingGuideEndpoint = "livingguide";
            public const string MhpLivingGuideApi = "MhpLivingGuideApi";
            public const string Section = "section";
            public const string SubSection = "subsection";

            public const string MhpGuidePreviewApi = "MhpGuidePreviewApi";
            public const string MhpGuideSectionPreviewApi = "MhpGuideSectionPreviewApi";
            
			public const string MhpOptionsAndChoicesApi = "MhpOptionsAndChoicesApi";
            public const string MhpOptionsAndChoicesPreviewApi = "MhpOptionsAndChoicesPreviewApi";
            public const string MhpOptionApi = "MhpOptionApi";
            public const string MhpOptionPreviewApi = "MhpOptionPreviewApi";

            public const string MhpUpgradesApi = "MhpUpgradesApi";
            public const string MhpUpgradesPreviewApi = "MhpUpgradesPreviewApi";

            public const string NotificationsEndpoint = "NotificationsApi";
            public const string ArchivedNotificationsEndpoint = "ArchivedNotificationsApi";
            public const string ArchiveNotificationEndpoint = "ArchiveNotificationApi";
            public const string MhpUserPropertiesApi = "MhpUserPropertiesApi";
            public const string MhpPropertyApi = "MhpPropertyApi";
        }
        
        public static class PropertyStatuses
        {
            public const int NotSet = 0;
            public const int Set = 1;
        }

        public static class AdminPlusRequestHeaders
        {
            public const string UserEmail = "userEmail";
            public const string SiteCode = "siteCode";
            public const string PlotCode = "plotCode";
            public const string MarketingNumber = "marketingNumber";
            public const string Language = "language";
            public const string SchemeId = "schemeId";
            public const string SetId = "setID";
            public const string SetTypeCode = "setTypeCode";
            public const string NotificationId = "notificationID";
            public const string GuideId = "guideId";
            public const string SectionId = "sectionId";
            public const string SubSectionId = "subSectionId";

        }

        public static class PageMode
        {
	        public const string Preview = "preview";
        }
    }
}