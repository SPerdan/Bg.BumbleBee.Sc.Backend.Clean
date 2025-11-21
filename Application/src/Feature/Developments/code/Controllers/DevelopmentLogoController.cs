using BG.Feature.Developments.Services;
using BG.Foundation.QueryStringsManager.Utils;
using System.Web.Mvc;

namespace BG.Feature.Developments.Controllers
{
    public class DevelopmentLogoController : Controller
    {
        private readonly IDevelopmentLogoService _developmentLogoService;
        public DevelopmentLogoController(IDevelopmentLogoService developmentLogoService)
        {
            _developmentLogoService = developmentLogoService;
        }

        // GET: DevelopmentLogo
        public ActionResult DevelopmentLogo()
        {
            var developmentId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.DevelopmentId);
            var model = _developmentLogoService.GetLogo(developmentId);

            return View("~/Views/Feature/Developments/DevelopmentLogo.cshtml", model);
        }
    }
}