using BG.Feature.Developments.Models;
using BG.Feature.Developments.Services;
using BG.Foundation.ADB2C.Manager;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Common.Services;
using BG.Foundation.EntityFramework.Models;
using BG.Foundation.EntityFramework.Services;
using BG.Foundation.QueryStringsManager.Utils;
using BG.Foundation.Utilities.Validators;
using Microsoft.Owin.Security;
using Sitecore.Diagnostics;
using System;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;

namespace BG.Feature.Developments.Controllers
{
    [RoutePrefix("api")]
    public class QuickAccessMenuController : Controller
    {
        private static readonly string SignInPolicyId = Sitecore.Configuration.Settings.GetSetting(Foundation.ADB2C.Constants.SignInPolicy.SignInPolicySetting);
        private readonly IQuickAccessMenuService _quickAccessMenuService;
        private readonly ISavedFavoritesService _savedFavoritesService;
        private readonly IAdb2CClaimsManager _adb2CClaimsManager;
        private readonly IDevelopmentsService _developmentsService;
        private readonly IAntiForgeryTokenValidator _antiForgeryTokenValidator;
        private readonly IUserProfileService _userProfileService;

        public QuickAccessMenuController(IQuickAccessMenuService quickAccessMenuService,
            ISavedFavoritesService savedFavoritesService,
            IAdb2CClaimsManager adb2CClaimsManager,
            IDevelopmentsService developmentsService,
            IAntiForgeryTokenValidator antiForgeryTokenValidator,
            IUserProfileService userProfileService)
        {
            _quickAccessMenuService = quickAccessMenuService;
            _savedFavoritesService = savedFavoritesService;
            _adb2CClaimsManager = adb2CClaimsManager;
            _developmentsService = developmentsService;
            _antiForgeryTokenValidator = antiForgeryTokenValidator;
            _userProfileService = userProfileService;
        }

        public ActionResult QuickAccessMenu()
        {
            var propertyId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.PropertyId);

            var model = _quickAccessMenuService.GetDevelopmentsCurrentData(propertyId);

            var isDevelopmentType = !string.IsNullOrEmpty(model.DevelopmentId) || !string.IsNullOrEmpty(model.PhaseId)
                                                                               || !string.IsNullOrEmpty(model.PropertyId);

            if (isDevelopmentType && Request.IsAuthenticated && Sitecore.Context.PageMode.IsNormal)
            {
                var claimUserId = new Guid(_adb2CClaimsManager.GetUserIdFromClaims(ClaimsPrincipal.Current?.Claims));
                if (_savedFavoritesService.IsDataAlreadySaved(claimUserId, model.DevelopmentId, model.PhaseId, model.PropertyId))
                {
                    model.IsEntrySaved = true;
                }
            }
            return View("~/Views/Feature/Developments/QuickAccessMenu.cshtml", model);
        }

        [Route("quickaccessmenu")]
        [HttpPost]
        public void SaveOrRemove(QuickAccessMenu quickMenuModel, string saveToFavorites)
        {
            try
            {
                _antiForgeryTokenValidator.ValidateAntiForgeryToken();
            }
            catch (HttpAntiForgeryException ex)
            {
                Log.Error(Constants.SessionSettings.SessionExpiredErrorMessage + ex.Message, ex, this);
                CheckTheAssetAndBuildCallback(quickMenuModel);
                return;
            }

            var savedFavoritesUrl = quickMenuModel.SavedFavoritesUrl;
            var urlSignInUser = quickMenuModel.SignInUrl;
            var isDevelopmentType = !string.IsNullOrWhiteSpace(quickMenuModel.DevelopmentId) || !string.IsNullOrWhiteSpace(quickMenuModel.PhaseId)
                                                                                        || !string.IsNullOrWhiteSpace(quickMenuModel.PropertyId);
            if (!ModelState.IsValid)
            {
                return;
            }

            if (!isDevelopmentType && !string.IsNullOrEmpty(urlSignInUser))
            {
                Response.Redirect(urlSignInUser);
                return;
            }

            if (!Request.IsAuthenticated)
            {
                CheckTheAssetAndBuildCallback(quickMenuModel);
                return;
            }

            // Active tab panel visibility control
            string tabHashValue = "";
            if (!string.IsNullOrWhiteSpace(quickMenuModel.DevelopmentId))
            {
                tabHashValue = Constants.SavedFavoritesList.tabHashValueDev;
            }

            if (!string.IsNullOrWhiteSpace(quickMenuModel.PhaseId))
            {
                tabHashValue = Constants.SavedFavoritesList.tabHashValuePhase;
            }

            if (!string.IsNullOrWhiteSpace(quickMenuModel.PropertyId))
            {
                tabHashValue = Constants.SavedFavoritesList.tabHashValueProp;
            }

            switch (saveToFavorites)
            {
                case Constants.QuickMenuSaveSettings.SaveAction:
                    var savedFavorites = BuildSaveAFavoriteModel(quickMenuModel);
                    _savedFavoritesService.Save(savedFavorites);
                    _developmentsService.SetFeedbackMessageSession(_savedFavoritesService.IsSuccess);
                    Response.Redirect(string.IsNullOrWhiteSpace(tabHashValue) ? savedFavoritesUrl : savedFavoritesUrl + tabHashValue);

                    break;

                case Constants.QuickMenuSaveSettings.RemoveAction:
                    RemoveRequestedDevelopment(quickMenuModel);
                    _developmentsService.SetFeedbackMessageSession(_savedFavoritesService.IsSuccess);

                    Response.Redirect(Request.UrlReferrer != null
                                        ? Request.UrlReferrer.PathAndQuery
                                        : savedFavoritesUrl);

                    break;
            }
        }

