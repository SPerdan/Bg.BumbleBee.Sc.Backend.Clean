using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.DevelopmentsSearchPage;
using BG.Feature.Developments.Services;
using BG.Foundation.ADB2C.Manager;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Common.Services;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.EntityFramework.Models;
using BG.Foundation.EntityFramework.Services;
using BG.Foundation.JsonResults.Controllers;
using BG.Foundation.QueryStringsManager.Utils;
using BG.Foundation.Utilities.Extensions;
using BG.Foundation.Utilities.Validators;
using Microsoft.Owin.Security;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace BG.Feature.Developments.Controllers
{
    public class DevelopmentsSearchPageController : JsonController
    {
        private static readonly string SignInPolicyId = Sitecore.Configuration.Settings.GetSetting(Foundation.ADB2C.Constants.SignInPolicy.SignInPolicySetting);
        private readonly IDevelopmentsSearchPageService _developmentsSearchPageService;
        private readonly IDevelopmentsService _developmentsService;
        private readonly ISavedSearchesService _savedSearchesService;
        private readonly IAdb2CClaimsManager _adb2CClaimsManager;
        private readonly IDictionaryExtensions _dictionaryExtensions;
        private readonly IAntiForgeryTokenValidator _antiForgeryTokenValidator;
        private readonly IUserProfileService _userProfileService;

        public DevelopmentsSearchPageController(IDevelopmentsSearchPageService developmentsSearchPageService,
            IDevelopmentsService developmentsService, ISavedSearchesService savedSearchesService,
            IAdb2CClaimsManager adb2CClaimsManager, IDictionaryExtensions dictionaryExtensions,
            IAntiForgeryTokenValidator antiForgeryTokenValidator,
            IUserProfileService userProfileService) 
        {
            _developmentsSearchPageService = developmentsSearchPageService;
            _developmentsService = developmentsService;
            _savedSearchesService = savedSearchesService;
            _adb2CClaimsManager = adb2CClaimsManager;
            _dictionaryExtensions = dictionaryExtensions;
            _antiForgeryTokenValidator = antiForgeryTokenValidator;
            _userProfileService = userProfileService;
        }

        public ActionResult GetDevelopmentsSearchBar()
        {
            var model = _developmentsService.GetDevelopmentsSearchBar();

            return View("~/Views/Feature/Developments/DevelopmentsSearchBar.cshtml", model);
        }

        public ActionResult GetMegaMenuSearchBar()
        {
            var model = _developmentsService.GetDevelopmentsSearchBar();
            model.IsMegaMenu = true;
            return View("~/Views/Feature/Developments/DevelopmentsSearchBar.cshtml", model);
        }

        public ActionResult GetDevelopmentsSearchResultsPageComponent(string location = "", string price = "", string propertyType = "", string bedrooms = "", decimal longitude = decimal.Zero, decimal latitude = decimal.Zero, string boundaryEntityType = "")
        {
            var model = _developmentsService.GetDevelopmentsSearchResultItems();

            //check if we have Location in QueryString. If this is returned null, the we should get data from TempData as it is not an external call (from SearchHistory)
            var useQs = !string.IsNullOrWhiteSpace(QueryStringsHelper.RequestQueryString(WebsiteQueryStrings.SearchLocation.Description()));

            if (useQs)
            {
                model.SelectedLocation = location;
                model.SelectedPrice = price;
                model.SelectedPropertyType = propertyType;
                model.SelectedNoOfBedrooms = bedrooms;
                model.Latitude = latitude;
                model.Longitude = longitude;
                model.BoundaryEntityType = boundaryEntityType;
            }
            else
            {
                model = PopulateSelectedFilters(model);
            }

            var tempLocation = TempData[Constants.SearchResultsParameters.Location] != null ? TempData[Constants.SearchResultsParameters.Location].ToString() : string.Empty;
            model.SelectedLocation = useQs ? QueryStringsHelper.RequestQueryString(WebsiteQueryStrings.SearchLocation.Description()) : tempLocation;

            model.NoOfSearchResultsMessage = _dictionaryExtensions.Dictionary(
                "/DevelopmentsSearch/NoOfDevelopmentsAndProperties",
                "We found {0} developments with {1} properties in your search area.");

            model.OneDevelopmentWithOnePropertyResultMessage = _dictionaryExtensions.Dictionary(
                "/DevelopmentsSearch/OneDevelopmentWithOneProperty",
                "We found 1 development with 1 property in your search area.");

            model.OneDevelopmentWithPropertiesResultMessage = _dictionaryExtensions.Dictionary(
                "/DevelopmentsSearch/OneDevelopmentWithProperties",
                "We found 1 development with {1} properties in your search area.");

            model.EmptySearchResultsMessage = _dictionaryExtensions.Dictionary(
                "/DevelopmentsSearch/EmptySearchResultsMessage",
                "Sorry, we don't have any homes in your search area.<br>Please try a new search or take a look at our suggestions below.");

            KeepTempData();

            return View("~/Views/Feature/Developments/DevelopmentsSearchResultsPage.cshtml", model);
        }

        [HttpGet]
        public ActionResult DevelopmentsList(string location = "", string price = "", string propertyType = "", string bedrooms = "", bool isUpdate = false)
        {
            var escapedLocation = SiteHtmlHelper.InputEscapedText(location, string.Empty, Foundation.BumbleBeeScSettings.Constants.Separators.Space);
            var escapedSearchResultsPage = ItemExtensions.GetPageUrlFromReferencedItem(Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.DevelopmentsSearchResultsPage, Foundation.BumbleBeeScSettings.Constants.Paths.SitePageUrlSettingsItem);

            if (!string.IsNullOrWhiteSpace(escapedLocation))
            {
                var developmentUrl = _developmentsSearchPageService.SearchDevelopmentName(escapedLocation);

                if (!string.IsNullOrWhiteSpace(developmentUrl))
                {
                    return Redirect(developmentUrl);
                }
            }

            TempData[Constants.SearchResultsParameters.Location] = escapedLocation;
            TempData[Constants.SearchResultsParameters.Price] = SiteHtmlHelper.InputEscapedText(price);
            TempData[Constants.SearchResultsParameters.PropertyType] = SiteHtmlHelper.InputEscapedText(propertyType);
            TempData[Constants.SearchResultsParameters.Bedrooms] = SiteHtmlHelper.InputEscapedText(bedrooms);
            TempData[Constants.SearchResultsParameters.IsUpdate] = isUpdate;

            // clear temp data for bing (from previous call) as the parameters are retrieved in the api call
            TempData.Remove(Constants.SearchResultsParameters.Latitude);
            TempData.Remove(Constants.SearchResultsParameters.Longitude);
            TempData.Remove(Constants.SearchResultsParameters.BoundaryEntityType);

            KeepTempData();
           
            StringBuilder parameters = new StringBuilder();
            parameters.Append($"?{Constants.SearchResultsParameters.Location}={escapedLocation}");
            parameters.Append($"&{Constants.SearchResultsParameters.Price}={GetSelectedOption(price, _developmentsService.GetPrices())}");
            parameters.Append($"&{Constants.SearchResultsParameters.PropertyType}={GetSelectedOption(propertyType, _developmentsService.GetPropertyTypes())}");
            parameters.Append($"&{Constants.SearchResultsParameters.Bedrooms}={GetSelectedOption(bedrooms, _developmentsService.GetBedrooms())}");

            if (parameters.Length > 0)
            {
                escapedSearchResultsPage = $"{escapedSearchResultsPage}{parameters}";
            }

            return Redirect(escapedSearchResultsPage);
        }

        private string GetSelectedOption(string value, IEnumerable<Item> items)
        {
            if (items.Any(a => a[Templates.SearchBarFilterSettings.Fields.SettingValue] == value))
            {
                return value;
            }
            var selectedOption = GetSelectedOptionValue(items);
            if (!string.IsNullOrEmpty(selectedOption))
            {
                return selectedOption;
            }
            return string.Empty;
        }

        private string GetSelectedOptionValue(IEnumerable<Item> items)
        {
            var value = string.Empty;
            var item = items?.FirstOrDefault(f => f.Fields[Templates.SearchBarFilterSettings.Fields.SettingSelected.ToString()].Value.Equals("1"));
            if (item != null)
            {
                value = item[Templates.SearchBarFilterSettings.Fields.SettingValue] ?? string.Empty;
            }
            return value;
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "<Pending>")]
        public JsonResult Developments(string location = "", string price = "", string propertyType = "", string bedrooms = "", decimal longitude = decimal.Zero, decimal latitude = decimal.Zero, string boundaryEntityType = "", bool hasLocBoundary = true)
        {
            try
            {
                //from ajax call add new parameter for location
                //cookie to be manipulated in here
                var escapedLocation = SiteHtmlHelper.InputEscapedText(location, string.Empty, Foundation.BumbleBeeScSettings.Constants.Separators.Space);
                var escapedPrice = SiteHtmlHelper.InputEscapedText(price);
                var escapedPropertyType = SiteHtmlHelper.InputEscapedText(propertyType);
                var escapedNoOfBedrooms = SiteHtmlHelper.InputEscapedText(bedrooms);

                TempData[Constants.SearchResultsParameters.Location] = escapedLocation;
                TempData[Constants.SearchResultsParameters.Latitude] = latitude;
                TempData[Constants.SearchResultsParameters.Longitude] = longitude;
                TempData[Constants.SearchResultsParameters.BoundaryEntityType] = boundaryEntityType;
                TempData[Constants.SearchResultsParameters.Price] = escapedPrice;
                TempData[Constants.SearchResultsParameters.PropertyType] = escapedPropertyType;
                TempData[Constants.SearchResultsParameters.Bedrooms] = escapedNoOfBedrooms;

                if (!string.IsNullOrWhiteSpace(escapedLocation) && hasLocBoundary)
                {
                    _developmentsService.AddToSearchHistory(escapedLocation, escapedPrice, escapedPropertyType, escapedNoOfBedrooms,
                        latitude, longitude, boundaryEntityType);
                }

                var configuration = _developmentsService.GetDevelopmentsMapPinIcons();

                if (Request.IsAuthenticated)
                {
                    var userId = new Guid(_adb2CClaimsManager.GetUserIdFromClaims(ClaimsPrincipal.Current?.Claims));

                    var savedSearches = new SavedSearches()
                    {
                        UserId = userId,
                        Price = escapedPrice,
                        PropertyType = escapedPropertyType,
                        Bedrooms = SiteHtmlHelper.ConvertNumberFromString(escapedNoOfBedrooms),
                        SearchText = escapedLocation,
                        Latitude = latitude,
                        Longitude = longitude,
                        BoundaryEntityType = boundaryEntityType
                    };

                    var isAlreadySaved = _savedSearchesService.IsDataAlreadySaved(
                         savedSearches.UserId,
                         savedSearches.Price,
                         savedSearches.PropertyType,
                         savedSearches.Bedrooms.ToString(),
                         savedSearches.SearchText
                    );

                    var savedAlerts = false;
                    if (isAlreadySaved)
                    {
                        savedAlerts = _savedSearchesService.GetSavedEntryItem(savedSearches).Alerts;
                    }
                    if (isAlreadySaved && !savedAlerts)
                    {
                        configuration.SearchItemWasSaved = true;
                        configuration.SearchItemHasAlert = false;
                    }

                    if (savedAlerts)
                    {
                        configuration.SearchItemWasSaved = true;
                        configuration.SearchItemHasAlert = true;
                    }
                }

                var results = new DevelopmentsSearchResults
                {
                    Configuration = configuration,
                    Items = SearchDevelopments(escapedPrice, escapedPropertyType, escapedNoOfBedrooms)
                };

                KeepTempData();
                
                return JsonSuccess(results);
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(DevelopmentsSearchPageController));
                return JsonFailure();

            }
        }

        [HttpPost]
        public void SaveSearchAndAlert(string saveAndAlert, DevelopmentsSearchBar searchBarModel)
        {
            var urlSignInUser = ItemExtensions.GetPageUrlFromReferencedItem(Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectToSignIn, Foundation.BumbleBeeScSettings.Constants.Paths.SitePageUrlSettingsItem);
            var savedSearchUrl = ItemExtensions.GetPageUrlFromReferencedItem(Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterSave, Foundation.BumbleBeeScSettings.Constants.Paths.SitePageUrlSettingsItem);

            // if we have temp data for bing parameters use those (meaning the api call was called)
            searchBarModel = PopulateBingData(searchBarModel);

            try
            {
                _antiForgeryTokenValidator.ValidateAntiForgeryToken();
            }
            catch (HttpAntiForgeryException ex)
            {
                Log.Error(Constants.SessionSettings.SessionExpiredErrorMessage + ex.Message, ex, this);
                BuildCallbackFunction(searchBarModel, savedSearchUrl, urlSignInUser, saveAndAlert);
                return;
            }

            if (!ModelState.IsValid)
            {
                return;
            }

            switch (saveAndAlert)
            {
                case Constants.DevelopmentsSaveSearchesSettings.SaveAction:

                    if (Request.IsAuthenticated)
                    {
                        var savedModel = BuildSaveAndCreateAnAlert(searchBarModel, false);
                        ManageEntry(savedModel);
                        Response.Redirect(savedSearchUrl);
                    }
                    else
                    {
                        BuildCallbackFunction(searchBarModel, savedSearchUrl, urlSignInUser,
                            Constants.DevelopmentsSaveSearchesSettings.SaveAction);
                    }

                    break;
                case Constants.DevelopmentsSaveSearchesSettings.CreateAlert:

                    if (Request.IsAuthenticated)
                    {
                        var savedModel = BuildSaveAndCreateAnAlert(searchBarModel, true);
                        ManageEntry(savedModel);
                        Response.Redirect(savedSearchUrl);
                    }
                    else
                    {
                        BuildCallbackFunction(searchBarModel, savedSearchUrl, urlSignInUser,
                            Constants.DevelopmentsSaveSearchesSettings.CreateAlert);
                    }

                    break;
            }
        }

        [Authorize]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "<Pending>")]
        public ActionResult SaveSearchAndAlert(string url, string urlSignIn, string searchedLocation, string selectedPrice, string selectedPropertyType, string selectedNoOfBedrooms, decimal latitude, decimal longitude, string boundaryEntityType, string actOnIt)
        {
            var policyName = _adb2CClaimsManager.GetPreviousAction(ClaimsPrincipal.Current?.Claims);
            var profile = _adb2CClaimsManager.GetUserProfileFromClaims(ClaimsPrincipal.Current?.Claims);
            
            try
            {
                _userProfileService.SetUserProfile(policyName, profile);
            }
            catch (Exception ex)
            {
                Log.Error($"Error in External Callback with return url {url} - {ex.Message}", this);

                return Redirect(ItemExtensions.GetReturnUrlAfterException(Request.IsAuthenticated));
            }

            var savedSearches = new SavedSearches();
            if (!Request.IsAuthenticated)
            {
                return Redirect(urlSignIn);
            }
            savedSearches.Id = Guid.NewGuid();
            savedSearches.UserId = new Guid(_adb2CClaimsManager.GetUserIdFromClaims(ClaimsPrincipal.Current?.Claims));
            savedSearches.ContactId =
                new Guid(_adb2CClaimsManager.GetUserProfileFromClaims(ClaimsPrincipal.Current?.Claims).ContactId);
            savedSearches.SearchText = SiteHtmlHelper.InputEscapedText(searchedLocation, string.Empty, Foundation.BumbleBeeScSettings.Constants.Separators.Space);
            savedSearches.Price = SiteHtmlHelper.InputEscapedText(selectedPrice);
            savedSearches.PropertyType = SiteHtmlHelper.InputEscapedText(selectedPropertyType);
            savedSearches.Bedrooms = SiteHtmlHelper.ConvertNumberFromString(SiteHtmlHelper.InputEscapedText(selectedNoOfBedrooms));
            savedSearches.DateCreated = DateTime.Now;
            savedSearches.DateSentEmail = DateTime.Now;
            savedSearches.Latitude = latitude;
            savedSearches.Longitude = longitude;
            savedSearches.BoundaryEntityType = boundaryEntityType;

            switch (actOnIt)
            {
                case Constants.DevelopmentsSaveSearchesSettings.SaveAction:
                    savedSearches.Alerts = false;
                    ManageEntry(savedSearches);
                    break;
                case Constants.DevelopmentsSaveSearchesSettings.CreateAlert:
                    savedSearches.Alerts = true;
                    ManageEntry(savedSearches);
                    break;
            }

            return Redirect(url);
        }

        #region Build Search Results

        private IEnumerable<DevelopmentsSearchPageItem> SearchDevelopments(string price, string propertyType, string noOfBedrooms)
        {
            var query = new DevelopmentsSearchPageQuery
            {
                SelectedPrice = price,
                SelectedPropertyType = propertyType,
                SelectedBedroomNo = noOfBedrooms
            };

            return _developmentsSearchPageService.SearchDevelopmentsSearchPageItems(query);
        }

        private DevelopmentsSearchBar PopulateBingData(DevelopmentsSearchBar searchBarModel)
        {
            if (TempData.ContainsKey(Constants.SearchResultsParameters.Latitude))
            {
                searchBarModel.Latitude = (decimal?)TempData[Constants.SearchResultsParameters.Latitude] ?? decimal.Zero;
            }

            if (TempData.ContainsKey(Constants.SearchResultsParameters.Longitude))
            {
                searchBarModel.Longitude = (decimal?)TempData[Constants.SearchResultsParameters.Longitude] ?? decimal.Zero;
            }

            if (TempData.ContainsKey(Constants.SearchResultsParameters.BoundaryEntityType))
            {
                searchBarModel.BoundaryEntityType =
                    TempData[Constants.SearchResultsParameters.BoundaryEntityType] != null
                        ? TempData[Constants.SearchResultsParameters.BoundaryEntityType].ToString()
                        : string.Empty;
            }

            KeepTempData();
            
            return searchBarModel;
        }

        private DevelopmentsSearchBar PopulateSelectedFilters(DevelopmentsSearchBar model)
        {
            model.SelectedPrice = TempData[Constants.SearchResultsParameters.Price] != null
                ? TempData[Constants.SearchResultsParameters.Price].ToString()
                : string.Empty;
            model.SelectedPropertyType = TempData[Constants.SearchResultsParameters.PropertyType] != null
                ? TempData[Constants.SearchResultsParameters.PropertyType].ToString()
                : string.Empty;
            model.SelectedNoOfBedrooms = TempData[Constants.SearchResultsParameters.Bedrooms] != null
                ? TempData[Constants.SearchResultsParameters.Bedrooms].ToString()
                : string.Empty;

            KeepTempData();
            
            return model;
        }

        private void KeepTempData()
        {
            TempData.Keep(Constants.SearchResultsParameters.Location);
            TempData.Keep(Constants.SearchResultsParameters.Price);
            TempData.Keep(Constants.SearchResultsParameters.PropertyType);
            TempData.Keep(Constants.SearchResultsParameters.Bedrooms);
            TempData.Keep(Constants.SearchResultsParameters.Latitude);
            TempData.Keep(Constants.SearchResultsParameters.Longitude);
            TempData.Keep(Constants.SearchResultsParameters.BoundaryEntityType);
        }
        #endregion

        #region Build Save search/Create Alert
        private SavedSearches BuildSaveAndCreateAnAlert(DevelopmentsSearchBar searchBarModel, bool alerts)
        {
            var savedSearches = new SavedSearches
            {
                Id = Guid.NewGuid(),
                UserId = new Guid(_adb2CClaimsManager.GetUserIdFromClaims(ClaimsPrincipal.Current?.Claims)),
                ContactId = new Guid(_adb2CClaimsManager.GetUserProfileFromClaims(ClaimsPrincipal.Current?.Claims).ContactId),
                SearchText = SiteHtmlHelper.InputEscapedText(searchBarModel.SelectedLocation, string.Empty, Foundation.BumbleBeeScSettings.Constants.Separators.Space),
                Price = SiteHtmlHelper.InputEscapedText(searchBarModel.SelectedPrice),
                PropertyType = SiteHtmlHelper.InputEscapedText(searchBarModel.SelectedPropertyType),
                Bedrooms = SiteHtmlHelper.ConvertNumberFromString(SiteHtmlHelper.InputEscapedText(searchBarModel.SelectedNoOfBedrooms)),
                DateCreated = DateTime.Now,
                DateSentEmail = DateTime.Now,
                Alerts = alerts,
                Longitude = searchBarModel.Longitude,
                Latitude = searchBarModel.Latitude,
                BoundaryEntityType = searchBarModel.BoundaryEntityType
            };

            return savedSearches;
        }

        private void BuildCallbackFunction(DevelopmentsSearchBar searchBarModel, string savedSearchUrl, string urlSignInUser, string actionMade)
        {
            var callbackUrl = HttpUtility.UrlEncode(Url.Action("SaveSearchAndAlert", "DevelopmentsSearchPage",
                new
                {
                    url = savedSearchUrl,
                    urlSignIn = urlSignInUser,
                    searchedLocation = searchBarModel.SelectedLocation,
                    selectedPrice = searchBarModel.SelectedPrice,
                    selectedPropertyType = searchBarModel.SelectedPropertyType,
                    selectedNoOfBedrooms = searchBarModel.SelectedNoOfBedrooms,
                    latitude = searchBarModel.Latitude,
                    longitude = searchBarModel.Longitude,
                    boundaryEntityType = searchBarModel.BoundaryEntityType,
                    actOnIt = actionMade
                }));

            var redirectUri = $"/identity/externallogincallback?returnurl={callbackUrl}";

            HttpContext.GetOwinContext().Authentication
                .Challenge(new AuthenticationProperties { RedirectUri = redirectUri }, SignInPolicyId);
        }

        private void ManageEntry(SavedSearches savedSearches)
        {
            var isAlreadySaved = _savedSearchesService.IsDataAlreadySaved(savedSearches.UserId,
                 savedSearches.Price, savedSearches.PropertyType,
                savedSearches.Bedrooms.ToString(), savedSearches.SearchText);

            if (isAlreadySaved)
            {
                var savedData = _savedSearchesService.GetSavedEntryItem(savedSearches);

                if (savedData != null && savedSearches.Alerts && !savedData.Alerts)
                {
                    savedData.Alerts = savedSearches.Alerts;
                    if (savedSearches.Alerts)
                    {
                        savedData.DateSentEmail = DateTime.UtcNow;
                    }
                    _savedSearchesService.Update(savedData);
                    _developmentsService.SetFeedbackMessageSession(_savedSearchesService.IsSuccess);
                }
                else
                {
                    _developmentsService.SetFeedbackMessageSession();
                }
            }
            else
            {
                _savedSearchesService.Save(savedSearches);
                _developmentsService.SetFeedbackMessageSession(_savedSearchesService.IsSuccess);
            }
        }
        #endregion
    }
}