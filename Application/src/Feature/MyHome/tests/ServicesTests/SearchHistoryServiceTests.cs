using BG.Feature.MyHome.Services;
using BG.Feature.MyHome.Tests.Helpers;
using BG.Foundation.ADB2C.Manager;
using BG.Foundation.BumbleBeeScSettings.Models.SearchHistory;
using BG.Foundation.BumbleBeeScSettings.Services;
using BG.Foundation.CookiesManager.Services;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.EntityFramework.Models;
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
using Xunit;

namespace BG.Feature.MyHome.Tests.ServicesTests
{
    public class SearchHistoryServiceTests : IDisposable
    {
        private readonly ICookiesService _cookieService;
        private readonly IBaseSearchHistoryService _baseSearchHistoryService;
        private readonly IDictionaryExtensions _dictionaryExtensions;
        private readonly ISavedSearchesService _savedSearchesService;
        private readonly IAdb2CClaimsManager _adb2CClaimsManager;

        private readonly SearchHistoryService _searchHistoryService;

        private readonly IDictionary<string, string> _tableHeading;

        private readonly Db _db;

        public SearchHistoryServiceTests()
        {
            _db = new Db();
            _db.Configuration.Settings[Foundation.BumbleBeeScSettings.Constants.Separators.Underscore] = "_";
            _db.Configuration.Settings[Constants.SavedSearchesAndSearchHistory.SearchHistoryType] = "searchhistory";
            _db.Configuration.Settings[Constants.SavedSearchesAndSearchHistory.SavedSearchType] = "savedsearches";


            _cookieService = Substitute.For<ICookiesService>();
            _baseSearchHistoryService = Substitute.For<IBaseSearchHistoryService>();
            _dictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            _savedSearchesService = Substitute.For<ISavedSearchesService>();
            _adb2CClaimsManager = Substitute.For<IAdb2CClaimsManager>();

            _searchHistoryService = new SearchHistoryService(_cookieService, _baseSearchHistoryService, _dictionaryExtensions,
                _savedSearchesService, _adb2CClaimsManager);

            _tableHeading = new Dictionary<string, string> {
                { "search_price", "Price" },
                { "search_bedrooms", "bedroom(s)" },
                { "search_property_type", "Property Type" },
                { "search_location", "Location" }
            };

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
        public void GetSearchHistory_Default_ReturnsData()
        {
            //arrange
            const string searchHistoryTableHeaderPath = "/TableColumnsName/SavedSearchesAndSearchHistory/SearchHistory";
            _db.Configuration.Settings[Constants.SavedSearchesAndSearchHistory.SearchHistoryDictionaryPath] =
                searchHistoryTableHeaderPath;

            _db.Configuration.Settings[Constants.SavedSearchesAndSearchHistory.SearchHistorySaveActionDictionaryPath] = "Save";

            _db.Configuration.Settings[Constants.SavedSearchesAndSearchHistory.SaveSearchApiPath] = "api/save_search";

            const string searchHistorySaveActionPath = "/TableActionsName/SavedSearchesAndSearchHistory/Save";
            _db.Configuration.Settings[Constants.SavedSearchesAndSearchHistory.SearchHistorySaveActionDictionaryPath] = searchHistorySaveActionPath;

            const string searchHistoryViewActionPath =
                "/TableActionsName/SavedSearchesAndSearchHistory/ViewResult";
            _db.Configuration.Settings[Constants.SavedSearchesAndSearchHistory.SearchHistoryViewActionDictionaryPath] = searchHistoryViewActionPath;

            const string noSearchHistoryPath =
                "/SavedSearchesAndSearchHistory/NoSavedSearchesText";
            _db.Configuration.Settings[Constants.SavedSearchesAndSearchHistory.NoSearchHistoryTextDictionaryPath] = noSearchHistoryPath;

            var userId = Guid.NewGuid();
            var claimUserId = userId.ToString().Replace("{", "").Replace("}", "");
            var claims = new List<Claim>
            {
                new Claim("UserId", claimUserId)
            };

            var bgCookie = new HttpCookie(Foundation.CookiesManager.Constants.CookieSettings.SearchHistoryCookieName,
                "i65W8kxRsjLUUQpOTSxKznBJLElVslIyMjAy0DU00jUwDjE0tzI1tzIx0zOxMDQ3NDLUNjCyMjBQgmkIKMpMBuswNQACJOH8gtSiksqQygKQrGNBYlFJbmpeCVyBU2pKUX5+bjFQEi7mk5+cWJKZnwcSq40FAA==")
            {
                Domain = "/",
                Expires = DateTime.Now.AddDays(2),
                Name = Foundation.CookiesManager.Constants.CookieSettings.SearchHistoryCookieName,
                HttpOnly = true,
                Secure = true
            };

            MyHomeHelper.SetCookieOnRequest(bgCookie);

            var searchHistoryData = new SearchHistory();
            var searchParams = MyHomeHelper.SetSearchParameters();
            searchHistoryData.AddRange(searchParams);

            _adb2CClaimsManager.GetUserIdFromClaims(claims).ReturnsForAnyArgs(claims.FirstOrDefault()?.Value);

            _dictionaryExtensions.DictionaryItems(searchHistoryTableHeaderPath).Returns(_tableHeading);

            _dictionaryExtensions.Dictionary(searchHistorySaveActionPath, "Save search").Returns("Save search");
            _dictionaryExtensions.Dictionary(searchHistoryViewActionPath, "View result").Returns("View result");
            _dictionaryExtensions.Dictionary(noSearchHistoryPath, "no results").Returns("No search history");

            _cookieService.GetCookieValue(bgCookie.Name).Returns(bgCookie.Value);

            _baseSearchHistoryService.WhenForAnyArgs(x => x.Load(out searchHistoryData, bgCookie.Value, true))
                 .Do(x => x[0] = searchHistoryData);

            var siteContext = SetFakeContext();
            SetDictionaryStructure();
            using (new SiteContextSwitcher(siteContext))
            {
                // act
                var result = _searchHistoryService.GetSearchHistory("search_results");

                //assert
                Assert.NotNull(result);
                Assert.Equal(_tableHeading.Count, result.Headings.Count);
                Assert.Equal(searchHistoryData.Count, result.Items.Count());
                Assert.Equal("Save search", result.Items.First().Actions.SaveSearch.Name);
                Assert.Equal("View result", result.Items.First().Actions.View.Name);
                Assert.Contains("search_results", result.Items.First().Actions.View.Url);
            }
        }

        [Fact]
        public void GetSavedSearches_Default_ReturnsData()
        {
            //arrange
            const string savedSearchesTableHeaderPath = "/TableColumnsName/SavedSearchesAndSearchHistory/SavedSearches";
            _db.Configuration.Settings[Constants.SavedSearchesAndSearchHistory.SavedSearchesDictionaryPath] =
                savedSearchesTableHeaderPath;

            _db.Configuration.Settings[Constants.SavedSearchesAndSearchHistory.SearchHistorySaveActionDictionaryPath] = "Save";

            const string searchHistoryDeleteActionPath = "/TableActionsName/SavedSearchesAndSearchHistory/Delete";
            _db.Configuration.Settings[Constants.SavedSearchesAndSearchHistory.SearchHistoryDeleteActionDictionaryPath] = searchHistoryDeleteActionPath;

            const string searchHistoryViewActionPath =
                "/TableActionsName/SavedSearchesAndSearchHistory/ViewResult";
            _db.Configuration.Settings[Constants.SavedSearchesAndSearchHistory.SearchHistoryViewActionDictionaryPath] = searchHistoryViewActionPath;

            const string noSavedSearchesPath =
                "/SavedSearchesAndSearchHistory/NoSearchHistoryText";
            _db.Configuration.Settings[Constants.SavedSearchesAndSearchHistory.NoSavedSearchesTextDictionaryPath] = noSavedSearchesPath;


            var userId = Guid.NewGuid();
            var claimUserId = userId.ToString().Replace("{", "").Replace("}", "");
            var claims = new List<Claim>
            {
                new Claim("UserId", claimUserId)
            };

            var savedSearches = MyHomeHelper.SetSavedSearches();

            _adb2CClaimsManager.GetUserIdFromClaims(claims).ReturnsForAnyArgs(claims.FirstOrDefault()?.Value);

            _savedSearchesService.GetSavedSearchesByUser(userId).Returns(savedSearches);

            _dictionaryExtensions.DictionaryItems(savedSearchesTableHeaderPath).Returns(_tableHeading);

            _dictionaryExtensions.Dictionary(searchHistoryDeleteActionPath, "Delete").Returns("Delete");
            _dictionaryExtensions.Dictionary(searchHistoryViewActionPath, "View result").Returns("View result");
            _dictionaryExtensions.Dictionary(noSavedSearchesPath, "No results").Returns("No saved searches");

            var siteContext = SetFakeContext();
            SetDictionaryStructure();
            using (new SiteContextSwitcher(siteContext))
            {
                // act
                var result = _searchHistoryService.GetSavedSearches("search_results");

                //assert
                Assert.NotNull(result);
                Assert.Equal(_tableHeading.Count, result.Headings.Count);
                Assert.Equal(savedSearches.Count, result.Items.Count());
                Assert.Equal("Delete", result.Items.First().Actions.Delete.Name);
                Assert.Equal("View result", result.Items.First().Actions.View.Name);
                Assert.Contains("search_results", result.Items.First().Actions.View.Url);
            }
        }

        [Fact]
        public void DeleteSavedSearch_Default_ReturnsVoid()
        {
            // arrange
            var id = new ID().ToString();

            var userId = Guid.NewGuid();
            var claimUserId = userId.ToString().Replace("{", "").Replace("}", "");
            var claims = new List<Claim>
            {
                new Claim("UserId", claimUserId)
            };

            _adb2CClaimsManager.GetUserIdFromClaims(claims).ReturnsForAnyArgs(claims.FirstOrDefault()?.Value);

            // act
            _searchHistoryService.DeleteSavedSearch(id);

            //assert
            Assert.NotNull(id);
        }

        [Fact]
        public void ClearSearchHistoryData_SearchHistoryType_ReturnsFalse()
        {
            // arrange
            var bgCookie = new HttpCookie(Foundation.CookiesManager.Constants.CookieSettings.SearchHistoryCookieName,
                "i65W8kxRsjLUUQpOTSxKznBJLElVslIyMjAy0DU00jUwDjE0tzI1tzIx0zOxMDQ3NDLUNjCyMjBQgmkIKMpMBuswNQACJOH8gtSiksqQygKQrGNBYlFJbmpeCVyBU2pKUX5+bjFQEi7mk5+cWJKZnwcSq40FAA==")
            {
                Domain = "/",
                Expires = DateTime.Now.AddDays(2),
                Name = Foundation.CookiesManager.Constants.CookieSettings.SearchHistoryCookieName,
                HttpOnly = true,
                Secure = true
            };

            _cookieService.GetCookieValue(bgCookie.Name).Returns(bgCookie.Value);

            // act
            var result = _searchHistoryService.ClearSearchHistoryData("searchhistory");

            // assert
            Assert.False(result);
        }

        [Fact]
        public void ClearSearchHistoryData_SavedSearchType_ReturnsFalse()
        {
            // arrange
            var userId = Guid.NewGuid();
            var claimUserId = userId.ToString().Replace("{", "").Replace("}", "");
            var claims = new List<Claim>
            {
                new Claim("UserId", claimUserId)
            };


            _adb2CClaimsManager.GetUserIdFromClaims(claims).ReturnsForAnyArgs(claims.FirstOrDefault()?.Value);

            // act
            var result = _searchHistoryService.ClearSearchHistoryData("savedsearch");

            // assert
            Assert.False(result);
        }

        [Fact]
        public void SaveSearch_Default_ReturnsNotNull()
        {
            // arrange
            var userId = Guid.NewGuid();
            var claimUserId = userId.ToString().Replace("{", "").Replace("}", "");
            var claims = new List<Claim>
            {
                new Claim("UserId", claimUserId)
            };

            _adb2CClaimsManager.GetUserIdFromClaims(claims).ReturnsForAnyArgs(claims.FirstOrDefault()?.Value);

            var savedSearch = new SavedSearches()
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                SearchText = "London",
                Price = "1000000",
                PropertyType = "studio",
                Bedrooms = 3,
                DateCreated = DateTime.Now,
                Alerts = false
            };
            var searchHistoryService = new SearchHistoryService(_cookieService, _baseSearchHistoryService, _dictionaryExtensions, _savedSearchesService, _adb2CClaimsManager);

            // act
            searchHistoryService.SaveSearch(savedSearch);

            // assert
            Assert.Equal(userId, savedSearch.UserId);
        }

