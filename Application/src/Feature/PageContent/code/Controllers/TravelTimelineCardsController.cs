using BG.Feature.PageContent.Services;
using System.Web.Mvc;

namespace BG.Feature.PageContent.Controllers
{
    public class TravelTimelineCardsController : Controller
    {
        private readonly ITravelTimelineCardsService _travelTimelineCardsService;

        public TravelTimelineCardsController(ITravelTimelineCardsService travelTimelineCardsService)
        {
            _travelTimelineCardsService = travelTimelineCardsService;
        }

        public ActionResult TravelTimelineCards()
        {
            var model = _travelTimelineCardsService.PopulateTravelTimelineCards();
            return View("~/Views/Feature/PageContent/TravelTimelineCards.cshtml", model);
        }
    }
}