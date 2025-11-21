using BG.Feature.MyHome.Services;
using BG.Foundation.ADB2C.Manager;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Common.CustomAttributes;
using BG.Foundation.Common.Services;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.EntityFramework.Models;
using BG.Foundation.JsonResults.Controllers;
using BG.Foundation.JsonResults.CustomAttributes;
using BG.Foundation.SessionManager.Services;
using BG.Foundation.Utilities.Extensions;
using BG.Foundation.Utilities.Validators;
using Microsoft.Owin.Security;
using Sitecore.Diagnostics;
using System;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;

namespace BG.Feature.MyHome.Controllers
{
    public class SearchHistoryController : JsonController
    {
        private readonly ISearchHistoryService _searchHistoryService;
        private readonly ISessionManagerService _operationStatusService;
        private readonly IAdb2CClaimsManager _adb2CClaimsManager;
        private readonly IAntiForgeryTokenValidator _antiForgeryTokenValidator;
        private readonly IUserProfileService _userProfileService;

        private static readonly string SignInPolicyId = Sitecore.Configuration.Settings.GetSetting(Foundation.ADB2C.Constants.SignInPolicy.SignInPolicySetting);

        public SearchHistoryController(
            ISearchHistoryService searchHistoryService,
            ISessionManagerService operationStatusService,
            IAdb2CClaimsManager adb2CClaimsManager,
            IAntiForgeryTokenValidator antiForgeryTokenValidator,
            IUserProfileService userProfileService)
        {
            _searchHistoryService = searchHistoryService;
            _operationStatusService = operationStatusService;
            _adb2CClaimsManager = adb2CClaimsManager;
            _antiForgeryTokenValidator = antiForgeryTokenValidator;
            _userProfileService = userProfileService;
        }

        [CustomAuthorize]
        public ActionResult SearchHistoryResults()
        {
            return View("~/Views/Feature/MyHome/SearchHistory.cshtml");
        }

        [ApiAuthorize]
        [Route("api/searchhistory")]
        [HttpGet]
        public JsonResult SearchHistory(string searchPageUrl = "", string type = "")
        {
            var errorMessage = DictionaryHelper.Dictionary("/SearchDataError",
                Constants.SavedSearchesAndSearchHistory.ErrorMsgWhenRetrievingData);
            try
            {
                switch (type)
                {
                    case Constants.SavedSearchesAndSearchHistory.SearchHistoryType:
                        return JsonSuccess(_searchHistoryService.GetSearchHistory(searchPageUrl));

                    case Constants.SavedSearchesAndSearchHistory.SavedSearchType:
                        return JsonSuccess(_searchHistoryService.GetSavedSearches(searchPageUrl));
                }

                return JsonFailure(errorMessage);
            }
            catch (Exception ex)
            {
                Log.Error($"{errorMessage}: {ex.Message}", ex, typeof(SearchHistoryController));
                return JsonFailure(errorMessage);
            }
        }

        [ApiAuthorize]
        [Route("api/deletesavedsearch")]
        [HttpDelete]
        public JsonResult DeleteSavedSearch(string id)
        {
            try
            {
                _searchHistoryService.DeleteSavedSearch(id);
                var successMessage = _operationStatusService.GetPositiveMessage();

                return JsonSuccess(id, successMessage);
            }
            catch (Exception ex)
            {
                var errorMessage = _operationStatusService.GetNegativeMessage();
                Log.Error($"{errorMessage}: {ex.Message}", ex, typeof(SearchHistoryController));
                return this.JsonFailure(errorMessage);
            }
        }

        [ApiAuthorize]
        [Route("api/searchhistory")]
        [HttpDelete]
        public JsonResult ClearSearchHistory(string type)
        {
            var errorMessage = _operationStatusService.GetNegativeMessage();
            try
            {
                if (!_searchHistoryService.ClearSearchHistoryData(type.ToLower()))
                {
                    return JsonFailure(errorMessage);
                }

                var successMessage = _operationStatusService.GetPositiveMessage();
                return JsonSuccess(string.Empty, successMessage);
            }
            catch (Exception ex)
            {
                Log.Error($"{errorMessage}: {ex.Message}", ex, typeof(SearchHistoryController));
                return JsonFailure(errorMessage);
            }
        }

