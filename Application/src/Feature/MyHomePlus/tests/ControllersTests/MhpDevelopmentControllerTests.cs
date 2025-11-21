using BG.Feature.MyHomePlus.Controllers;
using BG.Feature.MyHomePlus.Models.Developments;
using BG.Feature.MyHomePlus.Services;
using BG.Foundation.BumbleBeeScSettings.Models.Development;
using NSubstitute;
using Sitecore.Data;
using Sitecore.FakeDb;
using System;
using Xunit;

namespace BG.Feature.MyHomePlus.Tests.ControllersTests
{
    public class MhpDevelopmentControllerTests : IDisposable
    {

        private readonly Db _db;
        private readonly IMhpDevelopmentsService _substituteMhpDevelopmentService;

        public MhpDevelopmentControllerTests()
        {
            _db = new Db();
            _substituteMhpDevelopmentService = Substitute.For<IMhpDevelopmentsService>();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposing || _db == null)
            {
                return;
            }
            _db.Dispose();
        }


        [Fact]
        public void GetDevelopmentLogo_Default_ReturnsResult()
        {
            // Arrange
            var dbItem = new DbItem("DevelopmentLogo", ID.NewID);
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);
            _substituteMhpDevelopmentService.GetLogo(item, Foundation.BaseTemplates.Templates.DevelopmentLogo.Fields.DevelopmentLogo).Returns(new DevelopmentLogo());

            var mhpDevelopmentsController = new MhpDevelopmentController(_substituteMhpDevelopmentService);

            // Act
            var result = mhpDevelopmentsController.GetDevelopmentLogo();

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetMobileDevelopmentLogo_Default_ReturnsResult()
        {
            // Arrange
            var dbItem = new DbItem("DevelopmentLogo", ID.NewID);
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);
            _substituteMhpDevelopmentService.GetLogo(item, Foundation.BaseTemplates.Templates.MobileDevelopmentLogo.Fields.MobileDevelopmentLogo).Returns(new DevelopmentLogo());

            var mhpDevelopmentsController = new MhpDevelopmentController(_substituteMhpDevelopmentService);

            // Act
            var result = mhpDevelopmentsController.GetMobileLogo();

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetHero_Default_ReturnsResult()
        {
            //Arrange
            var mhpDevelopmentsController = new MhpDevelopmentController(_substituteMhpDevelopmentService);

            // Act
            var result = mhpDevelopmentsController.GetHero();

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetDevelopmentTheme_Default_ReturnsResult()
        {


            // Arrange
            var dbItem = new DbItem("DevelopmentTheme", ID.NewID);
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);
            _substituteMhpDevelopmentService.GetDevelopmentTheme(item).Returns(new DevelopmentTheme());

            var mhpDevelopmentsController = new MhpDevelopmentController(_substituteMhpDevelopmentService);

            // Act
            var result = mhpDevelopmentsController.GetDevelopmentTheme();

            // Assert
            Assert.NotNull(result);
        }
    }
}
