using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.QueryStringsManager.Utils;
using BG.Foundation.SessionManager.Repositories;
using BG.Foundation.SessionManager.Services;
using Sitecore;
using Sitecore.ExperienceForms.ValueProviders;
using Sitecore.Security.Accounts;
using System.Collections.Generic;

namespace BG.Foundation.Forms.CustomValueProviderForFields
{
    public class UserProfileDropDownFieldValueProvider : IFieldValueProvider
    {
        public User User => Context.User;
        public FieldValueProviderContext ValueProviderContext { get; set; }

        public UserProfileDropDownFieldValueProvider() { }

        public object GetValue(string parameters)
        {
            if (User == null || !User.IsAuthenticated || Context.PageMode.IsExperienceEditor || !string.IsNullOrWhiteSpace(QueryStringsHelper.RequestQueryString(BumbleBeeScSettings.Constants.QueryStrings.FormMode)))
            {
                return new List<string>();
            }

            var sessionManagerService = new SessionManagerService(new SessionManagerRepository(), new DictionaryExtensions());
            var userProfile = sessionManagerService.GetSessionValue<ContactInformation>(ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey);

            if (userProfile == null)
            {
                return new List<string>();
            }

            return GetPropertyValue(parameters, userProfile);
        }

        private static List<string> GetPropertyValue(string propertyName, ContactInformation userProfile)
        {
            var props = userProfile.GetType().GetProperties();
            foreach (var prop in props)
            {
                if (!prop.Name.ToLower().Equals(propertyName.ToLower()))
                {
                    continue;
                }
                var propValue = (prop.GetValue(userProfile, null)?.ToString());
                return new List<string> { !string.IsNullOrWhiteSpace(propValue) ? propValue : string.Empty };
            }

            return new List<string>();
        }
    }
}