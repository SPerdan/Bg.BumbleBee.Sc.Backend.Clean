using BG.Foundation.Common.Services;
using Sitecore.Globalization;
using System.Web.Mvc;

namespace BG.Feature.MyHome.Controllers
{
    public class LanguageSwitcherController : Controller
    {
        private readonly ILanguageSwitcherService _switcherService;
        public LanguageSwitcherController(ILanguageSwitcherService switcherService)
        {
            _switcherService = switcherService;
        }

        public ActionResult GetLanguageSwitcher()
        {
            var switcherModel = _switcherService.GetLanguageSwitcher();

            if (switcherModel.IsActive)
            {
                return View("~/Views/Feature/MyHome/LanguageSwitcher.cshtml", switcherModel.Languages);
            }

            return new EmptyResult();
        }

        public ActionResult ChangeContextLanguage(string url, string language)
        {
            if (string.IsNullOrWhiteSpace(language))
            {
                return Redirect(url);
            }

            var isValidLang = Language.TryParse(language, out var lang);
            if (isValidLang)
            {
                _switcherService.SetMhpLanguageCookie(language);

                Sitecore.Context.SetLanguage(lang, true);
            }

            return Redirect(url);
        }
    }
}