using BG.Feature.PageContent.Services;
using System.Web.Mvc;

namespace BG.Feature.PageContent.Controllers
{
    public class StatisticsComponentController : Controller
    {
        private readonly IStatisticsComponentService _statisticsComponentService;

        public StatisticsComponentController(IStatisticsComponentService statisticsComponentService)
        {
            _statisticsComponentService = statisticsComponentService;
        }

        public ActionResult StatisticsComponent()
        {
            var model = _statisticsComponentService.MapSitecoreItems();
            return View("~/Views/Feature/PageContent/StatisticsComponent.cshtml", model);
        }
    }
}