using BG.Feature.Developments.Services;
using BG.Foundation.QueryStringsManager.Utils;
using Sitecore.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BG.Feature.Developments.Controllers
{
    public class PropertyVirtualTourContentCardController : Controller
    {
        private readonly IPropertyVirtualTourContentCardService _propertyVirtualTourContentCardService;

        public PropertyVirtualTourContentCardController(IPropertyVirtualTourContentCardService propertyVirtualTourContentCardService)
        {
            _propertyVirtualTourContentCardService = propertyVirtualTourContentCardService;
        }

        // GET: PropertyVirtualTourContentCard
        public ActionResult PropertyVirtualTourContentCard()
        {
            ID propertyItemId = ID.Null;
            var propertyId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.PropertyId);
            if (ShortID.TryParse(propertyId, out var propertyPageShortId))
            {
                propertyItemId = ShortID.DecodeID(propertyPageShortId.ToString());
            }
            var model = _propertyVirtualTourContentCardService.GetPropertyVirtualTourContentCards(propertyItemId);
            return View("~/Views/Feature/Developments/PropertyVirtualTourContentCard.cshtml", model);
        }
    }
}