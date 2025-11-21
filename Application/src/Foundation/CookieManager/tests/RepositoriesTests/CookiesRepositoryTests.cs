using BG.Foundation.CookiesManager.Repositories;
using System;
using System.Web;
using Xunit;

namespace BG.Foundation.CookiesManager.Tests.RepositoriesTests
{
    public class CookiesRepositoryTests
    {
        private readonly HttpRequestBase _httpRequest;
        private readonly HttpResponseBase _httpResponse;

        private const string CookieName = "testCookie";

        public CookiesRepositoryTests()
        {
            _httpRequest = Mocks.HttpRequest();
            _httpResponse = Mocks.HttpResponse();
        }

        [Fact]
        public void CheckIfCookieExists_CookieExists_ReturnTrue()
        {
            _httpRequest.Cookies.Add(new HttpCookie(CookieName, "test"));
            var cookiesRepositories = new CookiesRepository(_httpRequest, _httpResponse);
            // Act
            var result = cookiesRepositories.CheckIfCookieExists(CookieName);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void CheckIfCookieExists_CookieNotExists_ReturnFalse()
        {
            _httpRequest.Cookies.Add(new HttpCookie(CookieName, "test"));
            var cookiesRepositories = new CookiesRepository(_httpRequest, _httpResponse);
            // Act
            var result = cookiesRepositories.CheckIfCookieExists("missingCookie");

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void HasCookieConsent_CookieConsentExists_ReturnTrue()
        {
            _httpRequest.Cookies.Add(new HttpCookie("cookie-law", "test"));
            var cookiesRepositories = new CookiesRepository(_httpRequest, _httpResponse);
            // Act
            var result = cookiesRepositories.HasCookieConsent();

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void HasCookieConsent_CookieConsentMissing_ReturnFalse()
        {
            var cookiesRepositories = new CookiesRepository(_httpRequest, _httpResponse);
            // Act
            var result = cookiesRepositories.HasCookieConsent();

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void GetCookieValue_CookieExists_ReturnCookieValue()
        {
            var cookie = new HttpCookie(CookieName, "test");
            _httpRequest.Cookies.Add(cookie);

            var cookiesRepositories = new CookiesRepository(_httpRequest, _httpResponse);

            // Act
            var result = cookiesRepositories.GetCookieValue(CookieName);

            // Assert
            Assert.Equal(cookie.Value, result);
        }

        [Fact]
        public void GetCookieValue_CookieNotExists_ReturnStringEmpty()
        {
            var cookiesRepositories = new CookiesRepository(_httpRequest, _httpResponse);

            // Act
            var result = cookiesRepositories.GetCookieValue(CookieName);

            // Assert
            Assert.Equal(string.Empty, result);
        }

        [Fact]
        public void AddCookie_CookieIsAddedCorrectly()
        {
            var cookiesRepositories = new CookiesRepository(_httpRequest, _httpResponse);

            // Act
            cookiesRepositories.AddCookie(CookieName, DateTime.MinValue, "test");

            var cookie = _httpResponse.Cookies[CookieName];

            // Assert
            Assert.NotNull(cookie);
            Assert.Equal("test", cookie.Value);
        }

        [Fact]
        public void UpdateCookie_CookieExist_IsCookieUpdated()
        {
            var cookie = SetTestCookie();
            _httpRequest.Cookies.Add(cookie);
            var cookiesRepositories = new CookiesRepository(_httpRequest, _httpResponse);

            // Act
            cookiesRepositories.UpdateCookie(CookieName, DateTime.MinValue, "newValue");

            // Assert
            Assert.NotNull(cookie);
            Assert.Equal("newValue", cookie.Value);
        }

        [Fact]
        public void UpdateCookie_NullCookie_NoUpdates()
        {
            var cookiesRepositories = new CookiesRepository(_httpRequest, _httpResponse);

            // Act
            cookiesRepositories.UpdateCookie("testCookie", DateTime.MinValue, "newValue");

            var cookie = _httpResponse.Cookies[CookieName];
            Assert.Null(cookie);
        }

        [Fact]
        public void ClearCookieValue_NullCookie_NoChanges()
        {
            var cookiesRepositories = new CookiesRepository(_httpRequest, _httpResponse);

            cookiesRepositories.ClearCookieValue("testCookie");

            var cookie = _httpResponse.Cookies[CookieName];
            Assert.Null(cookie);
        }

        [Fact]
        public void ClearCookieValue_Default_SetExpiredCookie()
        {
            var cookie = SetTestCookie();
            _httpRequest.Cookies.Add(cookie);

            var cookiesRepositories = new CookiesRepository(_httpRequest, _httpResponse);
            cookiesRepositories.ClearCookieValue(CookieName);

            var updatedCookie = _httpResponse.Cookies[CookieName];

            Assert.NotNull(updatedCookie);
            Assert.Equal(DateTime.Now.AddYears(-1).Date, updatedCookie.Expires.Date);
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

