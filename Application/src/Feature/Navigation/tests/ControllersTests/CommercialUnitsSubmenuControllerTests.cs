using BG.Feature.Navigation.Controllers;
using BG.Feature.Navigation.Models;
using BG.Feature.Navigation.Services;
using NSubstitute;
using Sitecore.Data;
using Sitecore.FakeDb;
using System;
using Xunit;

namespace BG.Feature.Navigation.Tests.ControllersTests
{
    public class CommercialUnitsSubmenuControllerTests : IDisposable
    {
        Db _db { get; set; }

        // Will run before each test
        public CommercialUnitsSubmenuControllerTests()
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
            // clean up code
            _db.Dispose();
        }

        [Fact]
        public void GenerateMenu_Default_ResponseNotNull()
        {
            //Arrange
            var dbItem = new DbItem("Item", ID.NewID);
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            // setup substitutes
            var substituteCommercialUnitsSubmenuService = Substitute.For<ICommercialUnitsSubmenuService>();
            substituteCommercialUnitsSubmenuService.GetSubmenu(item).Returns(new CommercialUnitsSubmenuModel());

            var commercialUnitsSubmenuController = new CommercialUnitsSubmenuController(substituteCommercialUnitsSubmenuService);

            // Act
            var result = commercialUnitsSubmenuController.GenerateMenu();

            // Assert
            Assert.NotNull(result);
        }
    }
}
