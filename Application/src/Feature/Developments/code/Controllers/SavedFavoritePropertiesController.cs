using BG.Feature.Developments.Services;
using BG.Foundation.Common.CustomAttributes;
using BG.Foundation.JsonResults.Controllers;
using BG.Foundation.JsonResults.CustomAttributes;
using BG.Foundation.SessionManager.Services;
using Sitecore.Diagnostics;
using System;
using System.Web.Mvc;

namespace BG.Feature.Developments.Controllers
{

    public class SavedFavoritePropertiesController : JsonController
    {
        private readonly ISavedFavoritePropertiesService _savedFavoritePropertiesService;
        private readonly ISessionManagerService _operationStatusService;

        public SavedFavoritePropertiesController(ISavedFavoritePropertiesService savedFavoritePropertiesService,
            ISessionManagerService operationStatusService)
        {
            _savedFavoritePropertiesService = savedFavoritePropertiesService;
            _operationStatusService = operationStatusService;
        }

        [ApiAuthorize]
        [HttpGet]
        [Route("search_api/savedfavoriteproperties")]
        public JsonResult SavedFavoriteProperties(string type = "")
        {
            try
            {
                var results = _savedFavoritePropertiesService.GetSavedFavoritePropertiesTableData(type);

                return JsonSuccess(results);

            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(SavedFavoritePropertiesController));
                return JsonFailure();
            }
        }

        [ApiAuthorize]
        [HttpDelete]
        [Route("search_api/savedfavoriteproperties")]
        public JsonResult DeleteSavedFavoriteProperties(string id, string type)
        {
            try
            {
                _savedFavoritePropertiesService.DeleteFavoriteProperties(id, type);

                var successMessage = _operationStatusService.GetPositiveMessage();
                return JsonSuccess(id, successMessage);

            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(SavedFavoritePropertiesController));
                return JsonFailure();
            }
        }

        [CustomAuthorize]
        public ActionResult SavedFavoritePropertiesComponent()
        {
            return View("~/Views/Feature/Developments/SavedFavoriteProperties.cshtml");
        }
    }
}