using BG.Feature.MyHomePlus.Models.Properties;
using BG.Feature.MyHomePlus.Services;
using BG.Foundation.JsonResults.Controllers;
using System.Web.Mvc;

namespace BG.Feature.MyHomePlus.Controllers
{
    public class MhpPropertyController : JsonController
    {
        private readonly IMhpPropertyService _propertyService;
        
        public MhpPropertyController(IMhpPropertyService propertyService)
        {
            _propertyService = propertyService;
        }

        public ActionResult GetPropertyBrowserTitle()
        {
            var propertyTitle = new PropertyTitle
            {
                Title = _propertyService.GetPropertyBrowserName(Sitecore.Context.Item, Constants.DefaultBrowserTitle)
            };

            return View("~/Views/Feature/MyHomePlus/PropertyBrowserTitle.cshtml", propertyTitle);
        }
    }
}