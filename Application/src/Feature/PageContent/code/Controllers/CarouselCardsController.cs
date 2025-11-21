using BG.Feature.PageContent.Services;
using System.Web.Mvc;

namespace BG.Feature.PageContent.Controllers
{
    public class CarouselCardsController : Controller
    {
        private readonly ICarouselCardsService _carouselCardsService;

        public CarouselCardsController(ICarouselCardsService carouselCardsService)
        {
            _carouselCardsService = carouselCardsService;
        }

        public ActionResult CarouselCards()
        {
            var model = _carouselCardsService.PopulateCarouselCards();
            return View("~/Views/Feature/PageContent/CarouselCards.cshtml", model);
        }
    }
}