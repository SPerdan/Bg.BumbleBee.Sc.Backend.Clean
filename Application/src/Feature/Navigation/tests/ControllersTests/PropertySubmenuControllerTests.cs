using BG.Feature.Navigation.Controllers;
using BG.Feature.Navigation.Models;
using BG.Feature.Navigation.Services;
using BG.Feature.Navigation.Tests.Helpers;
using BG.Foundation.ADB2C.Manager;
using BG.Foundation.EntityFramework.Services;
using NSubstitute;
using Sitecore.Data;
using Sitecore.FakeDb;
using System;
using Xunit;

namespace BG.Feature.Navigation.Tests.ControllersTests
{
    public class PropertySubmenuControllerTests : IDisposable
    {
        Db _db { get; set; }

        // Will run before each test
        public PropertySubmenuControllerTests()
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
            var itemShortId = item.ID.ToShortID().ToString();

            NavigationHelper.SetQueryStringOnFakeRequest(itemShortId);

            // setup substitutes
            var substitutePropertySubmenuService = Substitute.For<IPropertySubMenuService>();
            var substituteSavedFavoritesService = Substitute.For<ISavedFavoritesService>();
            var substituteAdb2CClaimsManager = Substitute.For<IAdb2CClaimsManager>();
            var substituteDevelopmentSubMenuService = Substitute.For<IDevelopmentSubMenuService>();

            substitutePropertySubmenuService.GetPropertyMenuModel(itemShortId, ID.NewID).Returns(new PropertySubMenuNavigationModel());

            var propertySubmenuController = new PropertySubmenuController(substitutePropertySubmenuService, substituteSavedFavoritesService, substituteAdb2CClaimsManager, substituteDevelopmentSubMenuService);

            // Act
            var result = propertySubmenuController.GenerateMenu();

            // Assert
            Assert.NotNull(result);
        }
    }
}
