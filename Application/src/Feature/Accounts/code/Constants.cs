using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Accounts
{
    [ExcludeFromCodeCoverage]
    public static class Constants
    {
        public static class LogOut
        {
            public const string LogOutUrl = "/api/logout";
        }

        public static class Account
        {
            public const string FallBackUrl = "/";
        }

        public static class SettingsItems
        {
            public const string SignInPolicyId = "Berkeley_SignInPolicyId";
            public const string SignUpPolicyId = "Berkeley_SignUpPolicyId";
            public const string DeleteAccountPolicyId = "Berkeley_DeleteAccountPolicyId";
            public const string ChangePassPolicySettingName = "Berkeley_ResetPasswordPolicyId";
        }

        public static class CodeSettings
        {
            public const string ADB2CIDToken = "{{ADB2C-ID}}";
            public const string LoginEvent = "LoginEvent";
        }
    }
}