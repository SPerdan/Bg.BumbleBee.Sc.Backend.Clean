using BG.Feature.Navigation.Controllers;
using BG.Feature.Navigation.Models;
using BG.Feature.Navigation.Services;
using BG.Foundation.ADB2C.Manager;
using BG.Foundation.ADB2C.Models;
using BG.Foundation.EntityFramework.Services;
using NSubstitute;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;
using Xunit;

namespace BG.Feature.Navigation.Tests.ControllersTests
{
    public class DevelopmentSubmenuControllerTests : IDisposable
    {
        private readonly IAdb2CClaimsManager _substituteAdb2CClaimsManager;
        Db _db { get; set; }

        // Will run before each test
        public DevelopmentSubmenuControllerTests()
        {
            _db = new Db();
            _substituteAdb2CClaimsManager = Substitute.For<IAdb2CClaimsManager>();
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
            var userId = ID.NewID.ToString();
           
            // setup substitutes
            var substituteDevelopmentsSubmenuService = Substitute.For<IDevelopmentSubMenuService>();
            substituteDevelopmentsSubmenuService.GetDevelopmentMenuModel(item).Returns(new DevelopmentSubMenuNavigationModel());

            var substituteSavedFavoritesService = Substitute.For<ISavedFavoritesService>();
            var developmentsSubmenuController = new DevelopmentSubmenuController(substituteDevelopmentsSubmenuService, substituteSavedFavoritesService, _substituteAdb2CClaimsManager)
            {
                ControllerContext = SetControllerContext(true)
            };

            var fakeSiteContext = SetFakeSitecoreContext();

            using (new SiteContextSwitcher(fakeSiteContext))
            {
                GetUserIdFromClaim(userId.ToString());

                // Act
                var result = developmentsSubmenuController.GenerateMenu();     

                // Assert
                Assert.NotNull(result);
            }
        }

        private FakeSiteContext SetFakeSitecoreContext()
        {
            return new FakeSiteContext(new StringDictionary
            {
                ["enableWebEdit"] = "true",
                ["database"] = "master",
                ["name"] = "websiteName",
                ["rootPath"] = "/sitecore/content"
            });
        }

        private ControllerContext SetControllerContext(bool isAuthenticated)
        {
            var fakeControllerContext = Substitute.For<ControllerContext>();
            var fakeRequest = Substitute.For<HttpRequestBase>();
            var context = Substitute.For<HttpContextBase>();

            fakeRequest.IsAuthenticated.ReturnsForAnyArgs(isAuthenticated);
            context.Request.Returns(fakeRequest);

            fakeControllerContext.HttpContext.ReturnsForAnyArgs(context);

            return fakeControllerContext;
        }

        private void GetUserIdFromClaim(string userId)
        {
            userId = userId.Replace("{", "").Replace("}", "");
            var claims = new List<Claim>
            {
                new Claim("UserId", userId)
            };

            _substituteAdb2CClaimsManager.GetUserIdFromClaims(claims).ReturnsForAnyArgs(claims.FirstOrDefault()?.Value);
        }

    }
}
