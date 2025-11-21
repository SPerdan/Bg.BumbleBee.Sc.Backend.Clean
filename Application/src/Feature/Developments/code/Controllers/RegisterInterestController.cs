using BG.Feature.Developments.Services;
using BG.Foundation.QueryStringsManager.Utils;
using System.Web.Mvc;

namespace BG.Feature.Developments.Controllers
{
    public class RegisterInterestController : Controller
    {
        private readonly IRegisterInterestService _registerInterestService;
        public RegisterInterestController(IRegisterInterestService registerInterestService)
        {
            _registerInterestService = registerInterestService;
        }
        // GET: RegisterInterestForm
        public ActionResult RegisterInterestForm()
        {
            var developmentId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.DevelopmentId);
            var propertyId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.PropertyId);

            var model = _registerInterestService.GetRegisterInterestForm(developmentId, propertyId);

            return View("~/Views/Feature/Developments/RegisterInterestForm.cshtml", model);
        }
    }
}