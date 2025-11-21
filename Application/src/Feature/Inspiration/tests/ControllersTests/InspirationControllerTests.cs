using BG.Feature.Inspiration.Controllers;
using BG.Feature.Inspiration.Models;
using BG.Feature.Inspiration.Repositories;
using BG.Feature.Inspiration.Services;
using BG.Feature.Inspiration.Tests.Helpers;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.Sites;
using System;
using System.Net;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using Xunit;

namespace BG.Feature.Inspiration.Tests.ControllersTests
{
    public class InspirationControllerTests : IDisposable
    {
        private readonly Db _db;
        private readonly IInspirationService _substituteInspirationService;
        private readonly IInspirationRepository _substituteInspirationRepository;
        private readonly InspirationController _inspirationController;

        private readonly string viewPathName = "~/Views/Feature/Inspiration/Inspiration.cshtml";

        public InspirationControllerTests()
        {
            _db = new Db();

            _substituteInspirationRepository = Substitute.For<IInspirationRepository>();
            _substituteInspirationService = Substitute.For<IInspirationService>();

            _inspirationController = new InspirationController(_substituteInspirationService, _substituteInspirationRepository);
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
        public void GetAllInspirationFilters_Positive_ReturnsFilters()
        {
            // Arrange
            _substituteInspirationRepository.GetAllFilters().Returns(new InspirationFilters());
            var inspirationController = new InspirationController(_substituteInspirationService, _substituteInspirationRepository);

            var siteContext = InspirationHelper.SetFakeContext();
            InspirationHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = inspirationController.GetAllInspirationFilters();
                var statusProperty = result.Data.GetType().GetProperty("Status", BindingFlags.Instance | BindingFlags.Public);

                // Assert
                Assert.NotNull(result);
                Assert.Equal("success", statusProperty?.GetValue(result.Data));
            }
        }

        [Fact]
        public void GetAllInspirationFilters_Negative_ReturnsJsonFailure()
        {
            // Arrange
            _substituteInspirationRepository.GetAllFilters().Throws(new Exception());
            var inspirationController = new InspirationController(_substituteInspirationService, _substituteInspirationRepository);

            // Act
            var siteContext = InspirationHelper.SetFakeContext();
            InspirationHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = inspirationController.GetAllInspirationFilters();
                var statusProperty = result.Data.GetType().GetProperty("Status", BindingFlags.Instance | BindingFlags.Public);

                // Assert
                Assert.NotNull(result);
                Assert.Equal("failure", statusProperty?.GetValue(result.Data));
            }
        }

        [Fact]
        public void GetInspirations_RequestReferrerNotNull_ReturnsResult()
        {
            var fakeRequest = Substitute.For<HttpRequestBase>();
            fakeRequest.UrlReferrer.ReturnsForAnyArgs(new Uri("http://dev.berkeley.local/"));

            var fakeContext = Substitute.For<HttpContextBase>();
            fakeRequest.Headers.Returns(new WebHeaderCollection { { "X-Requested-With", "XMLHttpRequest" } });
            fakeContext.Request.Returns(fakeRequest);

            _substituteInspirationService.GetDefaultSelectedDevelopment("/").Returns(Constants.AllFilters.AllDevelopments);
            _inspirationController.ControllerContext = new ControllerContext(fakeContext, new RouteData(), _inspirationController);

            var result = _inspirationController.GetInspirations();
            var viewResult = (ViewResultBase)result;

            Assert.NotNull(result);
            Assert.Equal(viewPathName, viewResult.ViewName);
        }

        [Fact]
        public void GetInspirations_RequestReferrerNull_ReturnsResult()
        {
            var fakeRequest = Substitute.For<HttpRequestBase>();

            var fakeContext = Substitute.For<HttpContextBase>();
            fakeRequest.Headers.Returns(new WebHeaderCollection { { "X-Requested-With", "XMLHttpRequest" } });
            fakeContext.Request.Returns(fakeRequest);

            _substituteInspirationService.GetDefaultSelectedDevelopment("/").Returns(Constants.AllFilters.AllDevelopments);
            _inspirationController.ControllerContext = new ControllerContext(fakeContext, new RouteData(), _inspirationController);

            var result = _inspirationController.GetInspirations();
            var viewResult = (ViewResultBase)result;

            Assert.NotNull(result);
            Assert.Equal(viewPathName, viewResult.ViewName);
        }

        [Fact]
        public void Inspiration_Default_EmptyResult()
        {
            // Arrange
            var siteContext = InspirationHelper.SetFakeContext();
            InspirationHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                _substituteInspirationService.SearchInspiration(Arg.Any<InspirationQuery>()).Returns(new InspirationResults());

                // Act
                var result = _inspirationController.Inspiration();
                var statusProperty = result.Data.GetType().GetProperty("Status", BindingFlags.Instance | BindingFlags.Public);

                // Assert
                Assert.NotNull(result);
                Assert.Equal("success", statusProperty?.GetValue(result.Data));
            }
        }

        [Fact]
        public void Inspiration_Default_ErrorResponse()
        {
            // Arrange
            var siteContext = InspirationHelper.SetFakeContext();
            InspirationHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                _substituteInspirationService.SearchInspiration(Arg.Any<InspirationQuery>()).Throws(new Exception());

                // Act
                var result = _inspirationController.Inspiration();
                var statusProperty = result.Data.GetType().GetProperty("Status", BindingFlags.Instance | BindingFlags.Public);

                // Assert
                Assert.NotNull(result);
                Assert.Equal("failure", statusProperty?.GetValue(result.Data));
            }
        }

        [Fact]
        public void InspirationJSONIDSchema_Default_JSONResponse()
        {
            // Arrange
            var itemId = new ID();
            InspirationHelper.SetJSONIDSchemaItem(_db, itemId);

            _db.Configuration.Settings["InspirationArticlesPerPageDefaultNumber"] = Constants.TopNavigation.GroupLogoPath;

            var siteContext = InspirationHelper.SetFakeContext();
            InspirationHelper.SetGlobalSiteLogoStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = _db.GetItem(itemId);

                // Act
                var result = _inspirationController.InspirationJSONIDSchema();
                var viewResult = (ViewResultBase)result;

                var expected = $"<script type=\"application/ld+json\">Title: JSONID Page Title</script>";

                // Assert
                Assert.NotNull(result);
                Assert.Equal(expected, viewResult.Model);
            }
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        public void InspirationJSONIDSchema_InvalidateboilePlateSchemaId_EmptyResult(int invalidateState)
        {
            // Arrange
            var itemId = new ID();
            InspirationHelper.SetJSONIDSchemaItem(_db, itemId, invalidateState);

            var siteContext = InspirationHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = _db.GetItem(itemId);

                // Act
                var result = _inspirationController.InspirationJSONIDSchema();
                var viewResult = (ViewResultBase)result;

                // Assert
                Assert.NotNull(result);
                Assert.Equal(string.Empty, viewResult.Model);
            }
        }
    }
}