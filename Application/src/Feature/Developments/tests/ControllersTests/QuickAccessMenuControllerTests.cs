using BG.Feature.Developments.Controllers;
using BG.Feature.Developments.Models;
using BG.Feature.Developments.Services;
using BG.Foundation.ADB2C.Manager;
using BG.Foundation.ADB2C.Models;
using BG.Foundation.Common.Services;
using BG.Foundation.EntityFramework.Services;
using BG.Foundation.Utilities.Validators;
using Microsoft.Owin;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.SessionState;
using Xunit;

namespace BG.Feature.Developments.Tests.ControllersTests
{
    public class QuickAccessMenuControllerTests : IDisposable
    {
        private readonly IQuickAccessMenuService _substituteQuickAccessMenuService;
        private readonly ISavedFavoritesService _substituteQuickMenuActionsService;
        private readonly IAdb2CClaimsManager _substituteAdb2CClaimsManager;
        private readonly IDevelopmentsService _developmentsService;
        private readonly IAntiForgeryTokenValidator _substituteAntiForgeryTokenValidator;
        private readonly IUserProfileService _substituteUserProfileService;
        private readonly Db _db;

        public QuickAccessMenuControllerTests()
        {
            _db = new Db();
            _db.Configuration.Settings["Berkeley_SignInPolicyId"] = "B2C_1A_SignIn";
            _substituteQuickAccessMenuService = Substitute.For<IQuickAccessMenuService>();
            _substituteQuickMenuActionsService = Substitute.For<ISavedFavoritesService>();
            _substituteAdb2CClaimsManager = Substitute.For<IAdb2CClaimsManager>();
            _developmentsService = Substitute.For<IDevelopmentsService>();
            _substituteAntiForgeryTokenValidator = Substitute.For<IAntiForgeryTokenValidator>();
            _substituteUserProfileService = Substitute.For<IUserProfileService>();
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
        public void QuickAccessMenu_Default_ResponseNotNull()
        {
            //Arrange
            var userId = ID.NewID.ToString();
            var developmentId = ID.NewID.ToString();
            var propertyId = ID.NewID.ToString();

            SetFakeHttpContext(propertyId);
            var quickAccessMenuController = new QuickAccessMenuController(_substituteQuickAccessMenuService,
                _substituteQuickMenuActionsService, _substituteAdb2CClaimsManager, _developmentsService, 
                _substituteAntiForgeryTokenValidator, _substituteUserProfileService)
            {
                ControllerContext = SetControllerContext(true)
            };

            var quickAccessMenuModel = new QuickAccessMenu
            {
                DevelopmentId = developmentId
            };

            _substituteQuickAccessMenuService.GetDevelopmentsCurrentData(propertyId).Returns(quickAccessMenuModel);

            var fakeSiteContext = SetFakeSitecoreContext();

            using (new SiteContextSwitcher(fakeSiteContext))
            {
                Sitecore.Context.Site.SetDisplayMode(DisplayMode.Normal, DisplayModeDuration.Remember);
                Assert.True(!Sitecore.Context.PageMode.IsExperienceEditor);

                GetUserIdFromClaim(userId);

                _substituteQuickMenuActionsService
                    .IsDataAlreadySaved(new Guid(userId), quickAccessMenuModel.DevelopmentId, "", "").ReturnsForAnyArgs(true);

                var result = quickAccessMenuController.QuickAccessMenu();

                //Act
                Assert.NotNull(result);
            }
        }

        [Theory]
        [InlineData(Constants.QuickMenuSaveSettings.SaveAction)]
        [InlineData(Constants.QuickMenuSaveSettings.RemoveAction)]
        public void QuickAccessMenu_Default_ReturnsModelStateValid(string testAction)
        {
            //Arrange
            var userId = ID.NewID.ToString();
            var developmentId = ID.NewID.ToString();
            var phaseId = ID.NewID.ToString();
            var propertyId = ID.NewID.ToString();

            var quickAccessMenuController = new QuickAccessMenuController(_substituteQuickAccessMenuService,
                _substituteQuickMenuActionsService, _substituteAdb2CClaimsManager, _developmentsService,
                _substituteAntiForgeryTokenValidator, _substituteUserProfileService);

            var quickAccessMenuModel = new QuickAccessMenu();

            GetUserIdFromClaim(userId);

            quickAccessMenuController.ControllerContext = SetControllerContext(true);

            quickAccessMenuModel.DevelopmentId = developmentId;
            quickAccessMenuModel.PhaseId = phaseId;
            quickAccessMenuModel.PropertyId = propertyId;
            quickAccessMenuModel.SavedFavoritesUrl = "/saved";
            quickAccessMenuModel.SignInUrl = "/";

            quickAccessMenuController.SaveOrRemove(quickAccessMenuModel, testAction);

            Assert.True(quickAccessMenuController.ModelState.IsValid);
            Assert.Equal(quickAccessMenuModel.DevelopmentId, developmentId);
            Assert.Equal(quickAccessMenuModel.PhaseId, phaseId);
            Assert.Equal(quickAccessMenuModel.PropertyId, propertyId);
        }

        [Fact]
        public void QuickAccessMenu_Default_ReturnsModelStateNotValid()
        {
            //Arrange
            var userId = ID.NewID.ToString();

            var quickAccessMenuController = new QuickAccessMenuController(_substituteQuickAccessMenuService,
                _substituteQuickMenuActionsService, _substituteAdb2CClaimsManager, _developmentsService,
                _substituteAntiForgeryTokenValidator, _substituteUserProfileService);

            var quickAccessMenuModel = new QuickAccessMenu();

            GetUserIdFromClaim(userId);

            quickAccessMenuController.ControllerContext = SetControllerContext(true);
            quickAccessMenuController.ModelState.AddModelError("test", "test");

            quickAccessMenuController.SaveOrRemove(quickAccessMenuModel, Constants.QuickMenuSaveSettings.SaveAction);

            Assert.False(quickAccessMenuController.ModelState.IsValid);
        }

        [Fact]
        public void QuickAccessMenu_Default_ReturnsCallBackWhenNotAuthenticated()
        {
            //Arrange
            var userId = ID.NewID.ToString();
            const string phaseId = "bbc010c8-30a9-e911-a829-000d3a0b4380";

            var quickAccessMenuModel = new QuickAccessMenu
            {
                DevelopmentId = ID.NewID.ToString(),
                PhaseId = phaseId,
                PropertyId = ID.NewID.ToString(),
                SavedFavoritesUrl = "/saved",
                SignInUrl = "/my-home"
            };

            var quickAccessMenuController = new QuickAccessMenuController(_substituteQuickAccessMenuService,
                _substituteQuickMenuActionsService, _substituteAdb2CClaimsManager, _developmentsService,
                _substituteAntiForgeryTokenValidator, _substituteUserProfileService);

            GetUserIdFromClaim(userId);

            const string expUrl = "/identity/externallogincallback?returnurl=/savedfavoritescallback?id=bbc010c8-30a9-e911-a829-000d3a0b4380&url=%2Fsaved&isDevelopment=False&isPhase=True&isProperty=False&urlSignIn=%2Fmy-home";
            var owinContext = Substitute.For<IOwinContext>();

            var fakeControllerContext = Substitute.For<ControllerContext>();
            var fakeRequest = Substitute.For<HttpRequestBase>();
            var context = Substitute.For<HttpContextBase>();

            var data = new Dictionary<string, object>
            {
                {"server.LocalIpAddress", "127.0.0.1"},
                {"server.RemoteIpAddress",  "127.0.0.1"},
                {"server.IsLocal", true }
            };
            context.Items["owin.Environment"] = data;

            owinContext.Environment.ReturnsForAnyArgs(data);

            context.GetOwinContext().ReturnsForAnyArgs(owinContext);

            fakeRequest.IsAuthenticated.ReturnsForAnyArgs(false);
            context.Request.Returns(fakeRequest);

            fakeControllerContext.HttpContext.ReturnsForAnyArgs(context);

            quickAccessMenuController.ControllerContext = new ControllerContext(context, new RouteData(), quickAccessMenuController);
            quickAccessMenuController.Url = Substitute.For<UrlHelper>();
            quickAccessMenuController.Url.Action(Arg.Any<string>(), Arg.Any<string>(), new RouteData()).ReturnsForAnyArgs(expUrl);
            quickAccessMenuController.ControllerContext.HttpContext.Items["owin.Environment"] = data;

            //Act
            quickAccessMenuController.SaveOrRemove(quickAccessMenuModel, Constants.QuickMenuSaveSettings.SaveAction);

            // Assert
            Assert.NotNull(quickAccessMenuController.Url);
        }

        [Fact]
        public void QuickAccessMenu_IsNotDevelopmentPageType_ReturnsSignInUrl()
        {
            //Arrange
            var userId = ID.NewID.ToString();
            const string urlSignIn = "/sign-in";
            var quickAccessMenuController = new QuickAccessMenuController(_substituteQuickAccessMenuService,
                _substituteQuickMenuActionsService, _substituteAdb2CClaimsManager, _developmentsService,
                _substituteAntiForgeryTokenValidator, _substituteUserProfileService);

            var quickAccessMenuModel = new QuickAccessMenu();

            GetUserIdFromClaim(userId);

            quickAccessMenuController.ControllerContext = SetControllerContext(true);

            quickAccessMenuModel.DevelopmentId = " ";
            quickAccessMenuModel.PhaseId = " ";
            quickAccessMenuModel.PropertyId = " ";
            quickAccessMenuModel.SavedFavoritesUrl = "/saved";
            quickAccessMenuModel.SignInUrl = urlSignIn;

            quickAccessMenuController.SaveOrRemove(quickAccessMenuModel, Constants.QuickMenuSaveSettings.SaveAction);

            Assert.Equal(urlSignIn, quickAccessMenuModel.SignInUrl);
        }

        [Fact]
        public void SaveOrRemove_Default_NoAntiForgeryToken()
        {
            //Arrange
            var userId = ID.NewID.ToString();
            const string phaseId = "bbc010c8-30a9-e911-a829-000d3a0b4380";
            const string urlSignIn = "/sign-in";
            var quickAccessMenuController = new QuickAccessMenuController(_substituteQuickAccessMenuService,
                _substituteQuickMenuActionsService, _substituteAdb2CClaimsManager, _developmentsService,
                _substituteAntiForgeryTokenValidator, _substituteUserProfileService);

            var quickAccessMenuModel = new QuickAccessMenu
            {
                DevelopmentId = ID.NewID.ToString(),
                PhaseId = phaseId,
                PropertyId = ID.NewID.ToString(),
                SavedFavoritesUrl = "/saved",
                SignInUrl = urlSignIn
            };

            GetUserIdFromClaim(userId);

            const string expUrl = "/identity/externallogincallback?returnurl=/savedfavoritescallback?id=bbc010c8-30a9-e911-a829-000d3a0b4380&url=%2Fsaved&isDevelopment=False&isPhase=True&isProperty=False&urlSignIn=%2Fmy-home";
            var owinContext = Substitute.For<IOwinContext>();

            var fakeControllerContext = Substitute.For<ControllerContext>();
            var fakeRequest = Substitute.For<HttpRequestBase>();
            var context = Substitute.For<HttpContextBase>();

            var data = new Dictionary<string, object>
            {
                {"server.LocalIpAddress", "127.0.0.1"},
                {"server.RemoteIpAddress",  "127.0.0.1"},
                {"server.IsLocal", true }
            };
            context.Items["owin.Environment"] = data;

            owinContext.Environment.ReturnsForAnyArgs(data);

            context.GetOwinContext().ReturnsForAnyArgs(owinContext);

            fakeRequest.IsAuthenticated.ReturnsForAnyArgs(false);
            context.Request.Returns(fakeRequest);

            fakeControllerContext.HttpContext.ReturnsForAnyArgs(context);

            quickAccessMenuController.ControllerContext = new ControllerContext(context, new RouteData(), quickAccessMenuController);
            quickAccessMenuController.Url = Substitute.For<UrlHelper>();
            quickAccessMenuController.Url.Action(Arg.Any<string>(), Arg.Any<string>(), new RouteData()).ReturnsForAnyArgs(expUrl);
            quickAccessMenuController.ControllerContext.HttpContext.Items["owin.Environment"] = data;

            _substituteAntiForgeryTokenValidator.WhenForAnyArgs(x => x.ValidateAntiForgeryToken())
                .Throw<HttpAntiForgeryException>();

            quickAccessMenuController.SaveOrRemove(quickAccessMenuModel, Constants.QuickMenuSaveSettings.SaveAction);

            Assert.Equal(urlSignIn, quickAccessMenuModel.SignInUrl);
        }

        [Fact]
        public void ExternalCallback_Default_ReturnsValue()
        {
            var quickAccessMenuController = new QuickAccessMenuController(_substituteQuickAccessMenuService,
                _substituteQuickMenuActionsService, _substituteAdb2CClaimsManager, _developmentsService,
                _substituteAntiForgeryTokenValidator, _substituteUserProfileService);

            const string returnUrl = "/saved";
            var developmentId = ID.NewID;
            var userId = ID.NewID;
            quickAccessMenuController.ControllerContext = SetControllerContext(true);

            GetUserIdFromClaim(userId.ToString());

            // Act
            var result =
                quickAccessMenuController.SavedFavoritesCallback(returnUrl, developmentId.ToString(),
                    "true", "true", "true", "");

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void ExternalCallback_Default_UserProfileServiceThrowsException()
        {
            _substituteUserProfileService.SetUserProfile("signIn_policy", new UserProfile())
                .ThrowsForAnyArgs(new Exception());
            var quickAccessMenuController = new QuickAccessMenuController(_substituteQuickAccessMenuService,
                _substituteQuickMenuActionsService, _substituteAdb2CClaimsManager, _developmentsService,
                _substituteAntiForgeryTokenValidator, _substituteUserProfileService);

            const string policyName = "B2C_1A_SignIn";
            var claims = MockPreviousAction(policyName);
            var userProfile = MockUserProfile();
            _substituteAdb2CClaimsManager.GetUserProfileFromClaims(claims).ReturnsForAnyArgs(userProfile);

            const string returnUrl = "/saved";
            var developmentId = ID.NewID;
            var userId = ID.NewID;
            quickAccessMenuController.ControllerContext = SetControllerContext(true);

            GetUserIdFromClaim(userId.ToString());

            SetReferencedItems(Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterSignIn);

            var fakeSiteContext = SetFakeSitecoreContext();
            using (new SiteContextSwitcher(fakeSiteContext))
            {
                // Act
                var result =
                    quickAccessMenuController.SavedFavoritesCallback(returnUrl, developmentId.ToString(),
                        "true", "true", "true", "");

                // Assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void ExternalCallback_NoHttpContext_ReturnsValue()
        {
            SetFakeHttpContext();
            const string policyName = "B2C_1A_SignIn";
            var claims = MockPreviousAction(policyName);
            _substituteAdb2CClaimsManager.GetPreviousAction(claims).ReturnsForAnyArgs(policyName);

            var userProfile = MockUserProfile();
            _substituteAdb2CClaimsManager.GetUserProfileFromClaims(claims).ReturnsForAnyArgs(userProfile);
            
            HttpContext.Current = new HttpContext(
                new HttpRequest("", "http://tempuri.org", ""),
                new HttpResponse(new StringWriter())
            );

            var quickAccessMenuController = new QuickAccessMenuController(_substituteQuickAccessMenuService,
                _substituteQuickMenuActionsService, _substituteAdb2CClaimsManager, _developmentsService,
                _substituteAntiForgeryTokenValidator, _substituteUserProfileService);

            const string returnUrl = "/saved";
            var developmentId = ID.NewID;
            var userId = ID.NewID;
            quickAccessMenuController.ControllerContext = SetControllerContext(true);

            GetUserIdFromClaim(userId.ToString());

            // Act
            var result =
                quickAccessMenuController.SavedFavoritesCallback(returnUrl, developmentId.ToString(),
                    "true", "true", "true", "");

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void ExternalCallback_Default_ReturnsValueWhenUserNotLoggedIn()
        {
            // Arrange
            var quickAccessMenuController = new QuickAccessMenuController(_substituteQuickAccessMenuService,
                _substituteQuickMenuActionsService, _substituteAdb2CClaimsManager, _developmentsService,
                _substituteAntiForgeryTokenValidator, _substituteUserProfileService);

            const string returnUrl = "/saved";
            const string signInUrl = "/my-home";
            var developmentId = ID.NewID;

            quickAccessMenuController.ControllerContext = SetControllerContext(false);

            // Act
            var result =
                quickAccessMenuController.SavedFavoritesCallback(returnUrl, developmentId.ToString(),
                    "true", "false", "false", signInUrl);

            // Assert
            Assert.NotNull(result);
        }

        private static FakeSiteContext SetFakeSitecoreContext()
        {
            return new FakeSiteContext(new StringDictionary
            {
                ["enableWebEdit"] = "true",
                ["database"] = "master",
                ["name"] = "websiteName",
                ["rootPath"] = "/sitecore/content"
            });
        }

        private static ControllerContext SetControllerContext(bool isAuthenticated)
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

        private static List<Claim> MockPreviousAction(string policyName)
        {
            return new List<Claim>
            {
                new Claim(Foundation.ADB2C.Constants.Adb2CClaims.PolicyName, policyName)
            };
        }

        private static UserProfile MockUserProfile()
        {
            var contactId = ID.NewID.ToString();
            var objectId = ID.NewID.ToString();
            return new UserProfile
            {
                ContactId = contactId,
                Email = "a@a.com",
                IsNewUser = false,
                ObjectId = objectId
            };
        }

        private static void SetFakeHttpContext(string propertyId = "")
        {
            var queryString = "propertyid=" + propertyId;
            var httpRequest = new HttpRequest("", "http://tempuri.org", queryString)
            {
                Browser = new HttpBrowserCapabilities
                {
                    Capabilities = new Dictionary<string, string> { ["browser"] = "chrome" }
                }
            };
            var httpResponse = new HttpResponse(new StringWriter());

            var fakeContext = new HttpContext(httpRequest, httpResponse);
            var sessionContainer =
                new HttpSessionStateContainer("id",
                    new SessionStateItemCollection(),
                    new HttpStaticObjectsCollection(),
                    10,
                    true,
                    HttpCookieMode.AutoDetect,
                    SessionStateMode.InProc,
                    false);
            fakeContext.Items["AspSession"] =
                typeof(HttpSessionState)
                    .GetConstructor(
                        BindingFlags.NonPublic | BindingFlags.Instance,
                        null,
                        CallingConventions.Standard,
                        new[] { typeof(HttpSessionStateContainer) },
                        null)
                    ?.Invoke(new object[] { sessionContainer });

            HttpContext.Current = fakeContext;
        }

        private void SetReferencedItems(ID fieldId)
        {
            var referencedId = ID.NewID;

            var dbItem = new DbItem("BGTenant", new ID())
            {
                new DbItem("GroupWebsite", new ID())
                {
                    new DbField("RedirectUrl",fieldId)
                    {
                        Value = referencedId.ToString()
                    },
                    new DbItem("Home",new ID())
                    {
                        new DbItem("TargetPage", referencedId, ID.NewID)
                    }
                }
            };
            _db.Add(dbItem);
        }
    }
}
