using BG.Feature.MyHome.Helpers;
using BG.Feature.MyHome.Models.SavedSearchesAndSearchHistory;
using BG.Foundation.ADB2C.Manager;
using BG.Foundation.BumbleBeeScSettings.Models.SearchHistory;
using BG.Foundation.BumbleBeeScSettings.Services;
using BG.Foundation.CookiesManager.Services;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.EntityFramework.Models;
using BG.Foundation.EntityFramework.Services;
using BG.Foundation.JsonResults.Models.TableConfigurations;
using BG.Foundation.QueryStringsManager.Utils;
using BG.Foundation.Utilities.Extensions;
using Sitecore.Configuration;
using Sitecore.Mvc.Extensions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Web;

namespace BG.Feature.MyHome.Services
{
    public class SearchHistoryService : ISearchHistoryService
    {
        private readonly ICookiesService _cookieService;
        private readonly IBaseSearchHistoryService _baseSearchHistoryService;
        private readonly IDictionaryExtensions _dictionaryExtensions;
        private readonly ISavedSearchesService _savedSearchesService;
        private readonly IAdb2CClaimsManager _adb2CClaimsManager;

        public SearchHistoryService(ICookiesService cookieService, IBaseSearchHistoryService baseSearchHistoryService,
            IDictionaryExtensions dictionaryExtensions, ISavedSearchesService savedSearchesService, IAdb2CClaimsManager adb2CClaimsManager)
        {
            _cookieService = cookieService;
            _baseSearchHistoryService = baseSearchHistoryService;
            _dictionaryExtensions = dictionaryExtensions;
            _savedSearchesService = savedSearchesService;
            _adb2CClaimsManager = adb2CClaimsManager;
        }

        #region SearchHistory

        public ITableData<SearchHistoryData> GetSearchHistory(string searchPageUrl)
        {
            var userId = GetUserId();

            var searchHistoryData = GetSearchHistoryFromCookie();

            var sitecoreDictionaryItems = _dictionaryExtensions.DictionaryItems(
                Settings.GetSetting(Constants.SavedSearchesAndSearchHistory.SearchHistoryDictionaryPath));

            var searchHistoryItems = new List<SearchHistoryData>();

            if (searchHistoryData.Any())
            {
                foreach (var item in searchHistoryData)
                {
                    var searchHistoryItem = new SearchHistoryData()
                    {
                        Actions = GetSearchHistoryActions(searchPageUrl, item),
                        Configuration = new ItemConfiguration()
                        {
                            IsSaved = IsSearchAlreadySaved(item, userId)
                        },
                        Fields = GetSearchHistoryItem(item, sitecoreDictionaryItems)
                    };

                    searchHistoryItems.Add(searchHistoryItem);
                }
            }

            var noSearchHistoryMessage = _dictionaryExtensions.Dictionary(
                Settings.GetSetting(Constants.SavedSearchesAndSearchHistory.NoSearchHistoryTextDictionaryPath),
                Constants.SavedSearchesAndSearchHistory.NoSearchHistoryDefaultTextDictionaryValue);

            return new TableData<SearchHistoryData>
            {
                Headings = GetSearchHistoryHeadings(sitecoreDictionaryItems),
                Items = searchHistoryItems,
                Configuration = new TableConfig
                {
                    HeaderTemplateMessage = searchHistoryItems.Any() ? string.Empty : noSearchHistoryMessage,
                    ItemsPerPage = searchHistoryItems.Count
                }
            };
        }

        public void SaveSearch(SavedSearches savedSearches)
        {
            var isAlreadySaved = _savedSearchesService.IsDataAlreadySaved(savedSearches.UserId, savedSearches.Price,
                savedSearches.PropertyType, savedSearches.Bedrooms.ToString(), savedSearches.SearchText);

            if (!isAlreadySaved)
            {
                _savedSearchesService.Save(savedSearches);
            }
        }

