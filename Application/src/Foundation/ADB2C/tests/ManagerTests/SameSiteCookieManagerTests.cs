using BG.Foundation.ADB2C.Manager;
using Lucene.Net.Util;
using Microsoft.Owin;
using Microsoft.Owin.Infrastructure;
using NSubstitute;
using System;
using Xunit;
using SameSiteMode = Microsoft.Owin.SameSiteMode;


namespace BG.Foundation.ADB2C.Tests.ManagerTests
{
    public class SameSiteCookieManagerTests
    {
        private SameSiteCookieManager SameSiteCookieManager { get; set; }
        private readonly ICookieManager _cookieManager;
        public SameSiteCookieManagerTests()
        {
            _cookieManager = Substitute.For<ICookieManager>();
        }

        [Fact]
        public void AppendResponseCookie_Default_HeadersNotNull()
        {
            //arrange
            const string key = "testCookieKey";
            const string value = "testCookieValue";
            var options = new CookieOptions()
            {
                HttpOnly = true,
                Secure = true
            };
            var cookieValue =
                $"{key}={value};expires=Thu, 31 Dec 2015 23:01:01 GMT; domain=testdomain.com; path=/;httponly; secure={options.Secure}; samesite={options.SameSite}";
            var owinContext = SetOwinRequestWithHeaders("User-Agent", "chrome",  cookieValue);

            SameSiteCookieManager = new SameSiteCookieManager(_cookieManager);

            //act
            SameSiteCookieManager.AppendResponseCookie(owinContext, key, value, options);

            //assert
            Assert.NotNull(owinContext);
            Assert.NotNull(owinContext.Request.Headers.GetValues("Set-Cookie"));
        }

        [Fact]
        public void DeleteCookie_NoCookieSet_ResponseNull()
        {
            //arrange
            var owinContext = SetOwinRequestWithHeaders("User-Agent", "somethingElse", "");

            const string key = "testCookieKey";
            var options = new CookieOptions()
            {
                HttpOnly = true,
                SameSite = SameSiteMode.None,
                Secure = true
            };

            SameSiteCookieManager = new SameSiteCookieManager(_cookieManager);
            //act
            SameSiteCookieManager.DeleteCookie(owinContext, key, options);

            //assert
            Assert.NotNull(owinContext);
            Assert.Null(owinContext.Response.Cookies);
        }

        [Fact]
        public void DeleteCookie_Default_ThrowsException()
        {
            //arrange
            var owinContext = SetOwinRequestWithHeaders("User-Agent", "somethingElse", "");

            const string key = "testCookieKey";
            var options = new CookieOptions()
            {
                HttpOnly = true,
                SameSite = SameSiteMode.None,
                Secure = true
            };

            SameSiteCookieManager = new SameSiteCookieManager();
            
            //act
            _cookieManager.DeleteCookie(owinContext, key, options);
            
            //assert
            Assert.ThrowsAny<Exception>(() => SameSiteCookieManager.DeleteCookie(owinContext, key, options));
        }

        [Fact]
        public void GetRequestCookie_Default_ResponseNotNull()
        {
            //arrange
            const string key = "testCookieKey";
            const string value = "testCookieValue";
            var options = new CookieOptions()
            {
                HttpOnly = true,
                SameSite = SameSiteMode.None,
                Secure = true,
            };
            var cookieValue =
                $"{key}={value};expires=Thu, 31 Dec 2015 23:01:01 GMT; domain=testdomain.com; path=/;httponly; secure={options.Secure}; samesite={options.SameSite}";

            var owinContext = SetOwinRequestWithHeaders("User-Agent", "chrome", cookieValue);

            SameSiteCookieManager = new SameSiteCookieManager(_cookieManager);
            //act
            SameSiteCookieManager.GetRequestCookie(owinContext, key);

            //assert
            Assert.NotNull(owinContext);
            Assert.NotNull(owinContext.Request.Headers.GetValues("Set-Cookie"));
        }

        private static IOwinContext SetOwinRequestWithHeaders(string headerKey = "", string headerValue = "", string cookieValue = "")
        {
            var owinContext = Substitute.For<IOwinContext>();
            var owinResponse = Substitute.For<IOwinResponse>();
            var owinRequest = Substitute.For<IOwinRequest>();

            var headers = new HeaderDictionary(new IdentityDictionary<string, string[]>())
            {
                [headerKey] = headerValue,
                ["Set-Cookie"] = cookieValue
            };
            owinRequest.Headers.Returns(headers);


            owinContext.Request.ReturnsForAnyArgs(owinRequest);
            owinContext.Response.ReturnsForAnyArgs(owinResponse);

            return owinContext;
        }
    }
}
