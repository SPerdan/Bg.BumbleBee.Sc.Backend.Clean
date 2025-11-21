using BG.Feature.PageContent.Services;
using System.Web.Mvc;

namespace BG.Feature.PageContent.Controllers
{
    public class MarketingMediaCardController : Controller
    {
        private readonly IMarketingMediaCardService _marketingMediaCardService;

        public MarketingMediaCardController(IMarketingMediaCardService marketingMediaCardService)
        {
            _marketingMediaCardService = marketingMediaCardService;
        }

        public ActionResult GetMarketingMediaCards()
        {
            var model = _marketingMediaCardService.GetMarketingMediaCardsData();
            return View("~/Views/Feature/PageContent/MarketingMediaCard.cshtml", model);
        }
    }
}