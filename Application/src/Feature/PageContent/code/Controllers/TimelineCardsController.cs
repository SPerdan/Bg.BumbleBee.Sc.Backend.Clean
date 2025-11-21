using BG.Feature.PageContent.Services;
using System.Web.Mvc;

namespace BG.Feature.PageContent.Controllers
{
    public class TimelineCardsController : Controller
    {
        private readonly ITimelineCardsService _timelineCardsService;

        public TimelineCardsController(ITimelineCardsService timelineCardsService)
        {
            _timelineCardsService = timelineCardsService;
        }

        public ActionResult TimelineCards()
        {
            var model = _timelineCardsService.PopulateTimelineCards();
            return View("~/Views/Feature/PageContent/TimelineCards.cshtml", model);
        }
    }
}