using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.SessionManager
{
    [ExcludeFromCodeCoverage]
    public static class Constants
    {
        public static class SessionKeys
        {
            public const string OperationStatusKey = "operationStatus";
            public const string GmtLeadDataKey = "user_session_form_Data";
        }

        public static class FeedbackMessages
        {
            public const string NegativeFeedback = "/FeedbackMessages/NegativeFeedback";
            public const string PositiveFeedback = "/FeedbackMessages/PositiveFeedback";
            public const string NegativeFeedbackDefaultText = "Your operation was not succesful";
            public const string PositiveFeedbackDefaultText = "Your operation was successful";
        }

        public static class StatusMessages
        {
            public const string Success = "success";
            public const string Failure = "failure";
        }
    }
}
