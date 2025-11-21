using BG.Feature.Developments.Controllers;
using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.DevelopmentsSearchPage;
using BG.Feature.Developments.Services;
using BG.Feature.Developments.Tests.Helpers;
using BG.Foundation.ADB2C.Manager;
using BG.Foundation.ADB2C.Models;
using BG.Foundation.Common.Services;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.EntityFramework.Models;
using BG.Foundation.EntityFramework.Services;
using BG.Foundation.ExternalWebAPI.Models;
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
    public class DevelopmentsSearchPageControllerTests : IDisposable
    {
        private readonly Db _db;
        private readonly IDevelopmentsService _developmentsService;
        private readonly IDevelopmentsSearchPageService _developmentsSearchPageService;
        private readonly ISavedSearchesService _substituteSavedSearchesService;
        private readonly IAdb2CClaimsManager _substituteAdb2CClaimsManager;
        private readonly IDictionaryExtensions _substituteDictionary;
        private readonly IAntiForgeryTokenValidator _substituteAntiForgeryTokenValidator;
        private readonly IUserProfileService _substituteUserProfileService;

        private const string Price = "200000";
        private const string PropertyType = "Studio";
        private const string Bedrooms = "0";
        private const string Location = "Grand Union";
        private const decimal Latitude = 4.32323M;
        private const decimal Longitude = 50.4332434M;
        private const string BoundaryEntityType = "Boundary";
        private const string DevelopmentPageUrl = "/developments/London/Alperton/Grand-Union";
        private const string ReturnUrl = "/saved";
        private const string SignInUrl = "/sign-in";

        public DevelopmentsSearchPageControllerTests()
        {
            _db = new Db();
            _db.Configuration.Settings["Berkeley_SignInPolicyId"] = "B2C_1A_SignIn";
            _developmentsService = Substitute.For<IDevelopmentsService>();

            _developmentsSearchPageService = Substitute.For<IDevelopmentsSearchPageService>();
            _substituteSavedSearchesService = Substitute.For<ISavedSearchesService>();
            _substituteAdb2CClaimsManager = Substitute.For<IAdb2CClaimsManager>();
            _substituteDictionary = Substitute.For<IDictionaryExtensions>();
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
            if (disposing && _db != null)
            {
                _db.Dispose();
            }
        }

        [Fact]
        public void GetDevelopmentsSearchBar_Default_ReturnsValue()
        {
            // Arrange
            _developmentsService.GetDevelopmentsSearchBar().ReturnsForAnyArgs(SetModel());
            var developmentsSearchBarController = new DevelopmentsSearchPageController(_developmentsSearchPageService,
                _developmentsService, _substituteSavedSearchesService, _substituteAdb2CClaimsManager, _substituteDictionary,
                _substituteAntiForgeryTokenValidator, _substituteUserProfileService);

            // Act
            var result = developmentsSearchBarController.GetDevelopmentsSearchBar();

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetDevelopmentsSearchResultsBar_IsUpdateTrue_ReturnsValue()
        {
            // Arrange
            _developmentsService.GetDevelopmentsSearchResultItems().ReturnsForAnyArgs(SetSearchResultModel());

            var tempData = new TempDataDictionary
            {
                ["isUpdate"] = true,
                ["location"] = Location
            };

            var developmentsSearchBarController = new DevelopmentsSearchPageController(_developmentsSearchPageService,
                _developmentsService, _substituteSavedSearchesService, _substituteAdb2CClaimsManager, _substituteDictionary,
                _substituteAntiForgeryTokenValidator, _substituteUserProfileService)
            {
                TempData = tempData
            };

            // Act
            var result = developmentsSearchBarController.GetDevelopmentsSearchResultsPageComponent();

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetDevelopmentsSearchResultsBar_IsUpdateFalse_ReturnsValue()
        {
            // Arrange
            _developmentsService.GetDevelopmentsSearchResultItems().ReturnsForAnyArgs(SetSearchResultModel());

            var tempData = new TempDataDictionary
            {
                ["isUpdate"] = false,
                ["location"] = Location,
                ["price"] = Price,
                ["propertyType"] = PropertyType,
                ["bedrooms"] = Bedrooms
            };

            var developmentsSearchBarController = new DevelopmentsSearchPageController(_developmentsSearchPageService,
                _developmentsService, _substituteSavedSearchesService, _substituteAdb2CClaimsManager, _substituteDictionary,
                _substituteAntiForgeryTokenValidator, _substituteUserProfileService)
            {
                TempData = tempData
            };

            // Act
            var result = developmentsSearchBarController.GetDevelopmentsSearchResultsPageComponent();

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetDevelopmentsSearchResultsBar_UseQueryString_ReturnsValue()
        {
            // Arrange
            _developmentsService.GetDevelopmentsSearchResultItems().ReturnsForAnyArgs(SetSearchResultModel());

            var queryString = "location=" + Location + "&price=" + Price + "&bedrooms=" + Bedrooms + "&propertyType=" + PropertyType;

            HttpContext.Current = new HttpContext(
                new HttpRequest("", "http://tempuri.org", queryString),
                new HttpResponse(new StringWriter())
            );

            var tempData = new TempDataDictionary
            {
                ["isUpdate"] = false,
                ["location"] = Location,
                ["price"] = Price,
                ["propertyType"] = PropertyType,
                ["bedrooms"] = Bedrooms
            };

            var developmentsSearchBarController = new DevelopmentsSearchPageController(_developmentsSearchPageService,
                _developmentsService, _substituteSavedSearchesService, _substituteAdb2CClaimsManager,
                _substituteDictionary, _substituteAntiForgeryTokenValidator, _substituteUserProfileService)
            {
                TempData = tempData
            };

            // Act
            var result = developmentsSearchBarController.GetDevelopmentsSearchResultsPageComponent();

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void DevelopmentsList_EmptyLocation_ReturnsValue()
        {
            var tempData = new TempDataDictionary();

            var developmentsSearchBarController = new DevelopmentsSearchPageController(_developmentsSearchPageService,
                _developmentsService, _substituteSavedSearchesService, _substituteAdb2CClaimsManager,
                _substituteDictionary, _substituteAntiForgeryTokenValidator, _substituteUserProfileService)
            {
                TempData = tempData
            };

            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");
            using (new SiteContextSwitcher(siteContext))
            {
                DevelopmentsHelper.SetSearchReferencedItems(_db,
                    Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.DevelopmentsSearchResultsPage);

                // Act
                var result =
                    developmentsSearchBarController.DevelopmentsList(string.Empty);

                // Assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void DevelopmentsList_Default_ReturnsValue()
        {
            var tempData = new TempDataDictionary();
            var developmentsSearchBarController = new DevelopmentsSearchPageController(_developmentsSearchPageService,
                _developmentsService, _substituteSavedSearchesService, _substituteAdb2CClaimsManager,
                _substituteDictionary, _substituteAntiForgeryTokenValidator, _substituteUserProfileService)
            {
                TempData = tempData
            };

            _developmentsSearchPageService.SearchDevelopmentName(Location).ReturnsForAnyArgs(DevelopmentPageUrl);

            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");
            using (new SiteContextSwitcher(siteContext))
            {
                DevelopmentsHelper.SetSearchReferencedItems(_db,
                    Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.DevelopmentsSearchResultsPage);

                // Act
                var result = developmentsSearchBarController.DevelopmentsList(Location);

                // Assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void DevelopmentsList_EmptyDevelopmentUrl_ReturnsValue()
        {
            var tempData = new TempDataDictionary();
            var developmentsSearchBarController = new DevelopmentsSearchPageController(_developmentsSearchPageService,
                _developmentsService, _substituteSavedSearchesService, _substituteAdb2CClaimsManager,
                _substituteDictionary, _substituteAntiForgeryTokenValidator, _substituteUserProfileService)
            {
                TempData = tempData
            };

            _developmentsSearchPageService.SearchDevelopmentName(Location).ReturnsForAnyArgs(string.Empty);
            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");
            using (new SiteContextSwitcher(siteContext))
            {
                DevelopmentsHelper.SetSearchReferencedItems(_db,
                    Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.DevelopmentsSearchResultsPage);

                // Act
                var result = developmentsSearchBarController.DevelopmentsList(Location);

                // Assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void Developments_Default_ReturnsValue()
        {
            // Arrange
            var query = GetSearchQuery(Price, PropertyType, Bedrooms);
            _developmentsSearchPageService.SearchDevelopmentsSearchPageItems(query).ReturnsForAnyArgs(GetDevelopmentsSearchPageItems());

            var developmentsSearchBarController = new DevelopmentsSearchPageController(_developmentsSearchPageService,
                _developmentsService, _substituteSavedSearchesService, _substituteAdb2CClaimsManager,
                _substituteDictionary, _substituteAntiForgeryTokenValidator, _substituteUserProfileService);

            var siteContext = DevelopmentsHelper.SetFakeContext();
            DevelopmentsHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = developmentsSearchBarController.Developments(Price, PropertyType, Bedrooms);

                // Assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void Developments_Default_ThrowsException()
        {
            // Arrange
            var developmentsSearchBarController = new DevelopmentsSearchPageController(_developmentsSearchPageService,
                _developmentsService, _substituteSavedSearchesService, _substituteAdb2CClaimsManager,
                _substituteDictionary, _substituteAntiForgeryTokenValidator, _substituteUserProfileService);

            var query = GetSearchQuery(Price, PropertyType, Bedrooms);
            _developmentsSearchPageService.SearchDevelopmentsSearchPageItems(query)
                .ThrowsForAnyArgs<Exception>();

            // Act
            var siteContext = DevelopmentsHelper.SetFakeContext();
            DevelopmentsHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = developmentsSearchBarController.Developments(Price, PropertyType, Bedrooms);

                // Assert
                Assert.NotNull(result);
            }
        }

        [Theory]
        [InlineData("wasSaved")]
        [InlineData("wasSavedWithAlert")]
        public void Developments_UserAuthenticated_ReturnsItemConfigurationWithFlags(string testCheck)
        {
            // Arrange
            var userId = ID.NewID.ToString();
            var contactId = ID.NewID.ToString();

            var query = GetSearchQuery(Price, PropertyType, Bedrooms);
            _developmentsSearchPageService.SearchDevelopmentsSearchPageItems(query).ReturnsForAnyArgs(GetDevelopmentsSearchPageItems());


            var developmentsSearchController = new DevelopmentsSearchPageController(_developmentsSearchPageService,
                _developmentsService, _substituteSavedSearchesService, _substituteAdb2CClaimsManager,
                _substituteDictionary, _substituteAntiForgeryTokenValidator, _substituteUserProfileService)
            {
                ControllerContext = SetControllerContext(true)
            };

            var savedSearches = new SavedSearches
            {
                Bedrooms = 2,
                SearchText = Location,
                PropertyType = PropertyType,
                Price = Price,
                Latitude = Latitude,
                Longitude = Longitude,
                BoundaryEntityType = BoundaryEntityType,
                Alerts = testCheck.Equals("wasSavedWithAlert")
            };

            GetUserIdFromClaim(userId);
            GetContactIdFromClaim(contactId);

            _developmentsService.GetDevelopmentsMapPinIcons().ReturnsForAnyArgs(new DevelopmentsConfiguration());

            _substituteSavedSearchesService.IsDataAlreadySaved(new Guid(userId),
                savedSearches.Price, savedSearches.PropertyType,
                savedSearches.Bedrooms.ToString(), savedSearches.SearchText).ReturnsForAnyArgs(true);


            _substituteSavedSearchesService.GetSavedEntryItem(new SavedSearches()).ReturnsForAnyArgs(savedSearches);

            // Act
            var result = developmentsSearchController.Developments(Price, PropertyType, Bedrooms);

            // Assert
            Assert.NotNull(result);
        }

        [Theory]
        [InlineData(Constants.DevelopmentsSaveSearchesSettings.SaveAction, true, true)]
        [InlineData(Constants.DevelopmentsSaveSearchesSettings.SaveAction, true, false)]
        [InlineData(Constants.DevelopmentsSaveSearchesSettings.CreateAlert, false, false)]
        public void SaveSearchAndAlert_Default_ReturnsModelStateValid(string testAction, bool isAlreadySaved, bool returnsEntryData)
        {
            //Arrange
            var userId = ID.NewID.ToString();
            var contactId = ID.NewID.ToString();

            var developmentsSearchController = new DevelopmentsSearchPageController(_developmentsSearchPageService,
                _developmentsService, _substituteSavedSearchesService, _substituteAdb2CClaimsManager,
                _substituteDictionary, _substituteAntiForgeryTokenValidator, _substituteUserProfileService);

            GetUserIdFromClaim(userId);
            GetContactIdFromClaim(contactId);

            developmentsSearchController.ControllerContext = SetControllerContext(true);

            var searchModel = new DevelopmentsSearchBar
            {
                SelectedNoOfBedrooms = Bedrooms,
                SelectedLocation = Location,
                SelectedPropertyType = PropertyType,
                SelectedPrice = Price
            };

            if (isAlreadySaved)
            {
                _substituteSavedSearchesService
                    .IsDataAlreadySaved(Guid.NewGuid(), string.Empty, string.Empty, string.Empty, string.Empty)
                    .ReturnsForAnyArgs(true);

                if (returnsEntryData)
                {
                    var savedSearch = new SavedSearches
                    {
                        Alerts = true
                    };
                    _substituteSavedSearchesService.GetSavedEntryItem(new SavedSearches()).ReturnsForAnyArgs(savedSearch);
                }
            }

            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");
            using (new SiteContextSwitcher(siteContext))
            {
                DevelopmentsHelper.SetSearchReferencedItems(_db,
                    Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterSave);
                //Act
                developmentsSearchController.SaveSearchAndAlert(testAction, searchModel);

                // Assert
                Assert.True(developmentsSearchController.ModelState.IsValid);
                Assert.Equal(searchModel.SelectedLocation, Location);
                Assert.Equal(searchModel.SelectedPrice, Price);
            }
        }

        [Fact]
        public void SaveSearchAndAlert_Default_ReturnsModelStateNotValid()
        {
            //Arrange
            var developmentsSearchController = new DevelopmentsSearchPageController(_developmentsSearchPageService,
                _developmentsService, _substituteSavedSearchesService, _substituteAdb2CClaimsManager,
                _substituteDictionary, _substituteAntiForgeryTokenValidator, _substituteUserProfileService)
            {
                ControllerContext = SetControllerContext(true)
            };

            developmentsSearchController.ModelState.AddModelError("test", "test");

            var searchModel = new DevelopmentsSearchBar();

            var request = new HttpRequest("", "http://tempuri.org", string.Empty)
            {
                Browser = new HttpBrowserCapabilities
                {
                    Capabilities = new Dictionary<string, string> { ["browser"] = "chrome" }
                }
            };

            HttpContext.Current = new HttpContext(
                request,
                new HttpResponse(new StringWriter())
            );

            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");
            using (new SiteContextSwitcher(siteContext))
            {
                DevelopmentsHelper.SetSearchReferencedItems(_db,
                    Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterSave);
                //Act
                developmentsSearchController.SaveSearchAndAlert(Constants.DevelopmentsSaveSearchesSettings.SaveAction, searchModel);

                // Assert
                Assert.False(developmentsSearchController.ModelState.IsValid);
            }
        }

        [Theory]
        [InlineData(Constants.DevelopmentsSaveSearchesSettings.SaveAction)]
        [InlineData(Constants.DevelopmentsSaveSearchesSettings.CreateAlert)]
        public void SaveSearchAndAlertExternalCallback_Default_ReturnsValue(string testAction)
        {
            //Arrange
            var userId = ID.NewID.ToString();
            var contactId = ID.NewID.ToString();

            SetFakeHttpContext();

            const string policyName = "B2C_1A_SignIn";
            var claims = MockPreviousAction(policyName);
            _substituteAdb2CClaimsManager.GetPreviousAction(claims).ReturnsForAnyArgs(policyName);

            var userProfile = MockUserProfile();
            _substituteAdb2CClaimsManager.GetUserProfileFromClaims(claims).ReturnsForAnyArgs(userProfile);

            var developmentsSearchController = new DevelopmentsSearchPageController(_developmentsSearchPageService,
                _developmentsService, _substituteSavedSearchesService, _substituteAdb2CClaimsManager,
                _substituteDictionary, _substituteAntiForgeryTokenValidator, _substituteUserProfileService)
            {
                ControllerContext = SetControllerContext(true)
            };

            GetUserIdFromClaim(userId);
            GetContactIdFromClaim(contactId);

            var searchModel = new DevelopmentsSearchBar
            {
                SelectedNoOfBedrooms = Bedrooms,
                SelectedLocation = Location,
                SelectedPropertyType = PropertyType,
                SelectedPrice = Price,
                Latitude = Latitude,
                Longitude = Longitude,
                BoundaryEntityType = BoundaryEntityType
            };

            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");
            using (new SiteContextSwitcher(siteContext))
            {
                DevelopmentsHelper.SetSearchReferencedItems(_db,
                    Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterSave);

                // Act
                var result = developmentsSearchController.SaveSearchAndAlert(ReturnUrl, SignInUrl, searchModel.SelectedLocation,
                    searchModel.SelectedPrice, searchModel.SelectedPropertyType,
                    searchModel.SelectedNoOfBedrooms, searchModel.Latitude, searchModel.Longitude, searchModel.BoundaryEntityType, testAction);

                // Assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void SaveSearchAndAlert_Default_ReturnsNotAuthenticated()
        {
            //Arrange
            var userId = ID.NewID.ToString();
            var contactId = ID.NewID.ToString();

            var developmentsSearchController = new DevelopmentsSearchPageController(_developmentsSearchPageService,
                _developmentsService, _substituteSavedSearchesService, _substituteAdb2CClaimsManager,
                _substituteDictionary, _substituteAntiForgeryTokenValidator, _substituteUserProfileService);

            GetUserIdFromClaim(userId);
            GetContactIdFromClaim(contactId);

            developmentsSearchController.ControllerContext = SetControllerContext(false);

            var searchModel = new DevelopmentsSearchBar
            {
                SelectedNoOfBedrooms = Bedrooms,
                SelectedLocation = Location,
                SelectedPropertyType = PropertyType,
                SelectedPrice = Price
            };
            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");
            using (new SiteContextSwitcher(siteContext))
            {
                DevelopmentsHelper.SetSearchReferencedItems(_db,
                    Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectToSignIn);

                //Act

                var result = developmentsSearchController.SaveSearchAndAlert(ReturnUrl, SignInUrl, searchModel.SelectedLocation,
                    searchModel.SelectedPrice, searchModel.SelectedPropertyType,
                    searchModel.SelectedNoOfBedrooms, searchModel.Latitude, searchModel.Longitude, searchModel.BoundaryEntityType, Constants.DevelopmentsSaveSearchesSettings.SaveAction);

                // Assert
                Assert.NotNull(result);
            }
        }

        [Theory]
        [InlineData(Constants.DevelopmentsSaveSearchesSettings.SaveAction)]
        [InlineData(Constants.DevelopmentsSaveSearchesSettings.CreateAlert)]
        public void SaveSearchAndAlert_Default_ReturnsCallBackWhenNotAuthenticated(string testAction)
        {
            //Arrange
            var userId = ID.NewID.ToString();
            var contactId = ID.NewID.ToString();
            const string location = "london";
            const string price = "250000";
            const string propertyType = "Flat";
            const string noOfBedrooms = "3";

            var tempData = new TempDataDictionary
            {
                [Constants.SearchResultsParameters.Latitude] = -121.304M,
                [Constants.SearchResultsParameters.Longitude] = 51.25M,
                [Constants.SearchResultsParameters.BoundaryEntityType] = "testEntity"
            };

            var developmentsSearchController = new DevelopmentsSearchPageController(_developmentsSearchPageService,
                _developmentsService, _substituteSavedSearchesService, _substituteAdb2CClaimsManager,
                _substituteDictionary, _substituteAntiForgeryTokenValidator, _substituteUserProfileService)
            {
                TempData = tempData
            };

            GetUserIdFromClaim(userId);
            GetContactIdFromClaim(contactId);

            var searchModel = new DevelopmentsSearchBar
            {
                SelectedNoOfBedrooms = noOfBedrooms,
                SelectedLocation = location,
                SelectedPropertyType = propertyType,
                SelectedPrice = price,
                Latitude = (decimal?)tempData[Constants.SearchResultsParameters.Latitude] ?? decimal.Zero,
                Longitude = (decimal?)tempData[Constants.SearchResultsParameters.Longitude] ?? decimal.Zero,
                BoundaryEntityType = tempData[Constants.SearchResultsParameters.BoundaryEntityType].ToString()
            };

            const string expUrl = "/identity/externallogincallback?returnurl=/search_api/search/savedsearch?url=%2Fabout-us&urlSignIn=%2Fmy-home&searchedLocation=london&selectedPrice=250000&selectedPropertyType=Flat&selectedNoOfBedrooms=3&actOnIt=save";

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

            var request = new HttpRequest("", "http://tempuri.org", string.Empty)
            {
                Browser = new HttpBrowserCapabilities
                {
                    Capabilities = new Dictionary<string, string> { ["browser"] = "chrome" }
                }
            };

            HttpContext.Current = new HttpContext(
                request,
                new HttpResponse(new StringWriter())
            );

            developmentsSearchController.ControllerContext = new ControllerContext(context, new RouteData(), developmentsSearchController);
            developmentsSearchController.Url = Substitute.For<UrlHelper>();
            developmentsSearchController.Url.Action(Arg.Any<string>(), Arg.Any<string>(), new RouteData()).ReturnsForAnyArgs(expUrl);
            developmentsSearchController.ControllerContext.HttpContext.Items["owin.Environment"] = data;

            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");
            using (new SiteContextSwitcher(siteContext))
            {
                DevelopmentsHelper.SetSearchReferencedItems(_db,
                    Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectToSignIn);

                //Act
                developmentsSearchController.SaveSearchAndAlert(testAction, searchModel);

                // Assert
                Assert.NotNull(developmentsSearchController.Url);
            }
        }

        [Fact]
        public void SaveSearchAndAlert_Default_NoAntiForgeryToken()
        {
            var searchModel = new DevelopmentsSearchBar
            {
                SelectedNoOfBedrooms = "3",
                SelectedLocation = "London",
                SelectedPropertyType = "House",
                SelectedPrice = "250000"
            };

            var developmentsSearchController = new DevelopmentsSearchPageController(_developmentsSearchPageService,
                _developmentsService, _substituteSavedSearchesService, _substituteAdb2CClaimsManager,
                _substituteDictionary, _substituteAntiForgeryTokenValidator, _substituteUserProfileService);

            const string expUrl = "/identity/externallogincallback?returnurl=/search_api/search/savedsearch?url=%2Fabout-us&urlSignIn=%2Fmy-home&searchedLocation=london&selectedPrice=250000&selectedPropertyType=Flat&selectedNoOfBedrooms=3&actOnIt=save";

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

            var request = new HttpRequest("", "http://tempuri.org", string.Empty)
            {
                Browser = new HttpBrowserCapabilities
                {
                    Capabilities = new Dictionary<string, string> { ["browser"] = "chrome" }
                }
            };

            HttpContext.Current = new HttpContext(
                request,
                new HttpResponse(new StringWriter())
            );

            developmentsSearchController.ControllerContext = new ControllerContext(context, new RouteData(), developmentsSearchController);
            developmentsSearchController.Url = Substitute.For<UrlHelper>();
            developmentsSearchController.Url.Action(Arg.Any<string>(), Arg.Any<string>(), new RouteData()).ReturnsForAnyArgs(expUrl);
            developmentsSearchController.ControllerContext.HttpContext.Items["owin.Environment"] = data;

            _substituteAntiForgeryTokenValidator.WhenForAnyArgs(x => x.ValidateAntiForgeryToken())
                .Throw<HttpAntiForgeryException>();

            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");
            using (new SiteContextSwitcher(siteContext))
            {
                DevelopmentsHelper.SetSearchReferencedItems(_db,
                    Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectToSignIn);

                //Act
                developmentsSearchController.SaveSearchAndAlert(Constants.DevelopmentsSaveSearchesSettings.SaveAction, searchModel);

                // Assert
                Assert.NotNull(developmentsSearchController.Url);
            }
        }

        [Fact]
        public void SaveSearchAndAlert_Default_UserProfileServiceThrowsException()
        {
            var searchModel = new DevelopmentsSearchBar
            {
                SelectedNoOfBedrooms = "3",
                SelectedLocation = "London",
                SelectedPropertyType = "House",
                SelectedPrice = "250000"
            };

            _substituteUserProfileService.SetUserProfile("signIn_policy", new UserProfile())
                .ThrowsForAnyArgs(new Exception());

            var developmentsSearchController = new DevelopmentsSearchPageController(_developmentsSearchPageService,
                _developmentsService, _substituteSavedSearchesService, _substituteAdb2CClaimsManager,
                _substituteDictionary, _substituteAntiForgeryTokenValidator, _substituteUserProfileService);

            const string expUrl = "/identity/externallogincallback?returnurl=/search_api/search/savedsearch?url=%2Fabout-us&urlSignIn=%2Fmy-home&searchedLocation=london&selectedPrice=250000&selectedPropertyType=Flat&selectedNoOfBedrooms=3&actOnIt=save";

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

            var request = new HttpRequest("", "http://tempuri.org", string.Empty)
            {
                Browser = new HttpBrowserCapabilities
                {
                    Capabilities = new Dictionary<string, string> { ["browser"] = "chrome" }
                }
            };

            HttpContext.Current = new HttpContext(
                request,
                new HttpResponse(new StringWriter())
            );

            developmentsSearchController.ControllerContext = new ControllerContext(context, new RouteData(), developmentsSearchController);
            developmentsSearchController.Url = Substitute.For<UrlHelper>();
            developmentsSearchController.Url.Action(Arg.Any<string>(), Arg.Any<string>(), new RouteData()).ReturnsForAnyArgs(expUrl);
            developmentsSearchController.ControllerContext.HttpContext.Items["owin.Environment"] = data;

            _substituteAntiForgeryTokenValidator.WhenForAnyArgs(x => x.ValidateAntiForgeryToken())
                .Throw<HttpAntiForgeryException>();

            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");
            using (new SiteContextSwitcher(siteContext))
            {
                DevelopmentsHelper.SetSearchReferencedItems(_db,
                    Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectToSignIn);

                //Act
                developmentsSearchController.SaveSearchAndAlert(Constants.DevelopmentsSaveSearchesSettings.SaveAction, searchModel);

                // Assert
                Assert.NotNull(developmentsSearchController.Url);
            }
        }

        private static IDevelopmentsSearchPageQuery GetSearchQuery(string price, string propertyType, string noOfBedrooms)
        {
            return new DevelopmentsSearchPageQuery
            {
                SelectedPrice = price,
                SelectedPropertyType = propertyType,
                SelectedBedroomNo = noOfBedrooms
            };
        }

        private static IEnumerable<DevelopmentsSearchPageItem> GetDevelopmentsSearchPageItems()
        {
            return new List<DevelopmentsSearchPageItem>
            {
                new DevelopmentsSearchPageItem
                {
                    DevelopmentId = new ID(),
                    DevelopmentCoordinates = new DevelopmentCoordinates
                    {
                        Latitude = "51.540784",
                        Longitude = "-0.284455"
                    },
                    DevelopmentNoOfProperties = 4
                },
                new DevelopmentsSearchPageItem
                {
                    DevelopmentId = new ID(),
                    DevelopmentCoordinates = new DevelopmentCoordinates
                    {
                        Latitude = "51.541813",
                        Longitude = "-0.1501096"
                    },
                    DevelopmentNoOfProperties = 3
                }
            };
        }

        private DevelopmentsSearchBar SetModel()
        {
            var dbDataSourceItem = new DbItem("Item", ID.NewID, Templates.DevelopmentsSearchBar.ID);
            _db.Add(dbDataSourceItem);

            var dbFilterFolder = DevelopmentsHelper.SetSearchBarFilters();
            _db.Add(dbFilterFolder);

            var filterFolder = _db.GetItem(dbFilterFolder.ID);

            var model = new DevelopmentsSearchBar
            {
                SearchBarItem = _db.GetItem(dbDataSourceItem.ID),
                Bedrooms = filterFolder.Children.ToList(),
                Prices = filterFolder.Children.ToList()
            };

            return model;
        }

        private DevelopmentsSearchBar SetSearchResultModel()
        {
            var dbDataSourceItem = new DbItem("Item", ID.NewID, Templates.SearchResultsPage.ID);
            _db.Add(dbDataSourceItem);

            var dbFilterFolder = DevelopmentsHelper.SetSearchBarFilters();
            _db.Add(dbFilterFolder);

            var filterFolder = _db.GetItem(dbFilterFolder.ID);

            var model = new DevelopmentsSearchBar
            {
                SearchResultsItem = _db.GetItem(dbDataSourceItem.ID),
                Bedrooms = filterFolder.Children.ToList(),
                Prices = filterFolder.Children.ToList(),
                PropertyTypes = filterFolder.Children.ToList()
            };
            return model;
        }

        private static FakeSiteContext SetFakeContext(string culture, string extraRootPath = "")
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary
            {
                ["rootPath"] = "/sitecore/content" + extraRootPath,
                ["culture"] = culture,
                ["database"] = "master",
                ["name"] = "websiteName"
            });
        }

        private static ControllerContext SetControllerContext(bool isAuthenticated)
        {
            var fakeControllerContext = Substitute.For<ControllerContext>();

            var fakeRequest = Substitute.For<HttpRequestBase>();

            HttpContextBase context = Substitute.For<HttpContextBase>();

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

        private void GetContactIdFromClaim(string contactId)
        {
            contactId = contactId.Replace("{", "").Replace("}", "");
            var claims = new List<Claim>
            {
                new Claim("ContactId", contactId)
            };

            var userProfile = new UserProfile()
            {
                ContactId = contactId
            };

            _substituteAdb2CClaimsManager.GetUserProfileFromClaims(claims).ReturnsForAnyArgs(userProfile);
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

        private static ContactInformation MockDynamicsProfile(UserProfile userProfile)
        {
            return new ContactInformation
            {
                ADB2CID = userProfile.ObjectId,
                Address1 = "test address",
                FirstName = "first name",
                LastName = "last name",
                CurrentUserProfile = userProfile
            };
        }

        private static void SetFakeHttpContext()
        {
            var httpRequest = new HttpRequest("", "http://tempuri.org", "")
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
    }
}
