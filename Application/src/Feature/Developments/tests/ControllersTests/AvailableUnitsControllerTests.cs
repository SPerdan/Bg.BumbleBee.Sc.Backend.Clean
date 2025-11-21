using BG.Feature.Developments.Controllers;
using BG.Feature.Developments.Models.AvailableUnits;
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
    public class AvailableUnitsControllerTests : IDisposable
    {
        private readonly Db _db;

        public AvailableUnitsControllerTests()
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
        public void AvailableUnits_Default_Results()
        {
            // Arrange
            var dbReferencedItem = new DbItem("Item", ID.NewID);

            _db.Add(dbReferencedItem);

            var substituteAvailableUnitsService = Substitute.For<IAvailableUnitsService>();

            substituteAvailableUnitsService.AvailableUnitsTableData(10, dbReferencedItem.ID.ToString()).Returns(new AvailableUnitsTableData());

            var availableUnitsController = new AvailableUnitsController(substituteAvailableUnitsService);

            // Act
            var result = availableUnitsController.AvailableUnits(10, dbReferencedItem.ID.ToString());

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void AvailableUnits_Default_FailJsonResponse()
        {
            // Arrange 
            var substituteAvailableUnitsService = Substitute.For<IAvailableUnitsService>();

            substituteAvailableUnitsService.AvailableUnitsTableData(10, string.Empty).Throws(new Exception());

            var availableUnitsController = new AvailableUnitsController(substituteAvailableUnitsService);

            // Act
            var siteContext = DevelopmentsHelper.SetFakeContext();
            DevelopmentsHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = availableUnitsController.AvailableUnits(10, string.Empty);

                // Assert
                Assert.NotNull(result);
            }
        }
    }
}
