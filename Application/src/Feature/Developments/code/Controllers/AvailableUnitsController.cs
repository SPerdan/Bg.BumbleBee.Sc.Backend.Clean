using BG.Feature.Developments.Services;
using BG.Foundation.JsonResults.Controllers;
using Sitecore.Diagnostics;
using System;
using System.Web.Mvc;

namespace BG.Feature.Developments.Controllers
{
    public class AvailableUnitsController : JsonController
    {
        private readonly IAvailableUnitsService _availableUnitsService;

        public AvailableUnitsController(IAvailableUnitsService availableUnitsService)
        {
            _availableUnitsService = availableUnitsService;
        }

        public JsonResult AvailableUnits(int noOfItemsPerPage, string componentDataSourceId)
        {
            try
            {
                var results = _availableUnitsService.AvailableUnitsTableData(noOfItemsPerPage, componentDataSourceId);

                return JsonSuccess(results);

            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(AvailableUnitsController));
                return JsonFailure();
            }
        }
    }
}