using BG.Foundation.CookiesManager.Repositories;
using System;

namespace BG.Foundation.CookiesManager.Services
{
    public class CookiesService : ICookiesService
    {
        private readonly ICookiesRepository _cookiesRepository;

        public CookiesService(ICookiesRepository cookiesRepository)
        {
            _cookiesRepository = cookiesRepository;
        }

        public void SetCookie(string cookieName, string cookieValue, DateTime lifeTime, bool requireConsent = false, bool httpOnly = true, bool isSessionCookie = true)
        {
            var cookieLifeTime = isSessionCookie ? DateTime.MinValue : lifeTime;

            if (!requireConsent)
            {
                if (_cookiesRepository.CheckIfCookieExists(cookieName))
                {
                    _cookiesRepository.UpdateCookie(cookieName, cookieLifeTime, cookieValue, httpOnly);
                }
                else
                {
                    _cookiesRepository.AddCookie(cookieName, cookieLifeTime, cookieValue, httpOnly);
                }
            }
            else
            {
                if (!_cookiesRepository.HasCookieConsent())
                {
                    return;
                }

                if (_cookiesRepository.CheckIfCookieExists(cookieName))
                {
                    _cookiesRepository.UpdateCookie(cookieName, cookieLifeTime, cookieValue, httpOnly);
                }
                else
                {
                    _cookiesRepository.AddCookie(cookieName, cookieLifeTime, cookieValue, httpOnly);
                }
            }
        }

        public string GetCookieValue(string cookieName)
        {
            return _cookiesRepository.GetCookieValue(cookieName) ?? string.Empty;
        }

        public void ClearCookieValue(string cookieName)
        {
            _cookiesRepository.ClearCookieValue(cookieName);
        }

        public void DeleteCookie(string cookieName)
        {
            _cookiesRepository.DeleteCookie(cookieName);
        }

        public bool CheckIfCookieExists(string cookieName)
        {
            return _cookiesRepository.CheckIfCookieExists(cookieName);
        }
    }
}
