using BG.Feature.PageContent.Services;
using System.Web.Mvc;

namespace BG.Feature.PageContent.Controllers
{
    public class ShowcaseController : Controller
    {
        private readonly IShowcaseService _showcaseService;

        public ShowcaseController(IShowcaseService showcaseService)
        {
            _showcaseService = showcaseService;
        }

        public ActionResult ShowCase()
        {
            var model = _showcaseService.GetShowcaseCard();
            return View("~/Views/Feature/PageContent/Showcase.cshtml", model);
        }
    }
}