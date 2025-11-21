using NSubstitute;
using System;
using System.Web;

namespace BG.Foundation.CookiesManager.Tests.RepositoriesTests
{
    public static class Mocks
    {
        public static HttpRequestBase HttpRequest()
        {
            var httpRequest = Substitute.For<HttpRequestBase>();
            httpRequest.Url.Returns(new Uri("https://localhost"));
            httpRequest.Cookies.Returns(new HttpCookieCollection());
            return httpRequest;
        }

        public static HttpResponseBase HttpResponse()
        {
            var httpResponse = Substitute.For<HttpResponseBase>();
            httpResponse.Cookies.Returns(new HttpCookieCollection());
            return httpResponse;
        }
    }
}