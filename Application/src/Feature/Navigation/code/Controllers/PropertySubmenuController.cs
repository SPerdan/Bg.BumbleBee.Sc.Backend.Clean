using BG.Feature.Navigation.Models;
using BG.Feature.Navigation.Services;
using BG.Foundation.ADB2C.Manager;
using BG.Foundation.EntityFramework.Services;
using BG.Foundation.QueryStringsManager.Utils;
using Sitecore.Data;
using System;
using System.Security.Claims;
using System.Web.Mvc;

namespace BG.Feature.Navigation.Controllers
{
    public class PropertySubmenuController : Controller
    {
        private readonly IPropertySubMenuService _propertySubMenuService;
        private readonly IDevelopmentSubMenuService _developmentSubMenuService;
        private readonly ISavedFavoritesService _savedFavoritesService;
        private readonly IAdb2CClaimsManager _adb2CClaimsManager;

        public PropertySubmenuController(IPropertySubMenuService propertySubMenuService, ISavedFavoritesService savedFavoritesService,
            IAdb2CClaimsManager adb2CClaimsManager, IDevelopmentSubMenuService developmentSubMenuService)
        {
            _propertySubMenuService = propertySubMenuService;
            _savedFavoritesService = savedFavoritesService;
            _adb2CClaimsManager = adb2CClaimsManager;
            _developmentSubMenuService = developmentSubMenuService;
        }
        // GET: PropertySubmenu
        public ActionResult GenerateMenu()
        {
            PropertySubMenuNavigationModel model = null;

            var developmentId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.DevelopmentId);
            var propertyId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.PropertyId);

            if (!string.IsNullOrEmpty(developmentId) && ShortID.TryParse(developmentId, out var developmentShortId) && ShortID.TryParse(propertyId, out var propertyPageId))
            {
                model = _propertySubMenuService.GetPropertyMenuModel(developmentShortId.ToString(), propertyPageId.ToID());
            }

            var isDevelopmentType = !string.IsNullOrEmpty(developmentId) || !string.IsNullOrEmpty(propertyId);

            if (isDevelopmentType && Request != null && Request.IsAuthenticated && Sitecore.Context.PageMode.IsNormal)
            {
                var claimUserId = new Guid(_adb2CClaimsManager.GetUserIdFromClaims(ClaimsPrincipal.Current?.Claims));
                if (model != null && _savedFavoritesService.IsDataAlreadySaved(claimUserId, null, null, _developmentSubMenuService.GetPropertyItemData(Sitecore.Context.Item, propertyId)))
                {
                    model.IsEntrySaved = true;
                }
            }

            return View("~/Views/Feature/Navigation/PropertySubMenu.cshtml", model);
        }
    }
}