        public bool ClearSearchHistoryData(string type)
        {
            var isSuccess = false;
            switch (type)
            {
                case Constants.SavedSearchesAndSearchHistory.SearchHistoryType:
                    _cookieService.ClearCookieValue(Foundation.CookiesManager.Constants.CookieSettings.SearchHistoryCookieName);
                    var cookieValue = _cookieService.GetCookieValue(Foundation.CookiesManager.Constants.CookieSettings.SearchHistoryCookieName);

                    isSuccess = string.IsNullOrWhiteSpace(cookieValue);

                    break;

                case Constants.SavedSearchesAndSearchHistory.SavedSearchType:
                    var claimsUserId = _adb2CClaimsManager.GetUserIdFromClaims(ClaimsPrincipal.Current?.Claims);

                    if (Guid.TryParse(claimsUserId, out var userId))
                    {
                        isSuccess = _savedSearchesService.RemoveAllByUser(userId);
                    }

                    break;
            }

            return isSuccess;
        }

        private SearchHistory GetSearchHistoryFromCookie()
        {
            var searchHistory = new SearchHistory();
            var cookieValue = _cookieService.GetCookieValue(Foundation.CookiesManager.Constants.CookieSettings.SearchHistoryCookieName);

            if (!string.IsNullOrEmpty(cookieValue))
            {
                _baseSearchHistoryService.Load(out searchHistory, cookieValue, true);
            }

            return searchHistory;
        }

        private static Dictionary<string, object> GetSearchHistoryItem(SearchHistoryParams searchHistoryData, IDictionary<string, string> dictionaryItems)
        {
            var propertiesNames = new List<string>();

            foreach (var tableColumnName in dictionaryItems)
            {
                propertiesNames.Add(tableColumnName.Key.ReplaceAll(Foundation.BumbleBeeScSettings.Constants.Separators.Underscore, string.Empty).ToLower());
            }

            searchHistoryData.SearchBedrooms = string.IsNullOrWhiteSpace(searchHistoryData.SearchBedrooms)
                                                ? Constants.SavedSearchesAndSearchHistory.DefaultValueWhenAllOptionIsSelected
                                                : searchHistoryData.SearchBedrooms;
            searchHistoryData.SearchBedrooms = searchHistoryData.SearchBedrooms.Equals(Constants.SavedSearchesAndSearchHistory.BedroomsTypeStudioValue)
                                                ? Constants.SavedSearchesAndSearchHistory.BedroomsTypeStudio
                                                : searchHistoryData.SearchBedrooms;
            searchHistoryData.SearchPrice = MyHomeHelper.GetSearchFilterPriceText(searchHistoryData.SearchPrice);
            searchHistoryData.SearchPropertyType = string.IsNullOrWhiteSpace(searchHistoryData.SearchPropertyType)
                                                    ? Constants.SavedSearchesAndSearchHistory.DefaultValueWhenAllOptionIsSelected
                                                    : searchHistoryData.SearchPropertyType;

            return searchHistoryData.GetPropertyDictionary(propertiesNames);
        }

        private SearchHistoryItemAction GetSearchHistoryActions(string searchPageUrl, SearchHistoryParams searchedItem)
        {
            var searchHistoryItemAction = new SearchHistoryItemAction();

            var saveDictionaryItem = _dictionaryExtensions.Dictionary(
                                                                    Settings.GetSetting(Constants.SavedSearchesAndSearchHistory.SearchHistorySaveActionDictionaryPath),
                                                                    Constants.SavedSearchesAndSearchHistory.SearchHistorySaveActionDefaultText
                                                                );
            var viewDictionaryItem = _dictionaryExtensions.Dictionary(
                                                                    Settings.GetSetting(Constants.SavedSearchesAndSearchHistory.SearchHistoryViewActionDictionaryPath),
                                                                    Constants.SavedSearchesAndSearchHistory.SearchHistoryViewActionDefaultText
                                                                );

            var bingData = new BingData(searchedItem.SearchLatitude, searchedItem.SearchLongitude, searchedItem.SearchBoundaryEntityType ?? string.Empty);

            searchHistoryItemAction.SaveSearch = GetTableActionData(
                                                        saveDictionaryItem,
                                                        GetPageUrl(
                                                            Settings.GetSetting(Constants.SavedSearchesAndSearchHistory.SaveSearchApiPath),
                                                            searchedItem.SearchLocation,
                                                            searchedItem.SearchBedrooms,
                                                            searchedItem.SearchPrice,
                                                            bingData),
                                                        ""
                                                    );

            searchHistoryItemAction.View = GetTableActionData(
                                                    viewDictionaryItem,
                                                    GetPageUrl(
                                                        searchPageUrl,
                                                        searchedItem.SearchLocation,
                                                        searchedItem.SearchBedrooms,
                                                        searchedItem.SearchPrice,
                                                        bingData),
                                                    ""
                                                );

            return searchHistoryItemAction;
        }

