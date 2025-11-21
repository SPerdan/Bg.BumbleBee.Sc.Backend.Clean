using BG.Feature.MyHomePlus.Services;
using BG.Foundation.JsonResults.Controllers;
using BG.Foundation.JsonResults.CustomAttributes;
using Sitecore.Diagnostics;
using System;
using System.Web.Mvc;

namespace BG.Feature.MyHomePlus.Controllers
{
    public class MhpFilingCabinetController : JsonController
    {
        private readonly IMhpFilingCabinetService _filingCabinetService;
        public MhpFilingCabinetController(IMhpFilingCabinetService filingCabinetService)
        {
            _filingCabinetService = filingCabinetService;
        }

        public ActionResult GetFilingCabinet()
        {
            var model = _filingCabinetService.GetTabInfo();
            return View("~/Views/Feature/MyHomePlus/FilingCabinet.cshtml", model);
        }

        [ApiAuthorize]
        public JsonResult FilingCabinetList(string type, int noOfItemsPerPage, string siteCode, string plotCode)
        {
            try
            {
                var result = _filingCabinetService.GetFilingCabinetData(type, noOfItemsPerPage, siteCode, plotCode);
                return result.Success == false ? JsonFailure(result.Message) : JsonSuccess(result.FilingCabinetData);
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(MhpFilingCabinetController));
                return JsonFailure();
            }
        }
    }
}