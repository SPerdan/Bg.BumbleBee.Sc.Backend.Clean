using BG.Feature.Developments.Services;
using BG.Foundation.JsonResults.Controllers;
using Sitecore.Diagnostics;
using System;
using System.Web.Mvc;

namespace BG.Feature.Developments.Controllers
{
    public class LocalAreasController : JsonController
    {
        private readonly ILocalAreasService _localAreasService;

        public LocalAreasController(ILocalAreasService localAreasService)
        {
            _localAreasService = localAreasService;
        }

        public JsonResult LocalAreas(string componentDataSourceId, string pageId, string propertyId = null)
        {
            try
            {
                var result = _localAreasService.PopulateLocalAreasResults(componentDataSourceId, pageId, propertyId);

                return JsonSuccess(result);
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(LocalAreasController));
                return JsonFailure();
            }
        }

        public ActionResult GetPropertyLocalArea()
        {
            try
            {
                return View("~/Views/Feature/Developments/PropertyLocalArea.cshtml", _localAreasService.GetPropertyLocalArea());
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(LocalAreasController));
                return JsonFailure();
            }
        }
    }
}