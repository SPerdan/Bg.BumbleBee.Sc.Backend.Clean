using BG.Feature.Developments.Controllers;
using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Services;
using BG.Feature.Developments.Tests.Helpers;
using BG.Foundation.JsonResults.Models.TableConfigurations;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using Xunit;

namespace BG.Feature.Developments.Tests.ControllersTests
{
    public class PropertiesControllerTests : IDisposable
    {
        private readonly Db _db;

        private readonly IPropertiesService _propertiesService;

        private readonly IPropertiesSearchService _propertiesSearchService;

        private readonly IDevelopmentsService _developmentsService;

        private readonly PropertiesController _propertiesController;

        public PropertiesControllerTests()
        {
            _db = new Db();
            _propertiesService = Substitute.For<IPropertiesService>();
            _propertiesSearchService = Substitute.For<IPropertiesSearchService>();
            _developmentsService = Substitute.For<IDevelopmentsService>();

            _propertiesController = new PropertiesController(_propertiesService, _propertiesSearchService, _developmentsService);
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
        public void Properties_Default_Results()
        {
            // Arrange
            var dbItem = new DbItem("Item", ID.NewID);

            _db.Add(dbItem);
            var dataSourceItem = _db.GetItem(dbItem.ID);

            var propertyItem = DevelopmentsHelper.CreatePropertyItem(new ID(), string.Empty, string.Empty,
                "True", "Completed", string.Empty, string.Empty, string.Empty,
                50005500, "Flat", "True");

            _developmentsService.GetRelatedDynamicsItem(Arg.Any<string>()).Returns(dataSourceItem);
            _propertiesSearchService.SearchProperties(Arg.Any<IPropertiesQuery>()).Returns(new List<PropertyItem> { propertyItem });

            _propertiesService.PropertiesTableData(Arg.Any<IEnumerable<PropertyItem>>(), dataSourceItem.ID.ToString(), 10).Returns(new TableData<PropertyData>());

            // Act
            var result = _propertiesController.Properties(10, dataSourceItem.ID.ToString());

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void Properties_RelatedItemReturnsException_ResponseJsonFailure()
        {
            // Arrange
            var dbItem = new DbItem("Item", ID.NewID);

            _db.Add(dbItem);
            var dataSourceItem = _db.GetItem(dbItem.ID);

            _developmentsService.GetRelatedDynamicsItem(Arg.Any<string>()).Throws(new Exception());

            // Act
            var siteContext = DevelopmentsHelper.SetFakeContext();
            DevelopmentsHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _propertiesController.Properties(10, dataSourceItem.ID.ToString());

                // Assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetPropertyBrowserTitle_Default_ResponseNotNull()
        {
            // Arrange
            var developmentId = ID.NewID.ToString();
            var propertyId = ID.NewID.ToString();
            var queryString = $"developmentId={developmentId}&propertyId={propertyId}";

            HttpContext.Current = new HttpContext(
                new HttpRequest("", "http://tempuri.org", queryString),
                new HttpResponse(new StringWriter())
            );

            // Act
            var result = _propertiesController.GetPropertyBrowserTitle();

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetPropertyDescription_Default_ResponseNotNull()
        {
            // Arrange
            var developmentId = ID.NewID.ToString();
            var propertyId = ID.NewID.ToString();
            var queryString = $"developmentId={developmentId}&propertyId={propertyId}";

            HttpContext.Current = new HttpContext(
                request: new HttpRequest("", "http://tempuri.org", queryString),
                new HttpResponse(new StringWriter())
            );

            // Act
            var result = _propertiesController.GetPropertyDescription();

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetPropertyFeatureArticle_Default_ResponseNotNull()
        {
            // Arrange
            var developmentId = ID.NewID.ToString();
            var propertyId = ID.NewID.ToString();
            var queryString = $"developmentId={developmentId}&propertyId={propertyId}";

            HttpContext.Current = new HttpContext(
                request: new HttpRequest("", "http://tempuri.org", queryString),
                new HttpResponse(new StringWriter())
            );

            // Act
            var result = _propertiesController.GetPropertyFeatureArticle();

            // Assert
            Assert.NotNull(result);
        }
    }
}