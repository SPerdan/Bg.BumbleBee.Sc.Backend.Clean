using BG.Feature.MyHomePlus.Models.OptionsAndChoices;
using BG.Feature.MyHomePlus.Services;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.OptionsAndChoices;
using BG.Foundation.JsonResults.Controllers;
using BG.Foundation.JsonResults.CustomAttributes;
using Sitecore;
using Sitecore.Diagnostics;
using System;
using System.Web.Http;
using System.Web.Mvc;

namespace BG.Feature.MyHomePlus.Controllers
{
    public class MhpOptionsAndChoicesController : JsonController
    {
        private readonly IMhpOptionsAndChoicesService _mhpOptionsAndChoicesService;
        public MhpOptionsAndChoicesController(IMhpOptionsAndChoicesService mhpOptionsAndChoicesService)
        {
            _mhpOptionsAndChoicesService = mhpOptionsAndChoicesService;
        }

        // GET: MhpOptionsAndChoices
        public ActionResult OptionsAndChoices(OptionsAndChoicesParameters parameters)
        {
            var model = new OptionsAndChoicesInfo();
            if (Context.PageMode.IsNormal)
            {
                model = _mhpOptionsAndChoicesService.GetOptionsAndChoicesInfo(parameters);
            }

            return View("~/Views/Feature/MyHomePlus/OptionsAndChoices.cshtml", model);
        }

        [ApiAuthorize]
        [System.Web.Mvc.HttpGet]
        public JsonResult OptionsAndChoicesList(OptionsAndChoicesParameters parameters)
        {
            try
            {
                var result = _mhpOptionsAndChoicesService.GetOptionsAndChoices(parameters);
                return result.Success == false ? JsonFailure(result.Message) : JsonSuccess(result);
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(MhpOptionsAndChoicesController));
                return JsonFailure();
            }
        }

        [ApiAuthorize]
        [System.Web.Mvc.HttpPost]
        public JsonResult OptionsAndChoicesList([FromBody] SetOptionAndChoices options, OptionsAndChoicesParameters parameters, int isConfirmed = 0)
        {
            try
            {
                if (parameters.SetType.Equals(Constants.OptionsAndChoices.DataTypeScheme))
                {
                    var result = _mhpOptionsAndChoicesService.SetAdminPlusOptionsAndChoicesScheme(options, parameters, isConfirmed);
                    return result.Success == false ? JsonFailure(result.Message) : JsonSuccess(result);
                }
                else
                {
                    var result = _mhpOptionsAndChoicesService.SetAdminPlusOptionsAndChoicesStyle(options, parameters, isConfirmed);
                    return result.Success == false ? JsonFailure(result.Message) : JsonSuccess(result);
                }
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(MhpOptionsAndChoicesController));
                return JsonFailure();

            }
        }

        [ApiAuthorize]
        [System.Web.Mvc.HttpGet]
        public JsonResult Option(OptionsAndChoicesParameters parameters, string schemeId)
        {
            try
            {
                var result = _mhpOptionsAndChoicesService.GetSchemeWithOptionsData(parameters, schemeId);
                return result.Success == false ? JsonFailure(result.Message) : JsonSuccess(result);
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(MhpOptionsAndChoicesController));
                return JsonFailure();
            }
        }
    }
}