        private bool IsSearchAlreadySaved(SearchHistoryParams item, Guid userId)
        {
            return _savedSearchesService.IsDataAlreadySaved(userId,
                item.SearchPrice,
                item.SearchPropertyType,
                item.SearchBedrooms,
                item.SearchLocation);
        }

        #endregion SearchHistory

        #region SavedSearch

        public ITableData<SavedSearchesData> GetSavedSearches(string searchPageUrl)
        {
            var savedSearchesDbData = GetDbSavedSearches();

            var sitecoreDictionaryItems = _dictionaryExtensions.DictionaryItems(
                Settings.GetSetting(Constants.SavedSearchesAndSearchHistory.SavedSearchesDictionaryPath));

            var savedSearchItems = new List<SavedSearchesData>();

            var savedSearchesDbItems = savedSearchesDbData.ToList();

            if (savedSearchesDbItems.Any())
            {
                foreach (var savedSearchesDbItem in savedSearchesDbItems)
                {
                    var savedSearchData = new SavedSearchesData
                    {
                        Fields = GetSavedSearchesItems(savedSearchesDbItem, sitecoreDictionaryItems),
                        Actions = GetSavedSearchesActions(searchPageUrl, savedSearchesDbItem)
                    };

                    savedSearchItems.Add(savedSearchData);
                }
            }

            var noSavedSearchMessage = _dictionaryExtensions.Dictionary(
                Settings.GetSetting(Constants.SavedSearchesAndSearchHistory.NoSavedSearchesTextDictionaryPath),
                Constants.SavedSearchesAndSearchHistory.NoSavedSearchesDefaultTextDictionaryValue);

            return new TableData<SavedSearchesData>
            {
                Headings = GetSearchHistoryHeadings(sitecoreDictionaryItems),
                Items = savedSearchItems,
                Configuration = new TableConfig
                {
                    HeaderTemplateMessage = savedSearchItems.Any() ? string.Empty : noSavedSearchMessage,
                    ItemsPerPage = savedSearchItems.Count
                }
            };
        }

        public void DeleteSavedSearch(string id)
        {
            var claimsUserId = _adb2CClaimsManager.GetUserIdFromClaims(ClaimsPrincipal.Current?.Claims);

            if (Guid.TryParse(claimsUserId, out var userId))
            {
                _savedSearchesService.Remove(userId, id);
            }
        }

        public void ManageAlertById(string id, bool isAlert)
        {
            var savedSearch = _savedSearchesService.GetEntryById(id);

            if (savedSearch != null)
            {
                savedSearch.Alerts = isAlert;
                if (isAlert)
                {
                    savedSearch.DateSentEmail = DateTime.UtcNow;
                }
                _savedSearchesService.Update(savedSearch);
            }
        }

