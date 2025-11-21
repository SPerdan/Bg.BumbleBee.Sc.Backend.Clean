using BG.Feature.Navigation.Services;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using System.Web.Mvc;

namespace BG.Feature.Navigation.Controllers
{
    public class FooterController : Controller
    {
        private readonly INavigationService _navigationService;

        public FooterController(INavigationService navigationService)
        {
            _navigationService = navigationService;
        }

        // GET: Footer
        public ActionResult GetFooter()
        {
            var model = ItemExtensions.GetRenderingDataSourceItem();
            return View("~/Views/Feature/Navigation/FooterRendering.cshtml", model);
        }

        public ActionResult GetFooterMicrosite()
        {
            var model = ItemExtensions.GetRenderingDataSourceItem();
            return View("~/Views/Feature/Navigation/FooterMicrositeRendering.cshtml", model);
        }

        public ActionResult GetFooterNavigation()
        {
            var model = _navigationService.GetPrimaryMenu();
            return View("~/Views/Feature/Navigation/FooterNavigationRendering.cshtml", model);
        }

        public ActionResult GetFooterSocialLinks()
        {
            var model = ItemExtensions.GetRenderingDataSourceItem();
            return View("~/Views/Feature/Navigation/FooterSocialLinks.cshtml", model);
        }
    }
}