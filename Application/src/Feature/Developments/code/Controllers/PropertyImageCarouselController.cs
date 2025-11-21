using BG.Feature.Developments.Models;
using BG.Feature.Developments.Services;
using BG.Foundation.QueryStringsManager.Utils;
using Sitecore.Data;
using System.Web.Mvc;

namespace BG.Feature.Developments.Controllers
{
    public class PropertyImageCarouselController : Controller
    {
        private readonly IPropertiesService _propertiesService;
        public PropertyImageCarouselController(IPropertiesService propertiesService)
        {
            _propertiesService = propertiesService;
        }

        // GET: ImageCarousel
        public ActionResult ImageCarousel()
        {
            var developmentId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.DevelopmentId);
            var propertyId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.PropertyId);

            var model = new PropertyImageCarousel();

            if (ShortID.TryParse(developmentId, out var developmentPageId) && ShortID.TryParse(propertyId, out var propertyPageId))
            {
                model = _propertiesService.GetImageCarouselData(developmentPageId.ToID(), propertyPageId.ToID());
            }

            var view = model.HeroVideo != null ? "PropertyVideoHero.cshtml" : "PropertyImageCarousel.cshtml";

            return View($"~/Views/Feature/Developments/{view}", model);
        }
    }
}