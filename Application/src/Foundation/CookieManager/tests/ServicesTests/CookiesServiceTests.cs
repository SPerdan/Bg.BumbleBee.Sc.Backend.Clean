using BG.Foundation.CookiesManager.Repositories;
using BG.Foundation.CookiesManager.Services;
using BG.Foundation.CookiesManager.Tests.RepositoriesTests;
using System;
using System.Web;
using Xunit;

namespace BG.Foundation.CookiesManager.Tests.ServicesTests
{
    public class CookiesServiceTests
    {
        private readonly HttpRequestBase _httpRequest;
        private readonly HttpResponseBase _httpResponse;

        private const string CookieName = "testCookie";

        public CookiesServiceTests()
        {
            _httpRequest = Mocks.HttpRequest();
            _httpResponse = Mocks.HttpResponse();
        }

        [Fact]
        public void GetCookieValue_CookieExists_ReturnCookieValue()
        {
            var cookie = new HttpCookie(CookieName, "test");
            _httpRequest.Cookies.Add(cookie);

            var cookiesRepository = new CookiesRepository(_httpRequest, _httpResponse);
            var cookieService = new CookiesService(cookiesRepository);

            var result = cookieService.GetCookieValue(CookieName);

            Assert.Equal("test", result);
        }

        [Fact]
        public void SetCookie_WithConsentNeededAndExisting_SetCookie()
        {
            var cookie = new HttpCookie("cookie-law", "test");
            _httpRequest.Cookies.Add(cookie);

            var cookieRepository = new CookiesRepository(_httpRequest, _httpResponse);
            var cookieService = new CookiesService(cookieRepository);
            cookieService.SetCookie(CookieName, "testCookie", DateTime.MinValue, true);

            var cookie2 = _httpResponse.Cookies[CookieName];

            Assert.NotNull(cookie2);
            Assert.Equal("testCookie", cookie2.Value);
        }

        [Fact]
        public void SetCookie_WithConsentNeededButMissing_CookieNotSet()
        {
            var cookieRepository = new CookiesRepository(_httpRequest, _httpResponse);
            var cookieService = new CookiesService(cookieRepository);
            cookieService.SetCookie(CookieName, "testCookie", DateTime.MinValue, true);

            var cookie2 = _httpResponse.Cookies[CookieName];

            Assert.Null(cookie2);
        }

        [Fact]
        public void SetCookie_NoRequiredConsent_UpdateCookie()
        {
            const string newCookieValue = "my new value";
            var cookie = SetTestCookie();
            _httpRequest.Cookies.Add(cookie);
            _httpResponse.Cookies.Add(cookie);

            var cookieRepository = new CookiesRepository(_httpRequest, _httpResponse);
            var cookieService = new CookiesService(cookieRepository);
            cookieService.SetCookie(CookieName, newCookieValue, DateTime.MinValue);

            var updatedCookie = _httpResponse.Cookies[CookieName];

            Assert.NotNull(updatedCookie);
            Assert.Equal(newCookieValue, updatedCookie.Value);
        }

        [Fact]
        public void SetCookie_NoRequiredConsent_AddCookie()
        {
            const string cookieValue = "my cookie value";

            var cookieRepository = new CookiesRepository(_httpRequest, _httpResponse);
            var cookieService = new CookiesService(cookieRepository);
            cookieService.SetCookie(CookieName, cookieValue, DateTime.MinValue);

            var returnedCookie = _httpResponse.Cookies[CookieName];

            Assert.NotNull(returnedCookie);
            Assert.Equal(cookieValue, returnedCookie.Value);
        }

        [Fact]
        public void SetCookie_HasCookieConsent_UpdateCookie()
        {
            var cookieConsent = new HttpCookie("cookie-law", "test");
            _httpRequest.Cookies.Add(cookieConsent);

            const string newCookieValue = "my new value";
            var cookie = SetTestCookie();
            _httpRequest.Cookies.Add(cookie);
            _httpResponse.Cookies.Add(cookie);

            var cookieRepository = new CookiesRepository(_httpRequest, _httpResponse);
            var cookieService = new CookiesService(cookieRepository);
            cookieService.SetCookie(CookieName, newCookieValue, DateTime.Now, true);

            var returnedCookie = _httpResponse.Cookies[CookieName];

            Assert.NotNull(returnedCookie);
            Assert.Equal(newCookieValue, returnedCookie.Value);
        }

        [Fact]
        public void ClearCookieValue_Default_RemovesCookie()
        {
            var cookie = SetTestCookie();
            _httpRequest.Cookies.Add(cookie);
            _httpResponse.Cookies.Add(cookie);

            var cookieRepository = new CookiesRepository(_httpRequest, _httpResponse);
            var cookieService = new CookiesService(cookieRepository);
            cookieService.ClearCookieValue(CookieName);

            var returnedCookie = _httpResponse.Cookies[CookieName];

            Assert.NotNull(returnedCookie);
            Assert.Equal(DateTime.Now.AddYears(-1).Date, returnedCookie.Expires.Date);
        }

        private static HttpCookie SetTestCookie()
        {
            return new HttpCookie(CookieName)
            {
                Value = "test",
                Domain = (new Uri("https://localhost")).Host,
                HttpOnly = true,
                Secure = true,
                Expires = DateTime.Now.AddDays(1)
            };
        }
    }
}