        [Route("savedfavoritescallback")]
        [Authorize]
        //id= development/phase/property Id
        public ActionResult SavedFavoritesCallback(string url, string id, string isDevelopment, string isPhase, string isProperty, string urlSignIn)
        {
            var savedFavorites = new SavedFavorites();
            string tabHashValue = "";

            if (!Request.IsAuthenticated)
            {
                return Redirect(urlSignIn);
            }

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

            savedFavorites.Id = Guid.NewGuid();
            savedFavorites.UserId = new Guid(_adb2CClaimsManager.GetUserIdFromClaims(ClaimsPrincipal.Current?.Claims));
            if (!string.IsNullOrEmpty(id))
            {
                if (Convert.ToBoolean(isDevelopment))
                {
                    savedFavorites.DynamicsDevelopmentId = id;
                    tabHashValue = Constants.SavedFavoritesList.tabHashValueDev;
                }

                if (Convert.ToBoolean(isPhase))
                {
                    savedFavorites.DynamicsPhaseId = id;
                    tabHashValue = Constants.SavedFavoritesList.tabHashValuePhase;
                }

                if (Convert.ToBoolean(isProperty))
                {
                    savedFavorites.DynamicsPropertyId = id;
                    tabHashValue = Constants.SavedFavoritesList.tabHashValueProp;
                }
            }

            savedFavorites.SavedDate = DateTime.Now;

            _savedFavoritesService.Save(savedFavorites);
            _developmentsService.SetFeedbackMessageSession(_savedFavoritesService.IsSuccess);

            return Redirect(string.IsNullOrWhiteSpace(tabHashValue) ? url : url + tabHashValue);
        }

        #region Build SavedFavorites

        private SavedFavorites BuildSaveAFavoriteModel(QuickAccessMenu quickMenuModel)
        {
            var savedFavorites = new SavedFavorites()
            {
                Id = Guid.NewGuid(),
                UserId = new Guid(
                    _adb2CClaimsManager.GetUserIdFromClaims(ClaimsPrincipal.Current?.Claims)),
                SavedDate = DateTime.Now
            };

            if (!string.IsNullOrEmpty(quickMenuModel.DevelopmentId))
            {
                savedFavorites.DynamicsDevelopmentId = quickMenuModel.DevelopmentId;
            }

            if (!string.IsNullOrEmpty(quickMenuModel.PhaseId))
            {
                savedFavorites.DynamicsPhaseId = quickMenuModel.PhaseId;
            }

            if (!string.IsNullOrEmpty(quickMenuModel.PropertyId))
            {
                savedFavorites.DynamicsPropertyId = quickMenuModel.PropertyId;
            }

            return savedFavorites;
        }

        private void CheckTheAssetAndBuildCallback(QuickAccessMenu quickMenuModel)
        {
            var itemId = string.Empty;
            var isDevelopmentId = false;
            var isPhaseId = false;
            var isPropertyId = false;

            if (!string.IsNullOrEmpty(quickMenuModel.DevelopmentId))
            {
                itemId = quickMenuModel.DevelopmentId;
                isDevelopmentId = true;
            }

            if (!string.IsNullOrEmpty(quickMenuModel.PhaseId))
            {
                itemId = quickMenuModel.PhaseId;
                isPhaseId = true;
            }

            if (!string.IsNullOrEmpty(quickMenuModel.PropertyId))
            {
                itemId = quickMenuModel.PropertyId;
                isPropertyId = true;
            }

            BuildCallbackFunction(itemId, isDevelopmentId, isPhaseId, isPropertyId, quickMenuModel.SavedFavoritesUrl, quickMenuModel.SignInUrl);
        }

        private void BuildCallbackFunction(string itemId, bool isDevelopmentId, bool isPhaseId, bool isPropertyId, string savedFavoritesUrl, string urlSignInUser)
        {
            var callbackUrl = HttpUtility.UrlEncode(Url.Action("SavedFavoritesCallback", "QuickAccessMenu",
                new
                {
                    id = itemId,
                    url = savedFavoritesUrl,
                    isDevelopment = isDevelopmentId,
                    isPhase = isPhaseId,
                    isProperty = isPropertyId,
                    urlSignIn = urlSignInUser
                }));
            var redirectUri = $"/identity/externallogincallback?returnurl={callbackUrl}";

            HttpContext.GetOwinContext().Authentication
                .Challenge(new AuthenticationProperties { RedirectUri = redirectUri }, SignInPolicyId);
        }

        private void RemoveRequestedDevelopment(QuickAccessMenu quickMenuModel)
        {
            var userId = new Guid(_adb2CClaimsManager.GetUserIdFromClaims(ClaimsPrincipal.Current?.Claims));

            if (!string.IsNullOrEmpty(quickMenuModel.DevelopmentId))
            {
                _savedFavoritesService.Remove(userId, quickMenuModel.DevelopmentId, Foundation.BumbleBeeScSettings.Constants.SavedFavoritePropertiesTypes.Development);
            }

            if (!string.IsNullOrEmpty(quickMenuModel.PhaseId))
            {
                _savedFavoritesService.Remove(userId, quickMenuModel.PhaseId, Foundation.BumbleBeeScSettings.Constants.SavedFavoritePropertiesTypes.Phase);
            }

            if (!string.IsNullOrEmpty(quickMenuModel.PropertyId))
            {
                _savedFavoritesService.Remove(userId, quickMenuModel.PropertyId, Foundation.BumbleBeeScSettings.Constants.SavedFavoritePropertiesTypes.Property);
            }
        }

        #endregion
    }
}
