using System;
using System.Web;

namespace BG.Foundation.CookiesManager.Repositories
{
    public interface ICookiesRepository
    {
        void AddCookie(string name, DateTime lifePeriod, string cookieValue, bool httpOnly = true);
        void UpdateCookie(string name, DateTime lifePeriod, string cookieValue, bool httpOnly = true);
        bool CheckIfCookieExists(string cookieName);
        bool HasCookieConsent();
        string GetCookieValue(string cookieName);
        void ClearCookieValue(string cookieName);
        void DeleteCookie(string cookieName);
    }
}
