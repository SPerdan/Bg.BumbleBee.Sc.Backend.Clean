using System;

namespace BG.Foundation.CookiesManager.Services
{
    public interface ICookiesService
    {
        string GetCookieValue(string cookieName);
        void ClearCookieValue(string cookieName);
        void SetCookie(string cookieName, string cookieValue, DateTime lifeTime, bool requireConsent = false,
            bool httpOnly = true, bool isSessionCookie = true);
        void DeleteCookie(string cookieName);
        bool CheckIfCookieExists(string cookieName);
    }
}
