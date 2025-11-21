using BG.Feature.Brand.Services;
using System.Web.Mvc;

namespace BG.Feature.Brand.Controllers
{
    public class AnchorNavigationController : Controller
    {
        private readonly IAnchorNavigationService _anchorNavigationService;

        public AnchorNavigationController(IAnchorNavigationService anchorNavigationService)
        {
            _anchorNavigationService = anchorNavigationService;
        }
        // GET: AnchorNavigation
        public ActionResult GetAnchorNavigation()
        {
            var model = _anchorNavigationService.MapSitecoreItems();

            return View("~/Views/Feature/Brand/AnchorNavigation.cshtml", model);
        }
    }
}