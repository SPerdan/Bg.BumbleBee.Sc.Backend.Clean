using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.Forms
{
    [ExcludeFromCodeCoverageAttribute]
    public static class Constants
    {
        public static class SetParametersConstants
        {
            public const string Enctype = "enctype";
            public const string MultipartFormData = "multipart/form-data";
            public const string Id = "id";
            public const string DataScFxb = "data-sc-fxb";
            public const string CssClass = "class";
            public const string ContextItem = "sc_ctx_item";
            public const string CloudStorageContainerName = "portal-file-upload-repo";
        }

        public static class FileTypes
        {
            public const string BlockedExtensions = "FileUploadBlockedExtensions";
        }

        public static class SitecoreFromsConstants
        {
            public const string ValueProperty = "Value";
            public const string ScriptToken = "{{FORM_LEAD_DATA}}";
        }

        public static class Validation
        {
            public const string ValidationType = "contenttype";
            public const string ValidationName = "allowedcontenttypes";
            public const string ValidationField = "Allowed Content Types";
        }

        public static class ValidationRegisterInterest
        {
            public const string TitleValue = "Title";
            public const string OtherFieldValue = "Other Field";
            public const string ValidationType = "stringcomparecond";
            public const string ValidationOtherfieldidName = "otherfieldid";
            public const string OtherFieldIdValue = "Other Field ID must be set.";
            public const string ValidationOperatorName = "operator";
            public const string OperatorValue = "Operator must be set to == or !=";
            public const string ValidationCaseSensitiveName = "casesensitive";
            public const string CaseSensitiveValue = "Case Sensitive must be set to true or false";
        }

        public static class SettingsItems
        {
            public const string RestrictedWordsPath = "RestrictedWordsPath";
            public const string AllowDomainsPath = "AllowDomainsPath";
            public const string FieldTypesToControlPath = "FieldTypesToControlPath";
            public const string SubmitActionsToControlPath = "SubmitActionsToControlPath";
            public const string DomainsRegex = "^https?:\\/\\/(?:www\\.)?[-a-zA-Z0-9@:%._\\+~#=]{1,256}\\.[a-zA-Z0-9()]{1,6}\\b(?:[-a-zA-Z0-9()@:%_\\+.~#?&\\/=]*)$";
            public const string SystemFromEmail = "system-email@berkeleygroup.co.uk";
            public const string SpamCheckTitleLine = "<div style='font-weight:bold;'>Form Submission Blocked - {{subjectPlaceHolder}}</div>";
            public const string SubjectPlaceHolder = "{{subjectPlaceHolder}}";
            public const string SpamCheckReferrerLine = "<div style='font-weight:bold;'>Submitted From:  {{referrerPlaceHolder}}</div>";
            public const string ReferrerPlaceHolder = "{{referrerPlaceHolder}}";
        }

        public static class GoogleRecaptcha
        {
            public const string API = "https://www.google.com/recaptcha/api.js";
            public const string APIVerify = "https://www.google.com/recaptcha/api/siteverify?secret={0}&response={1}";
            public const string PublicKey = "Public Key";
            public const string PrivateKey = "Private Key";
            public const string Success = "success";
            public const string ErrorMessage = "Error Message";
            public const string ErrorCodes = "error-codes";
        }

        public static class SubmitActionDefinitions
        {
            public const string SubmitActionDefinition = "{05FE45D4-B9C7-40DE-B767-7C5ABE7119F9}";
            public const string SubmitActionName = "Submit Action";
            public const string Parameters = "Parameters";
            public const string ReferenceId = "referenceId";
        }
    }
}