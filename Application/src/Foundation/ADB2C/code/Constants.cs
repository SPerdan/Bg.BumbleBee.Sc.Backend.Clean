using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ADB2C
{
    [ExcludeFromCodeCoverage]
    public static class Constants
    {
        public static class Adb2CClaims
        {
            public static readonly string Email = System.Security.Claims.ClaimTypes.Email;

            public static readonly string ContactId = "contactId";

            public static readonly string ObjectId = "objectId";

            public static readonly string IsNewUser = "isNewUser";

            public static readonly string PolicyName = "http://schemas.microsoft.com/claims/authnclassreference";
        }

        public static class SignInPolicy
        {
            public static readonly string SignInPolicySetting = "Berkeley_SignInPolicyId";
        }

        public static class Adb2CSettings
        {
            public static readonly string SlashDelimiter = "/";
        }

        public static class UserAgents
        {
            public static readonly string ChromeUserAgent = "chrome";
        }
    }

    [ExcludeFromCodeCoverage]
    public static class Settings
    {
        public static readonly string ReturnUrl = Sitecore.Configuration.Settings.GetSetting("Berkeley_ReturnUrl");
    }
}