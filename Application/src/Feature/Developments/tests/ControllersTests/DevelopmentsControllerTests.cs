using BG.Feature.Developments.Controllers;
using BG.Feature.Developments.Models;
using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Services;
using BG.Foundation.BumbleBeeScSettings.Models.Development;
using NSubstitute;
using Sitecore.Data;
using Sitecore.FakeDb;
using System;
using System.IO;
using System.Web;
using Xunit;

namespace BG.Feature.Developments.Tests.ControllersTests
{
	public class DevelopmentsControllerTests : IDisposable
    {
        private readonly Db _db;

        private readonly IDevelopmentsService _developmentsService;
        private readonly IDevelopmentsRepository _developmentsRepository;

        public DevelopmentsControllerTests()
        {
            _db = new Db();
            _developmentsService = Substitute.For<IDevelopmentsService>();
            _developmentsRepository = Substitute.For<IDevelopmentsRepository>();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing && _db != null)
            {
                _db.Dispose();
            }
        }

        [Fact]
        public void GetDevelopmentDescription_Default_ReturnsResult()
        {
            // Arrange
            _developmentsService.GetDevelopmentDescription().Returns(new DevelopmentDescription());



            var developmentsController = new DevelopmentsController(_developmentsService, _developmentsRepository);

            // Act
            var result = developmentsController.GetDevelopmentDescription();

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetDevelopmentTheme_Default_ReturnsResult()
        {
            // Arrange
            var dbItem = new DbItem("Item", ID.NewID);

            var developmentid = ID.NewID.ToString();
            var propertyid = ID.NewID.ToString();

            var queryString = "developmentid=" + developmentid + "&propertyid=" + propertyid;

            HttpContext.Current = new HttpContext(
                new HttpRequest("", "http://tempuri.org", queryString),
                new HttpResponse(new StringWriter())
            );

            // Create items
            _db.Add(dbItem);
            var dataSourceItem = _db.GetItem(dbItem.ID);

            _developmentsService.GetDevelopmentTheme(dataSourceItem, developmentid, propertyid).Returns(new DevelopmentTheme());

            var developmentsController = new DevelopmentsController(_developmentsService, _developmentsRepository);

            // Act
            var result = developmentsController.GetDevelopmentTheme();

            // Assert
            Assert.NotNull(result);
        }
    }
}
