using BG.Feature.Navigation.Services;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using System.Web.Mvc;

namespace BG.Feature.Navigation.Controllers
{
    public class TopNavigationController : Controller
    {
        private readonly INavigationService _navigationService;

        public TopNavigationController(INavigationService navigationService)
        {
            _navigationService = navigationService;
        }

        public ActionResult TopNavigation()
        {
            var model = _navigationService.GetPrimaryMenu();            
            return View("~/Views/Feature/Navigation/TopNavigation.cshtml", model);
        }

        public ActionResult TopNavigationImage()
        {
            var model = ItemExtensions.GetRenderingDataSourceItem();
            return View("~/Views/Feature/Navigation/TopNavigationImage.cshtml", model);
        }

        public ActionResult GetBreadcrumbs()
        {
            var model = _navigationService.MapBreadcrumbItems();
            return View("~/Views/Feature/Navigation/Breadcrumbs.cshtml", model);
        }

        public ActionResult TopNavigationIcon()
        {
            return View("~/Views/Feature/Navigation/TopNavigationIcon.cshtml");
        }

        public ActionResult TopNavigationProfileIcon()
        {
            var model = _navigationService.GetMyHomeIconItem();
            return View("~/Views/Feature/Navigation/TopNavigationProfileIcon.cshtml", model);
        }
    }
}
