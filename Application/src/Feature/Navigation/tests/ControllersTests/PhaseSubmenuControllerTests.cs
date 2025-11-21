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
    public class PhaseSubmenuControllerTests : IDisposable
    {
        Db _db { get; set; }

        // Will run before each test
        public PhaseSubmenuControllerTests()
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
            var substitutePhaseSubmenuService = Substitute.For<IPhaseSubmenuService>();
            substitutePhaseSubmenuService.GetPhaseMenuModel(item).Returns(new PhaseSubMenuNavigationModel());

            var phaseSubmenuController = new PhaseSubmenuController(substitutePhaseSubmenuService);

            // Act
            var result = phaseSubmenuController.GenerateMenu();

            // Assert
            Assert.NotNull(result);
        }
    }
}
