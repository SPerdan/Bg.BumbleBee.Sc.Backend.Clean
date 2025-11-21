using BG.Feature.MyHomePlus.Services;
using BG.Foundation.QueryStringsManager.Utils;
using Sitecore;
using System.Web.Mvc;

namespace BG.Feature.MyHomePlus.Controllers
{
    public class MhpDevelopmentController : Controller
    {
        private readonly IMhpDevelopmentsService _mhpDevelopmentsService;

        public MhpDevelopmentController(IMhpDevelopmentsService mhpDevelopmentsService)
        {
            _mhpDevelopmentsService = mhpDevelopmentsService;
        }
        public ActionResult GetDevelopmentTheme()
        {
            var siteCode = QueryStringsHelper.RequestQueryString(WebsiteQueryStrings.SiteCode.Description())
                .RemoveSpecialCharacters(true);

            var developmentTheme = _mhpDevelopmentsService.GetDevelopmentTheme(Context.Item, siteCode);

            return View("~/Views/Feature/MyHomePlus/MhpDevelopmentTheme.cshtml", developmentTheme);
        }
        public ActionResult GetDevelopmentLogo()
        {
            var developmentLogo = _mhpDevelopmentsService.GetLogo(Context.Item, Foundation.BaseTemplates.Templates.DevelopmentLogo.Fields.DevelopmentLogo);
            return View("~/Views/Feature/MyHomePlus/Logo.cshtml", developmentLogo);
        }

        public ActionResult GetHero()
        {
            return View("~/Views/Feature/MyHomePlus/Hero.cshtml", Context.Item);
        }

        public ActionResult GetMobileLogo()
        {
            var logo = _mhpDevelopmentsService.GetLogo(Context.Item, Foundation.BaseTemplates.Templates.MobileDevelopmentLogo.Fields.MobileDevelopmentLogo);
            return View("~/Views/Feature/MyHomePlus/MobileLogo.cshtml", logo);
        }
    }
}