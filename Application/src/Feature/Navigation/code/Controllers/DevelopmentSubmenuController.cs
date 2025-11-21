using BG.Feature.Navigation.Models;
using BG.Feature.Navigation.Services;
using System.Security.Claims;
using System;
using System.Web.Mvc;
using BG.Foundation.ADB2C.Manager;
using BG.Foundation.EntityFramework.Services;
using BG.Foundation.QueryStringsManager.Utils;

namespace BG.Feature.Navigation.Controllers
{
    public class DevelopmentSubmenuController : Controller
    {
        readonly IDevelopmentSubMenuService _developmentSubMenuService;
        private readonly ISavedFavoritesService _savedFavoritesService;
        private readonly IAdb2CClaimsManager _adb2CClaimsManager;

        public DevelopmentSubmenuController(IDevelopmentSubMenuService developmentSubMenuService, ISavedFavoritesService savedFavoritesService,
            IAdb2CClaimsManager adb2CClaimsManager)
        {
            _developmentSubMenuService = developmentSubMenuService;
            _savedFavoritesService = savedFavoritesService;
            _adb2CClaimsManager = adb2CClaimsManager;
        }
        // GET: DevelopmentSubmenu
        public ActionResult GenerateMenu()
        {
            var propertyId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.PropertyId);

            DevelopmentSubMenuNavigationModel model = _developmentSubMenuService.GetDevelopmentMenuModel(Sitecore.Context.Item);

            if (Request.IsAuthenticated && Sitecore.Context.PageMode.IsNormal)
            {
                var claimUserId = new Guid(_adb2CClaimsManager.GetUserIdFromClaims(ClaimsPrincipal.Current?.Claims));
                if (_savedFavoritesService.IsDataAlreadySaved(claimUserId, _developmentSubMenuService.GetDevelopmentItemData(Sitecore.Context.Item), _developmentSubMenuService.GetPhaseItemData(Sitecore.Context.Item), _developmentSubMenuService.GetPropertyItemData(Sitecore.Context.Item, propertyId)))
                {
                    model.IsEntrySaved = true;
                }
            }

            return View("~/Views/Feature/Navigation/DevelopmentSubMenu.cshtml", model);
        }
    }
}