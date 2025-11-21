using BG.Feature.Developments.Services;
using BG.Foundation.QueryStringsManager.Utils;
using System.Web.Mvc;

namespace BG.Feature.Developments.Controllers
{
    public class FindCallShareController : Controller
    {
        private readonly IFindCallShareService _findCallShareService;

        public FindCallShareController(IFindCallShareService findCallShareService)
        {
            _findCallShareService = findCallShareService;
        }

        public ActionResult FindCallShare()
        {
            var developmentId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.DevelopmentId);

            var model = _findCallShareService.PopulateFindCallShare(developmentId);
            return View("~/Views/Feature/Developments/FindCallShare.cshtml", model);
        }
    }
}