        [ApiAuthorize]
        [Route("api/searchhistory")]
        [HttpPost]
        public JsonResult SaveSearch(string location, string bedrooms, string price, decimal latitude, decimal longitude, string boundaryEntityType, string propertyType = Constants.SavedSearchesAndSearchHistory.DefaultValueWhenAllOptionIsSelected)
        {
            try
            {
                bedrooms = _searchHistoryService.ReplaceValues(
                                                    bedrooms,
                                                    Constants.SavedSearchesAndSearchHistory.BedroomsTypeStudio,
                                                    Constants.SavedSearchesAndSearchHistory.BedroomsTypeStudioValue
                                                );

                bedrooms = _searchHistoryService.ReplaceValues(
                                                    bedrooms,
                                                    Constants.SavedSearchesAndSearchHistory.DefaultValueWhenAllOptionIsSelected,
                                                    string.Empty
                                                );

                price = _searchHistoryService.ReplaceValues(
                                                    price,
                                                    Constants.SavedSearchesAndSearchHistory.DefaultValueWhenAllOptionIsSelected,
                                                    string.Empty
                                                );

                propertyType = _searchHistoryService.ReplaceValues(
                                                    propertyType,
                                                    Constants.SavedSearchesAndSearchHistory.DefaultValueWhenAllOptionIsSelected,
                                                    string.Empty
                                                );

                var userId = _searchHistoryService.GetUserId();
                var contactId = _searchHistoryService.GetContactId();

                var savedSearches = new SavedSearches()
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    ContactId = contactId,
                    SearchText = SiteHtmlHelper.InputEscapedText(location),
                    Price = SiteHtmlHelper.InputEscapedText(price),
                    PropertyType = SiteHtmlHelper.InputEscapedText(propertyType),
                    Bedrooms = SiteHtmlHelper.ConvertNumberFromString(SiteHtmlHelper.InputEscapedText(bedrooms)),
                    DateCreated = DateTime.Now,
                    Alerts = false,
                    Longitude = longitude,
                    Latitude = latitude,
                    BoundaryEntityType = SiteHtmlHelper.InputEscapedText(boundaryEntityType)
                };

                _searchHistoryService.SaveSearch(savedSearches);

                var successMessage = _operationStatusService.GetPositiveMessage();
                return JsonSuccess(string.Empty, successMessage);
            }
            catch (Exception ex)
            {
                var errorMessage = _operationStatusService.GetNegativeMessage();
                Log.Error($"{errorMessage}: {ex.Message}", ex, typeof(SearchHistoryController));
                return JsonFailure(errorMessage);
            }
        }

        [ApiAuthorize]
        [Route("api/managealert")]
        [HttpPost]
        public JsonResult ManageAlert(string id, bool isAlert)
        {
            try
            {
                _searchHistoryService.ManageAlertById(id, isAlert);

                var successMessage = _operationStatusService.GetPositiveMessage();
                return JsonSuccess(string.Empty, successMessage);
            }
            catch (Exception ex)
            {
                var errorMessage = _operationStatusService.GetNegativeMessage();
                Log.Error($"{errorMessage}: {ex.Message}", ex, typeof(SearchHistoryController));
                return JsonFailure(errorMessage);
            }
        }

        [Authorize]
        public ActionResult ManageAlertGet(string url, string urlSignIn, string id, bool isAlert, bool isDelete)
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

            if (!Request.IsAuthenticated)
            {
                return Redirect(urlSignIn);
            }

            if (isDelete)
            {
                _searchHistoryService.DeleteSavedSearch(id);
            }
            else
            {
                _searchHistoryService.ManageAlertById(id, isAlert);
            }

            return Redirect(url);
        }

        [HttpGet]
        public void ManageAlertViaGet(string id, bool isAlert)
        {
            var urlSignInUser = ItemExtensions.GetPageUrlFromReferencedItem(Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectToSignIn, Foundation.BumbleBeeScSettings.Constants.Paths.SitePageUrlSettingsItem);
            var savedSearchUrl = ItemExtensions.GetPageUrlFromReferencedItem(Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterSave, Foundation.BumbleBeeScSettings.Constants.Paths.SitePageUrlSettingsItem);

            if (Request.IsAuthenticated)
            {
                _searchHistoryService.ManageAlertById(id, isAlert);
                Response.Redirect(savedSearchUrl);
            }
            else
            {
                BuildCallbackFunction(id, isAlert, false, savedSearchUrl, urlSignInUser);
            }
        }

        [HttpGet]
        public void DeleteSearch(string id)
        {
            var urlSignInUser = ItemExtensions.GetPageUrlFromReferencedItem(Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectToSignIn, Foundation.BumbleBeeScSettings.Constants.Paths.SitePageUrlSettingsItem);
            var savedSearchUrl = ItemExtensions.GetPageUrlFromReferencedItem(Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterSave, Foundation.BumbleBeeScSettings.Constants.Paths.SitePageUrlSettingsItem);

            if (Request.IsAuthenticated)
            {
                _searchHistoryService.ManageAlertById(id, true);
                Response.Redirect(savedSearchUrl);
            }
            else
            {
                BuildCallbackFunction(id, false, true, savedSearchUrl, urlSignInUser);
            }
        }

        private void BuildCallbackFunction(string id, bool isAlert, bool isDelete, string savedSearchUrl, string urlSignInUser)
        {
            var callbackUrl = HttpUtility.UrlEncode(Url.Action("ManageAlertGet", "SearchHistory",
                new
                {
                    url = savedSearchUrl,
                    urlSignIn = urlSignInUser,
                    id = id,
                    isAlert = isAlert,
                    isDelete = isDelete
                }));

            var redirectUri = $"/identity/externallogincallback?returnurl={callbackUrl}";

            HttpContext.GetOwinContext().Authentication
                .Challenge(new AuthenticationProperties { RedirectUri = redirectUri }, SignInPolicyId);
        }
    }
}