using BG.Feature.MyHome.Controllers;
using BG.Feature.MyHome.Models.SavedSearchesAndSearchHistory;
using BG.Feature.MyHome.Services;
using BG.Feature.MyHome.Tests.Helpers;
using BG.Foundation.ADB2C.Manager;
using BG.Foundation.Common.Services;
using BG.Foundation.JsonResults.Models;
using BG.Foundation.JsonResults.Models.TableConfigurations;
using BG.Foundation.SessionManager.Services;
using BG.Foundation.Utilities.Validators;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.Sites;
using System;
using System.Web;
using System.Web.Mvc;
using Xunit;

namespace BG.Feature.MyHome.Tests.ControllersTests
{
    public class SearchHistoryControllerTests : IDisposable
    {
        private readonly ISearchHistoryService _searchHistoryService;
        private readonly ISessionManagerService _operationStatusService;
        private readonly IAdb2CClaimsManager _adb2CClaimsManager;
        private readonly IAntiForgeryTokenValidator _antiForgeryTokenValidator;
        private readonly IUserProfileService _userProfileService;

        private readonly SearchHistoryController _searchHistoryController;
        private readonly Db _db;

        public SearchHistoryControllerTests()
        {
            _db = new Db();
            _db.Configuration.Settings[Constants.SavedSearchesAndSearchHistory.SearchHistoryType] = "searchhistory";
            _db.Configuration.Settings[Constants.SavedSearchesAndSearchHistory.SavedSearchType] = "savedsearch";

            _searchHistoryService = Substitute.For<ISearchHistoryService>();
            _operationStatusService = Substitute.For<ISessionManagerService>();
            _adb2CClaimsManager = Substitute.For<IAdb2CClaimsManager>();
            _antiForgeryTokenValidator = Substitute.For<IAntiForgeryTokenValidator>();
            _userProfileService = Substitute.For<IUserProfileService>();

            _searchHistoryController = new SearchHistoryController(
                _searchHistoryService,
                _operationStatusService,
                _adb2CClaimsManager,
                _antiForgeryTokenValidator,
                _userProfileService);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposing || _db == null)
            {
                return;
            }
            _db.Dispose();
        }

        [Fact]
        public void GetSearchHistoryFromCookie_SavedSearchType_ReturnsJsonSuccess()
        {
            // arrange
            _searchHistoryService.GetSavedSearches(Arg.Any<string>()).Returns(new TableData<SavedSearchesData>());

            // act
            var siteContext = MyHomeHelper.SetFakeContext();
            MyHomeHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _searchHistoryController.SearchHistory(type: "savedsearch");

                //assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetSearchHistoryFromCookie_NoTypeSent_ReturnsJsonFailure()
        {
            // arrange
            const string failureStatus = "failure";
            const string errorMessage = "Unexpected error getting search data.";

            _db.Configuration.Settings[Constants.SavedSearchesAndSearchHistory.ErrorMsgWhenRetrievingData] = errorMessage;

            // act
            var siteContext = Helpers.MyHomeHelper.SetFakeContext();
            Helpers.MyHomeHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _searchHistoryController.SearchHistory();

                // assert
                Assert.Equal(failureStatus, ((JsonResponseModel<object>)result.Data).Status);
                Assert.Equal(errorMessage, ((JsonResponseModel<object>)result.Data).Message);
            }
        }

