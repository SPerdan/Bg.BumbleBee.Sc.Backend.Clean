using System.Web.Mvc;
using BG.Feature.PageContent.Services;

namespace BG.Feature.PageContent.Controllers
{
    public class HomeviewWidgetController : Controller
    {
        private readonly IHomeviewWidgetService _homeviewWidgetService;

        public HomeviewWidgetController(IHomeviewWidgetService homeviewWidgetService)
        {
            _homeviewWidgetService = homeviewWidgetService;
        }

        public ActionResult GetScript()
        {
            var model = _homeviewWidgetService.GetIHomeviewWidgetScript();
            return View("~/Views/Feature/PageContent/HomeviewWidget.cshtml", model);
        }
    }
}