        private Dictionary<string, object> GetSavedSearchesItems(SavedSearches savedSearches, IDictionary<string, string> dictionaryItems)
        {
            var propertiesNames = new List<string>();

            foreach (var tableColumnName in dictionaryItems)
            {
                propertiesNames.Add(tableColumnName.Key.ReplaceAll(Foundation.BumbleBeeScSettings.Constants.Separators.Underscore, string.Empty).ToLower());
            }

            var savedSearchesItem = new SavedSearchesItem(savedSearches);

            savedSearchesItem.SavedSearchesBedrooms = string.IsNullOrWhiteSpace(savedSearchesItem.SavedSearchesBedrooms)
                                                        ? Constants.SavedSearchesAndSearchHistory.DefaultValueWhenAllOptionIsSelected
                                                        : savedSearchesItem.SavedSearchesBedrooms;
            savedSearchesItem.SavedSearchesBedrooms = savedSearchesItem.SavedSearchesBedrooms.Equals(Constants.SavedSearchesAndSearchHistory.BedroomsTypeStudioValue)
                                                        ? Constants.SavedSearchesAndSearchHistory.BedroomsTypeStudio
                                                        : savedSearchesItem.SavedSearchesBedrooms;
            savedSearchesItem.SavedSearchesPrice = string.IsNullOrWhiteSpace(savedSearchesItem.SavedSearchesPrice)
                                                        ? Constants.SavedSearchesAndSearchHistory.DefaultValueWhenAllOptionIsSelected
                                                        : savedSearchesItem.SavedSearchesPrice;
            savedSearchesItem.SavedSearchesAlerts = GetAlertData(savedSearches.Id.ToString(), savedSearches.Alerts);

            return savedSearchesItem.GetPropertyDictionary(propertiesNames);
        }

        private IEnumerable<SavedSearches> GetDbSavedSearches()
        {
            var claimsUserId = GetUserId();

            return _savedSearchesService.GetSavedSearchesByUser(claimsUserId);
        }

        private TableActionsData GetSavedSearchesActions(string searchPageUrl, SavedSearches savedSearches)
        {
            var searchHistoryItemAction = new TableActionsData();

            var deleteDictionaryItem = _dictionaryExtensions.Dictionary(
                                                                        Settings.GetSetting(Constants.SavedSearchesAndSearchHistory.SearchHistoryDeleteActionDictionaryPath),
                                                                        Constants.SavedSearchesAndSearchHistory.SearchHistoryDeleteActionDefaultText
                                                                    );
            var viewDictionaryItem = _dictionaryExtensions.Dictionary(
                                                                        Settings.GetSetting(Constants.SavedSearchesAndSearchHistory.SearchHistoryViewActionDictionaryPath),
                                                                        Constants.SavedSearchesAndSearchHistory.SearchHistoryViewActionDefaultText
                                                                    );

            searchHistoryItemAction.Delete = GetTableActionData(
                                                    deleteDictionaryItem,
                                                    string.Format(Settings.GetSetting(Constants.SavedSearchesAndSearchHistory.DeleteSearchApiPath), savedSearches.Id),
                                                    string.Format(Settings.GetSetting(Constants.SavedSearchesAndSearchHistory.DeleteSearchGetPath), savedSearches.Id)
                                                );

            var bingData = new BingData(savedSearches.Latitude, savedSearches.Longitude, savedSearches.BoundaryEntityType ?? string.Empty);

            searchHistoryItemAction.View = GetTableActionData(
                                                viewDictionaryItem,
                                                GetPageUrl(
                                                    searchPageUrl,
                                                    savedSearches.SearchText,
                                                    savedSearches.Bedrooms.ToString(),
                                                    savedSearches.Price,
                                                    bingData),
                                                ""
                                            );

            return searchHistoryItemAction;
        }

        #endregion SavedSearch

        public Guid GetUserId()
        {
            return new Guid(_adb2CClaimsManager.GetUserIdFromClaims(ClaimsPrincipal.Current?.Claims));
        }

        public Guid GetContactId()
        {
            return new Guid(_adb2CClaimsManager.GetUserProfileFromClaims(ClaimsPrincipal.Current?.Claims).ContactId);
        }

        public string ReplaceValues(string value, string check, string replacingValue)
        {
            return value.ToLower().Equals(check.ToLower()) ? replacingValue : value;
        }

        private Dictionary<string, string> GetSearchHistoryHeadings(IDictionary<string, string> dictionaryItems)
        {
            var propertiesDictionary = new Dictionary<string, string>();

            foreach (var dictionaryItem in dictionaryItems)
            {
                propertiesDictionary.Add(dictionaryItem.Key.ReplaceAll(Foundation.BumbleBeeScSettings.Constants.Separators.Underscore, string.Empty).ToLower(), dictionaryItem.Value);
            }

            var actionHeader = _dictionaryExtensions.DictionaryKeyValuePair(Settings.GetSetting(Constants.SavedSearchesAndSearchHistory.SearchHistoryActionsDictionaryPath),
                Constants.SavedSearchesAndSearchHistory.SearchHistoryActionsDefaultText, Foundation.BumbleBeeScSettings.Constants.Separators.Underscore).ToDictionary();

            propertiesDictionary.AddRange(actionHeader);

            return propertiesDictionary;
        }