        [Fact]
        public void GetSearchHistoryFromCookie_SearchHistoryType_ReturnsJsonFailure()
        {
            // arrange
            const string failureStatus = "failure";
            const string errorMessage = "Unexpected error getting search data.";

            _db.Configuration.Settings[Constants.SavedSearchesAndSearchHistory.ErrorMsgWhenRetrievingData] = errorMessage;

            _searchHistoryService.GetSearchHistory(Arg.Any<string>()).Throws(new Exception());

            // act
            var siteContext = MyHomeHelper.SetFakeContext();
            MyHomeHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _searchHistoryController.SearchHistory(type: "searchhistory");

                // assert
                Assert.Equal(failureStatus, ((JsonResponseModel<object>)result.Data).Status);
                Assert.Equal(errorMessage, ((JsonResponseModel<object>)result.Data).Message);
            }
        }

        [Theory]
        [InlineData("i65W8kxRsjLUUQpOTSxKznBJLElVslIyMjAy0DU00jUwDjE0tzI1tzIx0zOxMDQ3NDLUNjCyMjBQgmkIKMpMBuswNQACJOH8gtSiksqQygKQrGNBYlFJbmpeCVyBU2pKUX5+bjFQEi7mk5+cWJKZnwcSq40FAA==")]
        [InlineData("")]
        public void ClearSearchHistory_Default_ReturnsJsonSuccess(string cookieValue)
        {
            // arrange
            const string successMessage = "operation success";

            var bgCookie = new HttpCookie(Foundation.CookiesManager.Constants.CookieSettings.SearchHistoryCookieName, cookieValue)
            {
                Domain = "/",
                Expires = DateTime.Now.AddDays(2),
                Name = Foundation.CookiesManager.Constants.CookieSettings.SearchHistoryCookieName,
                HttpOnly = true,
                Secure = true
            };

            if (string.IsNullOrWhiteSpace(cookieValue))
            {
                _searchHistoryService.ClearSearchHistoryData(Arg.Any<string>()).Returns(true);
            }

            MyHomeHelper.SetCookieOnRequest(bgCookie);

            _operationStatusService.GetPositiveMessage().Returns(successMessage);

            // act
            var siteContext = Helpers.MyHomeHelper.SetFakeContext();
            Helpers.MyHomeHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _searchHistoryController.ClearSearchHistory(string.Empty);

                // assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void ClearSearchHistory_Default_ReturnsJsonFailure()
        {
            // arrange
            const string failedMessage = "operation failed";
            const string failedStatus = "failure";

            _operationStatusService.GetNegativeMessage().Returns(failedMessage);
            _operationStatusService.GetPositiveMessage().Returns("operation success");
            _searchHistoryService.ClearSearchHistoryData(Arg.Any<string>()).Throws(new Exception());

            // act
            var result = _searchHistoryController.ClearSearchHistory(string.Empty);

            // assert
            Assert.Null(((JsonResponseModel<object>)result.Data).Data);
            Assert.Equal(failedStatus, ((JsonResponseModel<object>)result.Data).Status);
        }

        [Fact]
        public void SearchHistoryResults_Default_ReturnsViewResult()
        {
            // act
            var result = _searchHistoryController.SearchHistoryResults();

            // assert
            Assert.IsType<ViewResult>(result);
        }

        [Fact]
        public void SaveSearch_Default_ReturnsJsonSuccess()
        {
            // arrange
            const string location = "London";
            const string price = "1000000";
            const string propertyType = "All";
            const string bedrooms = "Studio";
            const decimal latitude = -0.56M;
            const decimal longitude = 56.54565M;
            const string boundaryEntityType = "PopulatedPlace";

            _operationStatusService.GetPositiveMessage().Returns("operation success");

            // act
            var result = _searchHistoryController.SaveSearch(location, bedrooms, price, latitude, longitude, boundaryEntityType, propertyType);

            // assert
            Assert.NotNull(result);
        }

        [Fact]
        public void SaveSearch_NULL_PropertyType_ReturnsJsonSuccess()
        {
            // arrange
            const string location = "London";
            const string price = "1000000";
            const string bedrooms = "Studio";
            const decimal latitude = -0.56M;
            const decimal longitude = 56.54565M;
            const string boundaryEntityType = "PopulatedPlace";

            _operationStatusService.GetPositiveMessage().Returns("operation success");

            // act
            var result = _searchHistoryController.SaveSearch(location, bedrooms, price, latitude, longitude, boundaryEntityType, null);

            // assert
            Assert.NotNull(result);
        }

        [Fact]
        public void SaveSearch_Default_ReturnsJsonFailure()
        {
            // arrange
            const string location = "London";
            const string price = "1000000";
            const string propertyType = "All";
            const string bedrooms = "Studio";
            const string failedMessage = "operation failed";
            const decimal latitude = -0.56M;
            const decimal longitude = 56.54565M;
            const string boundaryEntityType = "PopulatedPlace";

            _operationStatusService.GetNegativeMessage().Returns(failedMessage);

            _searchHistoryService.ReplaceValues(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>()).Throws(new Exception());

            // act
            var result = _searchHistoryController.SaveSearch(location, bedrooms, price, latitude, longitude, boundaryEntityType, propertyType);

            // assert
            Assert.NotNull(result);
            Assert.Equal(failedMessage, ((JsonResponseModel<object>)result.Data).Message);
        }

        [Fact]
        public void DeleteSavedSearch_Default_ReturnsJsonSuccess()
        {
            // arrange
            const string successMessage = "operation success";

            _searchHistoryService.DeleteSavedSearch(Arg.Any<string>());

            _operationStatusService.GetPositiveMessage().Returns(successMessage);

            // act
            var result = _searchHistoryController.DeleteSavedSearch(string.Empty);

            // assert
            Assert.NotNull(result);
        }

        [Fact]
        public void DeleteSavedSearch_Default_ReturnsJsonFailure()
        {
            // arrange
            _searchHistoryService.DeleteSavedSearch(Arg.Any<string>());

            _operationStatusService.GetPositiveMessage().Throws(new Exception());

            // act
            var siteContext = MyHomeHelper.SetFakeContext();
            MyHomeHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _searchHistoryController.DeleteSavedSearch(string.Empty);

                // assert
                Assert.NotNull(result);
                Assert.Null(((JsonResponseModel<object>)result.Data).Data);
            }
        }

        [Fact]
        public void ManageAlert_Default_ReturnsJsonSuccess()
        {
            // arrange
            const string successMessage = "operation success";

            _searchHistoryService.ManageAlertById(Arg.Any<string>(), true);

            _operationStatusService.GetPositiveMessage().Returns(successMessage);

            // act
            var result = _searchHistoryController.ManageAlert(new ID().ToString(), true);

            // assert
            Assert.NotNull(result);
        }

        [Fact]
        public void ManageAlert_Default_ReturnsJsonFailure()
        {
            // arrange

            _searchHistoryService.ManageAlertById(Arg.Any<string>(), false);

            _operationStatusService.GetPositiveMessage().Throws(new Exception());

            // act
            var siteContext = MyHomeHelper.SetFakeContext();
            MyHomeHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _searchHistoryController.ManageAlert(new ID().ToString(), false);

                // assert
                Assert.NotNull(result);
                Assert.Null(((JsonResponseModel<object>)result.Data).Data);
            }
        }
    }
}