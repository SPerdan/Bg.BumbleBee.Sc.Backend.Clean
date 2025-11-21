using BG.Foundation.ADB2C.Manager;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.QueryStringsManager.Utils;
using BG.Foundation.SessionManager.Repositories;
using BG.Foundation.SessionManager.Services;
using Sitecore;
using Sitecore.ExperienceForms.ValueProviders;
using Sitecore.Security.Accounts;
using System.Security.Claims;

namespace BG.Foundation.Forms.CustomValueProviderForFields
{
    public class UserProfileFieldValueProvider : IFieldValueProvider
    {
        public User User => Context.User;
        private readonly IAdb2CClaimsManager _adb2CClaimsManager = new Adb2CClaimsManager();
        public FieldValueProviderContext ValueProviderContext { get; set; }
        
        public UserProfileFieldValueProvider() { }

        public object GetValue(string parameters)
        {
            if (User == null || !User.IsAuthenticated || Context.PageMode.IsExperienceEditor || !string.IsNullOrWhiteSpace(QueryStringsHelper.RequestQueryString(BumbleBeeScSettings.Constants.QueryStrings.FormMode)))
            {
                return string.Empty;
            }

            var sessionManagerService = new SessionManagerService(new SessionManagerRepository(), new DictionaryExtensions());
            var profile = _adb2CClaimsManager.GetUserProfileFromClaims(ClaimsPrincipal.Current?.Claims);
            var userProfile = sessionManagerService.GetSessionValue<ContactInformation>(ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey);

            if (userProfile != null && userProfile.EmailADB2C.Equals(profile.Email))
            {
                return GetPropertyValue(parameters, userProfile);
            }

            return string.Empty;
        }

        private static string GetPropertyValue(string propertyName, ContactInformation userProfile)
        {
            var props = userProfile.GetType().GetProperties();
            foreach (var prop in props)
            {
                if (!prop.Name.ToLower().Equals(propertyName.ToLower()))
                {
                    continue;
                }

                var propValue = prop.GetValue(userProfile, null)?.ToString();
                return !string.IsNullOrWhiteSpace(propValue) ? propValue : string.Empty;
            }

            return string.Empty;
        }
    }
}