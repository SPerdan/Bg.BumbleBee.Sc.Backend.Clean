using BG.Feature.Developments.Models;
using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Services;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.Data;
using Sitecore.FakeDb;
using System;
using Xunit;

namespace BG.Feature.Developments.Tests.ServicesTests
{
    public class FindCallShareServiceTests : IDisposable
    {
        private readonly Db _db;

        public FindCallShareServiceTests()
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
            if (disposing && _db != null)
            {
                _db.Dispose();
            }
        }

        [Fact]
        public void PopulateFindCallShare_Default_ReturnsItem()
        {
            // Assert
            var dbDevelopmentItem = new DbItem("Item", ID.NewID);

            _db.Add(dbDevelopmentItem);

            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();
            substituteDevelopmentsRepository.GetFindCallShare(dbDevelopmentItem.ID.ToString()).Returns(new FindCallShare());

            var findCallShareService = new FindCallShareService(substituteDevelopmentsRepository);

            // Act
            var result = findCallShareService.PopulateFindCallShare(dbDevelopmentItem.ID.ToString());

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void PopulateFindCallShare_NotSetDataSource_ReturnsNull()
        {
            // Arrange
            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();
            substituteDevelopmentsRepository.GetFindCallShare(string.Empty).Throws(new Exception());

            var availableUnitsService = new FindCallShareService(substituteDevelopmentsRepository);

            // Act
            var result = availableUnitsService.PopulateFindCallShare(string.Empty);

            // Assert
            Assert.Null(result);
        }
    }
}
