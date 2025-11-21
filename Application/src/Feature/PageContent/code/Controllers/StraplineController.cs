using BG.Feature.PageContent.Services;
using System.Web.Mvc;

namespace BG.Feature.PageContent.Controllers
{
    public class StraplineController : Controller
    {
        private readonly IStraplineService _straplineService;

        public StraplineController(IStraplineService straplineService)
        {
            _straplineService = straplineService;
        }

        public ActionResult GetStrapline()
        {
            var model = _straplineService.GetStraplineData();
            return View("~/Views/Feature/PageContent/Strapline.cshtml", model);
        }
    }
}