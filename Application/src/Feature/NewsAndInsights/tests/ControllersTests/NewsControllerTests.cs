using BG.Feature.NewsAndInsights.Controllers;
using BG.Feature.NewsAndInsights.Models;
using BG.Feature.NewsAndInsights.Services;
using BG.Feature.NewsAndInsights.Tests.Helpers;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using Xunit;

namespace BG.Feature.NewsAndInsights.Tests.ControllersTests
{
    public class NewsControllerTests : IDisposable
    {
        private readonly INewsSearchService _substituteNewsSearchService;
        private readonly INewsService _substituteNewsService;
        private readonly NewsController _newsController;
        private readonly Db _db;

        public NewsControllerTests()
        {
            _db = new Db();
            _substituteNewsSearchService = Substitute.For<INewsSearchService>();
            _substituteNewsService = Substitute.For<INewsService>();
            _newsController = new NewsController(_substituteNewsSearchService, _substituteNewsService);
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
                _db?.Dispose();
            }
        }

        [Fact]
        public void News_Default_EmptyResult()
        {
            var siteContext = SetFakeContext();
            SetDictionaryStructure();
            using (new SiteContextSwitcher(siteContext))
            {
                _substituteNewsSearchService.SearchNews(Arg.Any<NewsQuery>()).Returns(new NewsResults());

                var result = _newsController.News(0, 3);

                Assert.NotNull(result);
            }
        }

        [Fact]
        public void News_Default_ErrorResponse()
        {
            _substituteNewsSearchService.SearchNews(Arg.Any<NewsQuery>()).Throws(new Exception());

            var siteContext = NewsHelper.SetFakeContext();
            NewsHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _newsController.News(0, 3);

                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetNews_NotNullUrlReferrer_ReturnsResult()
        {
            var fakeRequest = Substitute.For<HttpRequestBase>();
            fakeRequest.UrlReferrer.ReturnsForAnyArgs(new Uri("http://dev.berkeley.local/"));

            var fakeContext = Substitute.For<HttpContextBase>();
            fakeRequest.Headers.Returns(new WebHeaderCollection { { "X-Requested-With", "XMLHttpRequest" } });
            fakeContext.Request.Returns(fakeRequest);

            _substituteNewsSearchService.GetDefaultSelectedNews("/").Returns(Constants.AllFilters.AllBrands);

            _newsController.ControllerContext = new ControllerContext(fakeContext, new RouteData(), _newsController);

            var result = _newsController.GetNews();
            Assert.NotNull(result);
        }

        [Fact]
        public void GetNews_NullUrlReferrer_ReturnsResult()
        {
            var fakeRequest = Substitute.For<HttpRequestBase>();

            var fakeContext = Substitute.For<HttpContextBase>();
            fakeRequest.Headers.Returns(new WebHeaderCollection { { "X-Requested-With", "XMLHttpRequest" } });
            fakeContext.Request.Returns(fakeRequest);

            _substituteNewsSearchService.GetDefaultSelectedNews("/").Returns(Constants.AllFilters.AllBrands);

            _newsController.ControllerContext = new ControllerContext(fakeContext, new RouteData(), _newsController);

            var result = _newsController.GetNews();
            Assert.NotNull(result);
        }

        [Fact]
        public void GetRelatedLatestNews_Default_ReturnsResult()
        {
            // Arrange
            _substituteNewsService.GetRelatedLatestNews().Returns(new List<RelatedLatestNewsItem>());

            // Act
            var result = _newsController.GetRelatedLatestNews();

            // Assert
            Assert.NotNull(result);
        }

        private void SetDictionaryStructure()
        {
            var dbStructure =
                new DbItem("BGTenant", new ID())
                {
                    new DbItem("GroupWebsite", new ID())
                    {
                        new DbItem("Home", new ID())
                        {
                            new DbItem("Data", new ID())
                            {
                                new DbItem("Dictionary", new ID())
                            }
                        }
                    }
                };

            _db.Add(dbStructure);
        }

        private FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary()
            {
                ["rootPath"] = "/sitecore/content",
                ["database"] = "master",
                ["dictionaryPath"] = "/sitecore/content/BGTenant/GroupWebsite/Home/Data/Dictionary"
            });
        }

    }
}
