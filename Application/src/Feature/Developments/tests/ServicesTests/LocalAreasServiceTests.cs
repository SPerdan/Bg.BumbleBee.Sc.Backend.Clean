using BG.Feature.Developments.Models.LocalArea;
using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Services;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.Data;
using Sitecore.FakeDb;
using System;
using System.IO;
using System.Web;
using Xunit;

namespace BG.Feature.Developments.Tests.ServicesTests
{
    public class LocalAreasServiceTests : IDisposable
    {
        Db _db { get; set; }

        public LocalAreasServiceTests()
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
        public void GetLocalAreas_Default_ReturnsItem()
        {
            // Arrange
            var dbReferencedItem = new DbItem("Item", ID.NewID);
            var dbReferencedPageId = ID.NewID;
            var dbReferencedPage = new DbItem("Page", dbReferencedPageId);

            _db.Add(dbReferencedItem);
            _db.Add(dbReferencedPage);

            var dbReferencedPageItem = _db.GetItem(dbReferencedPageId);

            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();
            substituteDevelopmentsRepository.GetLocalAreaItems(dbReferencedItem.ID.ToString(), dbReferencedPageItem).Returns(new LocalAreaItem());

            var localAreasService = new LocalAreasService(substituteDevelopmentsRepository);

            // Act
            var result = localAreasService.PopulateLocalAreasResults(dbReferencedItem.ID.ToString(), dbReferencedPage.ID.ToString());

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetLocalAreas_ParametersNotSet_ReturnsNull()
        {
            // Arrange
            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();
            substituteDevelopmentsRepository.GetLocalAreaItems(string.Empty, null).Throws(new Exception());

            var localAreasService = new LocalAreasService(substituteDevelopmentsRepository);

            // Act
            var result = localAreasService.PopulateLocalAreasResults(string.Empty, string.Empty);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetPropertyLocalArea_Default_ReturnsItem()
        {
            // Arrange
            var localAreasService = Substitute.For<ILocalAreasService>();
            var itemId = ID.NewID;
            var dbReferencedItem = new DbItem("Item", itemId);
            _db.Add(dbReferencedItem);
            var item = _db.GetItem(itemId);
            localAreasService.GetPropertyLocalArea().Returns(item);

            // Act
            var result = localAreasService.GetPropertyLocalArea();

            // Assert
            Assert.NotNull(result);
        }
    }
}
