using BG.Feature.PageContent.Services;
using System.Web.Mvc;

namespace BG.Feature.PageContent.Controllers
{
    public class SimpleContentCardsController : Controller
    {
        private readonly ISimpleContentCardsService _simpleContentCardService;

        public SimpleContentCardsController(ISimpleContentCardsService simpleContentCardService)
        {
            _simpleContentCardService = simpleContentCardService;
        }

        public ActionResult SimpleContentCards()
        {
            var model = _simpleContentCardService.GetSimpleContentCards();
            return View("~/Views/Feature/PageContent/SimpleContentCards.cshtml", model);
        }

        public ActionResult SimpleContentCard()
        {
            var model = _simpleContentCardService.GetSimpleContentCard();
            return View("~/Views/Feature/PageContent/SimpleContentCard.cshtml", model);
        }
    }
}