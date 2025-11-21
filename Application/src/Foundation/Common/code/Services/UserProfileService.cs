using BG.Foundation.ADB2C.Models;
using BG.Foundation.Common.Repositories;
using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.ExternalWebAPI.Services;
using BG.Foundation.MailNotifications.Extensions;
using BG.Foundation.MailNotifications.Helpers;
using BG.Foundation.SessionManager.Services;
using Sitecore;
using Sitecore.Configuration;
using Sitecore.Diagnostics;
using Sitecore.Security.Accounts;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BG.Foundation.Common.Services
{
    public class UserProfileService : IUserProfileService
    {
        private static readonly string SignInPolicyId = Settings.GetSetting(ADB2C.Constants.SignInPolicy.SignInPolicySetting);
        private static readonly string ContactLookupApiPath = Settings.GetSetting(Utilities.Constants.SettingsItems.ContactLookupApiPath);

        private readonly IODataServices<ContactInformation> _oDataServices;
        private readonly IGenericApiHandlerService _genericApiHandlerService;
        private readonly ISessionManagerService _sessionManagerService;
        private readonly IUserProfileRepository _userProfileRepository;
        private readonly ILanguageSwitcherService _langSwitcherService;
        private readonly IAdminPlusPropertyService _adminPlusPropertyService;

        public UserProfileService(IODataServices<ContactInformation> oDataServices,
            IGenericApiHandlerService genericApiHandlerService,
            ISessionManagerService sessionManagerService,
            IUserProfileRepository userProfileRepository,
            ILanguageSwitcherService langSwitcherService,
            IAdminPlusPropertyService adminPlusPropertyService)
        {
            _oDataServices = oDataServices;
            _genericApiHandlerService = genericApiHandlerService;
            _sessionManagerService = sessionManagerService;
            _userProfileRepository = userProfileRepository;
            _langSwitcherService = langSwitcherService;
            _adminPlusPropertyService = adminPlusPropertyService;
        }

        public ContactInformation SetUserProfile(string policyName, UserProfile profile)
        {
            if (string.IsNullOrWhiteSpace(profile.ContactId) || string.IsNullOrWhiteSpace(profile.Email))
            {
                return new ContactInformation();
            }

            ContactInformation dynamicsProfile;
            using (_oDataServices)
            {
                try
                {
                    dynamicsProfile = _oDataServices.Load(profile.ContactId) ?? new ContactInformation();
                }
                catch (Exception ex)
                {
                    //if we got here, something went wrong on getting the user profile from dynamics, but the log in itself worked.
                    // => we set the user profile in session
                    Log.Error("There was an error while trying to connect to Dynamics and get the User Profile: " + ex.Message, ex, this);

                    var partialProfile = new ContactInformation { CurrentUserProfile = profile };
                    AssignRoleToUser(false);
                    _sessionManagerService.SetSessionValue(ref partialProfile,
                        ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey);
                    return partialProfile;
                }

                dynamicsProfile.CurrentUserProfile = profile;
                var isMhpUser = false;

                if (policyName.Equals(SignInPolicyId, StringComparison.CurrentCultureIgnoreCase))
                {
                    var dynamicsUserProperties = GetDynamicsUserProperties(dynamicsProfile);

                    if(!dynamicsUserProperties.Any())
                    {
                        AssignRoleToUser(false);

                        _sessionManagerService.SetSessionValue(ref dynamicsProfile,
                            ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey);
                        return dynamicsProfile;
                    }

                    var adminPlusUserProperties = GetAdminPlusUserProperties(dynamicsProfile);

                    var finalUserProps = PopulateUserProperties(dynamicsUserProperties, adminPlusUserProperties).ToList();

                    if (finalUserProps.Any())
                    {
                        dynamicsProfile.UserProperties = finalUserProps;
                        isMhpUser = true;
                    }

                    if (isMhpUser)
                    {
                        AddLanguageCookie(dynamicsProfile.UserProperties);
                    }
                }

                AssignRoleToUser(isMhpUser);

                _sessionManagerService.SetSessionValue(ref dynamicsProfile,
                    ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey);
            }

            SendWelcomeEmailIfNeeded(profile);

            return dynamicsProfile;
        }

        public void SendWelcomeEmailIfNeeded(UserProfile userProfile)
        {
            try
            {
                if (userProfile != null && userProfile.IsNewUser.GetValueOrDefault(false))
                {
                    var welcomeEmailContent = _userProfileRepository.GetWelcomeEmailModelData(userProfile);

                    welcomeEmailContent.BodyRichText.IncludeFullPathUrl(out var bodyRichText);

                    SendMailHelper.SendEmail(welcomeEmailContent.Subject, welcomeEmailContent.From, welcomeEmailContent.To,
                        bodyRichText, welcomeEmailContent.BodyText, true);
                }
            }
            catch (Exception ex)
            {
                Log.Error($"Error on Send Welcome Email: Message: {ex.Message} StackTrace: {ex.StackTrace}", ex, this);
            }
        }

        public void AssignRoleToUser(bool isMhpUser)
        {
            var isInRole = Context.User.IsInRole(Role.FromName(Settings.GetSetting(Utilities.Constants.SettingsItems.MhpUserRole))) ||
                Context.User.IsInRole(Role.FromName(Settings.GetSetting(Utilities.Constants.SettingsItems.MhUserRole)));

            if (isInRole)
            {
                UserRoles.FromUser(Context.User).RemoveAll();
            }

            var userRole = isMhpUser ? Role.FromName(Settings.GetSetting(Utilities.Constants.SettingsItems.MhpUserRole))
                : Role.FromName(Settings.GetSetting(Utilities.Constants.SettingsItems.MhUserRole));

            UserRoles.FromUser(Context.User).Add(userRole);

            Context.User.Profile.Save();
        }

        private void AddLanguageCookie(IEnumerable<UserProperty> properties)
        {
            var defaultLang = Context.Site.SiteInfo.Language;
            if (properties != null && properties.Any(x => !string.IsNullOrWhiteSpace(x.LanguageCode) && x.LanguageCode != defaultLang))
            {
                var prefLang = properties.FirstOrDefault(x => x.LanguageCode != defaultLang);
                defaultLang = prefLang?.LanguageCode;
            }

            _langSwitcherService.SetMhpLanguageCookie(defaultLang);
        }

        private static IEnumerable<UserProperty> PopulateUserProperties(List<UserProperty> userProps, List<AdminPlusProperty> adminPlusProps)
        {
            var finalUserProps = new List<UserProperty>();

            if (userProps == null || !userProps.Any() || adminPlusProps == null || !adminPlusProps.Any())
            {
                return finalUserProps;
            }

            finalUserProps = userProps.Where(dup =>
                adminPlusProps.Any(aup =>
                    aup.PlotCode.Equals(dup.FinancePlotNumber) && aup.SiteCode.Equals(dup.SiteCode))).ToList();

            foreach (var property in finalUserProps)
            {
                var adminProp = adminPlusProps.FirstOrDefault(a =>
                    a.PlotCode.Equals(property.FinancePlotNumber) && a.SiteCode.Equals(property.SiteCode));

                if (adminProp == null)
                {
                    continue;
                }

                property.Action = adminProp.Action;
                property.BuyingGuide = adminProp.BuyingGuide;
                property.LivingGuide = adminProp.LivingGuide;
                property.OptionsAndChoices = adminProp.OptionsAndChoices;
                property.Upgrades = adminProp.Upgrades;
                property.IsPurchaser = !string.IsNullOrEmpty(property.UserRole) && property.UserRole.Equals(Constants.UserRoles.Purchaser);
                property.LanguageCode = adminProp.LanguageCode.Equals(Context.Site.Language) ? adminProp.LanguageCode : Settings.GetSetting(Constants.Languages.ChineseLanguageIsoCode);
                property.FillingCabinet = adminProp.FillingCabinet.Any(x => x.Documents.Any());
            }

            return finalUserProps;
        }

        private List<UserProperty> GetDynamicsUserProperties(ContactInformation dynamicsProfile)
        {
            var userEmail = new UserEmailAddress { EmailAddress = dynamicsProfile.CurrentUserProfile.Email };

            var dynamicsUserProperties = _genericApiHandlerService.Post<List<UserProperty>>(ContactLookupApiPath, userEmail);

            if (dynamicsUserProperties == null)
            {
                return new List<UserProperty>();
            }

            return dynamicsUserProperties;
        }

        private List<AdminPlusProperty> GetAdminPlusUserProperties(ContactInformation dynamicsProfile)
        {
            var adminPlusUserProperties = _adminPlusPropertyService.GetAdminPlusUserProperties(dynamicsProfile.CurrentUserProfile.Email);
            if (adminPlusUserProperties == null)
            {
                return new List<AdminPlusProperty>();
            }

            return adminPlusUserProperties;
        }
    }
}