using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Common.Models;
using BG.Foundation.Common.Repositories;
using BG.Foundation.CookiesManager.Services;
using Sitecore.Configuration;
using Sitecore.Diagnostics;
using Sitecore.Security.Accounts;
using System;

namespace BG.Foundation.Common.Services
{
    public class LanguageSwitcherService : ILanguageSwitcherService
    {
        private readonly ILanguageRepository _languageRepository;
        private readonly ICookiesService _cookiesService;

        public LanguageSwitcherService(ILanguageRepository languageRepository, ICookiesService cookiesService)
        {
            _languageRepository = languageRepository;
            _cookiesService = cookiesService;
        }
        public LanguageSwitcherModel GetLanguageSwitcher()
        {
            var switcher = new LanguageSwitcherModel();

            try
            {
                if (!Sitecore.Context.User.IsInRole(Role.FromName(Settings.GetSetting(Utilities.Constants.SettingsItems.MhpUserRole))) || !ItemExtensions.IsMyHomePlusItem(Sitecore.Context.Item))
                {
                    return switcher;
                }

                switcher.IsActive = true;
                switcher.Languages = _languageRepository.GetLanguages();

                return switcher;
            }

            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return switcher;
        }

        public void SetMhpLanguageCookie(string language)
        {
            _cookiesService.SetCookie(CookiesManager.Constants.CookieSettings.MhpLanguageCookieName, language, DateTime.Now.AddDays(CookiesManager.Constants.CookieSettings.MhpLanguageCookieExpirationTime), isSessionCookie: false);
        }
    }
}
