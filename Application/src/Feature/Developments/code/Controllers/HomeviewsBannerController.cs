using BG.Feature.Developments.Services;
using System.Web.Mvc;

namespace BG.Feature.Developments.Controllers
{
    public class HomeviewsBannerController : Controller
    {
        private readonly IHomeviewsBannerService _homeviewsBannerService;

        public HomeviewsBannerController(IHomeviewsBannerService homeviewsBannerService)
        {
            _homeviewsBannerService = homeviewsBannerService;
        }

        public ActionResult GetHomeviewsBanner()
        {
            return View("~/Views/Feature/Developments/HomeviewsBanner.cshtml", _homeviewsBannerService.GetHomeviewsBanner());
        }
    }
}