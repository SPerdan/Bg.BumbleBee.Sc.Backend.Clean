using BG.Feature.Developments.Services;
using BG.Foundation.QueryStringsManager.Utils;
using Sitecore.Data;
using System.Web.Mvc;

namespace BG.Feature.Developments.Controllers
{
	public class PropertyFloorPlanController : Controller
    {
        private readonly IPropertyFloorPlanService _propertyFloorPlanService;
		
        public PropertyFloorPlanController(IPropertyFloorPlanService propertyFloorPlanService)
        {
            _propertyFloorPlanService = propertyFloorPlanService;
        }

        // GET: PropertyFloorPlan
        public ActionResult PropertyFloorPlan()
        {
	        ID propertyItemId = ID.Null;
	       
	        if (Sitecore.Context.Item.TemplateID.Equals(BG.Foundation.BaseTemplates.Templates.MyHomePlusPages
		        .MyHomePlusPropertyPage))
	        {
		        propertyItemId = Sitecore.Context.Item.ID;
	        }
	        else
	        {
		        var propertyId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.PropertyId);
		        if (ShortID.TryParse(propertyId, out var propertyPageShortId))
		        {
			        propertyItemId = ShortID.DecodeID(propertyPageShortId.ToString());
		        }
	        }

	        var model = _propertyFloorPlanService.GetPropertyFloorPlan(propertyItemId);

	        return View("~/Views/Feature/Developments/PropertyFloorPlan.cshtml", model);
        }
    }
}