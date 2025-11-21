using BG.Feature.Developments.Controllers;
using BG.Feature.Developments.Models.LocalArea;
using BG.Feature.Developments.Services;
using BG.Feature.Developments.Tests.Helpers;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.Sites;
using System;
using Xunit;

namespace BG.Feature.Developments.Tests.ControllersTests
{
    public class LocalAreasControllerTests : IDisposable
    {
        Db _db { get; set; }

        public LocalAreasControllerTests()
        {
            _db = new Db();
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
        public void LocalUnits_Default_Results()
        {
            // Arrange
            var dbReferencedItem = new DbItem("Item", ID.NewID);
            var dbReferencedPage = new DbItem("Page", ID.NewID);

            _db.Add(dbReferencedItem);
            _db.Add(dbReferencedPage);

            var substituteLocalAreasService = Substitute.For<ILocalAreasService>();

            substituteLocalAreasService.PopulateLocalAreasResults(dbReferencedItem.ID.ToString(), dbReferencedPage.ID.ToString()).Returns(new LocalAreaItem());

            var localAreasController = new LocalAreasController(substituteLocalAreasService);

            // Act
            var result = localAreasController.LocalAreas(dbReferencedItem.ID.ToString(), dbReferencedPage.ID.ToString());

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void LocalUnits_Default_ErrorResponse()
        {
            // Arrange
            var substituteLocalAreasService = Substitute.For<ILocalAreasService>();

            substituteLocalAreasService.PopulateLocalAreasResults(string.Empty, string.Empty, null).Throws(new Exception());

            var localAreasController = new LocalAreasController(substituteLocalAreasService);

            // Act
            var siteContext = DevelopmentsHelper.SetFakeContext();
            DevelopmentsHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = localAreasController.LocalAreas(string.Empty, string.Empty);

                // Assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void propertyLocalArea_Default_Results()
        {
            // Arrange
            var id = ID.NewID;
            var dbPropertyLocalAreaItem = new DbItem("Item", id);
            _db.Add(dbPropertyLocalAreaItem);

            var item = _db.GetItem(id);

            var substituteLocalAreasService = Substitute.For<ILocalAreasService>();

            substituteLocalAreasService.GetPropertyLocalArea().Returns(item);

            var localAreasController = new LocalAreasController(substituteLocalAreasService);

            // Act
            var result = localAreasController.GetPropertyLocalArea();

            // Assert
            Assert.NotNull(result);
        }
    }
}
