using BG.Feature.Developments.Models;
using BG.Feature.Developments.Services;
using BG.Foundation.QueryStringsManager.Utils;
using Sitecore.Data;
using System.Web.Mvc;

namespace BG.Feature.Developments.Controllers
{
    public class PropertyTradingStandardsInformationController : Controller
    {
        private readonly IPropertiesService _propertiesService;
        public PropertyTradingStandardsInformationController(IPropertiesService propertiesService)
        {
            _propertiesService = propertiesService;
        }

        // GET: PropertyTradingStandardsInformation
        public ActionResult TradingStandardsInformation()
        {
            var propertyId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.PropertyId);

            var model = new PropertyTradingStandardsInformation();

            if (ShortID.TryParse(propertyId, out var propertyPageShortId))
            {
                model = _propertiesService.GetTradingStandardsInformation(new ID(propertyPageShortId.ToString()), Sitecore.Context.Item);
            }

            return View("~/Views/Feature/Developments/PropertyTradingStandardsInformation.cshtml", model);
        }
    }
}