        private static string GetPageUrl(string url, string location, string bedrooms, string price, BingData bingData = null)
        {
            var queryStrings = new List<KeyValuePair<WebsiteQueryStrings, string>>
            {
                new KeyValuePair<WebsiteQueryStrings, string>(WebsiteQueryStrings.SearchLocation, location),

                new KeyValuePair<WebsiteQueryStrings, string>(WebsiteQueryStrings.SearchNoOfBedrooms, bedrooms),

                new KeyValuePair<WebsiteQueryStrings, string>(WebsiteQueryStrings.SearchPrice, HttpUtility.UrlEncode(price)),
            };

            if (bingData == null) return QueryStringsHelper.AppendQueryStrings(url, queryStrings, false);

            queryStrings.Add(new KeyValuePair<WebsiteQueryStrings, string>(WebsiteQueryStrings.SearchLongitude, HttpUtility.UrlEncode(bingData.Longitude.ToString("G29", CultureInfo.InvariantCulture))));
            queryStrings.Add(new KeyValuePair<WebsiteQueryStrings, string>(WebsiteQueryStrings.SearchLatitude, HttpUtility.UrlEncode(bingData.Latitude.ToString("G29", CultureInfo.InvariantCulture))));
            queryStrings.Add(new KeyValuePair<WebsiteQueryStrings, string>(WebsiteQueryStrings.SearchBoundaryEntityType, bingData.BoundaryEntityType));

            return QueryStringsHelper.AppendQueryStrings(url, queryStrings, false);
        }

        private static TableActionData GetTableActionData(string dictionaryItem, string url, string timedOutURL)
        {
            if (string.IsNullOrWhiteSpace(timedOutURL))
            {
                return new TableActionData
                {
                    Name = dictionaryItem,
                    Url = url
                };
            }
            else
            {
                return new TableActionData
                {
                    Name = dictionaryItem,
                    Url = url,
                    TimedOutUrl = timedOutURL
                };
            }
        }

        private SavedSearchesAlerts GetAlertData(string savedSearchId, bool isAlert)
        {
            SavedSearchesAlerts savedSearchesAlerts;

            if (isAlert)
            {
                var removeDictionaryItem =
                    _dictionaryExtensions.Dictionary(Settings.GetSetting(Constants.SavedSearchesAndSearchHistory.SearchHistoryRemoveActionDictionaryPath),
                        Constants.SavedSearchesAndSearchHistory.SearchHistoryRemoveActionDefaultText);

                savedSearchesAlerts = new SavedSearchesAlerts
                {
                    AlertActionData = GetTableActionData(removeDictionaryItem,
                         string.Format(Settings.GetSetting(Constants.SavedSearchesAndSearchHistory.ManageAlertSearchApiPath), savedSearchId, !isAlert),
                         string.Format(Settings.GetSetting(Constants.SavedSearchesAndSearchHistory.ManageAlertSearchGetPath), savedSearchId, !isAlert)),
                    IsAlert = isAlert
                };
            }
            else
            {
                var createDictionaryItem =
                    _dictionaryExtensions.Dictionary(Settings.GetSetting(Constants.SavedSearchesAndSearchHistory.SearchHistoryCreateActionDictionaryPath),
                        Constants.SavedSearchesAndSearchHistory.SearchHistoryCreateActionDefaultText);

                savedSearchesAlerts = new SavedSearchesAlerts
                {
                    AlertActionData = GetTableActionData(createDictionaryItem,
                        string.Format(Settings.GetSetting(Constants.SavedSearchesAndSearchHistory.ManageAlertSearchApiPath), savedSearchId, !isAlert),
                        string.Format(Settings.GetSetting(Constants.SavedSearchesAndSearchHistory.ManageAlertSearchGetPath), savedSearchId, !isAlert)),
                    IsAlert = isAlert
                };
            }

            return savedSearchesAlerts;
        }
    }
}