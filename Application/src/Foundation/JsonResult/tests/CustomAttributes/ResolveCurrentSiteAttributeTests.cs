using BG.Foundation.JsonResults.CustomAttributes;
using NSubstitute;
using Sitecore.Collections;
using Sitecore.Sites;
using Sitecore.Web;
using System;
using System.Web;
using System.Web.Mvc;
using Xunit;

namespace BG.Foundation.JsonResults.Tests.CustomAttributes
{
    public class ResolveCurrentSiteAttributeTests : IDisposable
    {
        public ResolveCurrentSiteAttributeTests()
        {
            SiteContextFactory.Sites.Add(SiteInfo.Create(new StringDictionary { { "rootPath", "/sitecore/content" }, { "name", "mySite" } }));
            SiteContextFactory.Sites.Add(SiteInfo.Create(new StringDictionary { { "rootPath", "/sitecore/content" }, { "name", "default" } }));
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                SiteContextFactory.Reset();
            }
        }

        [Fact]
        public void ResolveCurrentSiteAttributeTests_OnActionExecuting_UrlReferrerWithQueryString()
        {
            // Arrange
            Sitecore.Context.SetActiveSite("default");

            var contextMock = Substitute.For<HttpContextBase>();
            var requestMock = Substitute.For<HttpRequestBase>();

            requestMock.UrlReferrer.Returns(new Uri("http://dev.berkeley.local/?sc_site=mySite"));
            contextMock.Request.Returns(requestMock);
            var filterContext = Substitute.For<ActionExecutingContext>();
            filterContext.HttpContext.Returns(contextMock);

            // Act
            var resolveCurrentSiteAttribute = new ResolveCurrentSiteAttribute();
            resolveCurrentSiteAttribute.OnActionExecuting(filterContext);

            // Assert
            Assert.Equal("mySite", Sitecore.Context.Site.Name);
        }

        [Fact]
        public void ResolveCurrentSiteAttributeTests_OnActionExecuting_MissingUrlReferrer()
        {
            // Arrange
            Sitecore.Context.SetActiveSite("default");

            var contextMock = Substitute.For<HttpContextBase>();
            var requestMock = Substitute.For<HttpRequestBase>();

            contextMock.Request.Returns(requestMock);
            var filterContext = Substitute.For<ActionExecutingContext>();
            filterContext.HttpContext.Returns(contextMock);

            // Act
            var resolveCurrentSiteAttribute = new ResolveCurrentSiteAttribute();
            resolveCurrentSiteAttribute.OnActionExecuting(filterContext);

            // Assert
            Assert.NotEqual("mySite", Sitecore.Context.Site.Name);
        }

        [Fact]
        public void ResolveCurrentSiteAttributeTests_OnActionExecuting_MissingSiteQueryString()
        {
            // Arrange
            Sitecore.Context.SetActiveSite("default");

            var contextMock = Substitute.For<HttpContextBase>();
            var requestMock = Substitute.For<HttpRequestBase>();

            requestMock.UrlReferrer.Returns(new Uri("http://dev.berkeley.local/?sc_lang=en"));
            contextMock.Request.Returns(requestMock);
            var filterContext = Substitute.For<ActionExecutingContext>();
            filterContext.HttpContext.Returns(contextMock);

            // Act
            var resolveCurrentSiteAttribute = new ResolveCurrentSiteAttribute();
            resolveCurrentSiteAttribute.OnActionExecuting(filterContext);

            // Assert
            Assert.NotEqual("mySite", Sitecore.Context.Site.Name);
        }
    }
}