        [Fact]
        public void GetUserId_Default_ReturnsValue()
        {
            // arrange
            var userId = ID.NewID.ToString().Replace("{", "").Replace("}", "");
            var claims = new List<Claim>
            {
                new Claim("UserId", userId)
            };

            _adb2CClaimsManager.GetUserIdFromClaims(claims).ReturnsForAnyArgs(claims.FirstOrDefault()?.Value);

            // act
            var result = _searchHistoryService.GetUserId();

            // assert
            Assert.NotEqual(Guid.Empty, result);
        }

        [Fact]
        public void ReplaceValues_Default_ReturnsValue()
        {
            var value = "bedrooms";
            var check = "Studio";
            var replaceValue = "0";
            // act
            var result = _searchHistoryService.ReplaceValues(value, check, replaceValue);

            // assert
            Assert.NotNull(result);
            Assert.Equal(value, result);
        }

        [Fact]
        public void ManageAlertById_Default_ReturnsVoid()
        {
            // arrange
            var id = new ID().ToString();


            _savedSearchesService.GetEntryById(id).Returns(new SavedSearches());

            // act
            _searchHistoryService.ManageAlertById(id, true);

            //assert
            Assert.NotNull(id);
        }

        private void SetDictionaryStructure()
        {
            var dbStructure =
                new DbItem("BGTenant", new ID())
                {
                    new DbItem("GroupWebsite", new ID())
                    {
                        new DbItem("Home", new ID())
                        {
                            new DbItem("Data", new ID())
                            {
                                new DbItem("Dictionary", new ID())
                            }
                        }
                    }
                };

            _db.Add(dbStructure);
        }

        private FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary()
            {
                ["rootPath"] = "/sitecore/content",
                ["database"] = "master",
                ["dictionaryPath"] = "/sitecore/content/BGTenant/GroupWebsite/Home/Data/Dictionary"
            });
        }

    }
}
