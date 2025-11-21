using System;
using System.Linq;
using System.Web;

namespace BG.Foundation.CookiesManager.Repositories
{
    public class CookiesRepository : ICookiesRepository
    {
        private readonly HttpRequestBase _request;
        private readonly HttpResponseBase _response;

        public CookiesRepository(HttpRequestBase request, HttpResponseBase response)
        {
            _request = request;
            _response = response;
        }

        public void AddCookie(string name, DateTime lifePeriod, string cookieValue, bool httpOnly = true)
        {
            var cookie = new HttpCookie(name)
            {
                Expires = lifePeriod,// session cookie
                Domain = _request?.Url?.Host ?? HttpContext.Current.Request.Url.Host,
                HttpOnly = httpOnly,
                Secure = true,
                Value = cookieValue
            };

            _response.Cookies.Add(cookie);
            _response.SetCookie(cookie);
        }

        public void UpdateCookie(string name, DateTime lifePeriod, string cookieValue, bool httpOnly = true)
        {
            var cookie = _request.Cookies[name];
            if (cookie == null)
            {
                return;
            }

            cookie.Expires = lifePeriod;
            cookie.HttpOnly = httpOnly;
            cookie.Domain = _request?.Url?.Host ?? HttpContext.Current.Request.Url.Host;
            cookie.Secure = true;
            cookie.Value = cookieValue;
            _response.SetCookie(cookie);
        }

        public bool CheckIfCookieExists(string cookieName)
        {
            return _request.Cookies.AllKeys.Contains(cookieName);
        }

        public bool HasCookieConsent()
        {
            return _request.Cookies.AllKeys.Contains(Constants.CookieKeys.CookieLaw);
        }

        public string GetCookieValue(string cookieName)
        {
            return _request.Cookies[cookieName]?.Value ?? string.Empty;
        }

        public void ClearCookieValue(string cookieName)
        {
            var cookie = _request.Cookies[cookieName];
            if (cookie == null || string.IsNullOrWhiteSpace(cookie.Value))
            {
                return;
            }

            cookie.Expires = DateTime.Now.AddYears(-1);
            cookie.Value = "";

            UpdateCookie(cookieName, cookie.Expires, cookie.Value);

            _response.Cookies.Set(cookie);
            _request.Cookies.Set(cookie);
        }

        public void DeleteCookie(string cookieName)
        {
            var currentCookie = _request.Cookies[cookieName];
            if (currentCookie != null)
            {
                _response.Cookies.Remove(cookieName);
                currentCookie.Expires = DateTime.Now.AddDays(-10);
                currentCookie.Value = null;
                currentCookie.Domain = _request?.Url?.Host ?? HttpContext.Current.Request.Url.Host;
                _response.SetCookie(currentCookie);
            }
        }
    }
}
