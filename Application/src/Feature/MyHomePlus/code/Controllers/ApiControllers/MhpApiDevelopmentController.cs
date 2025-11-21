using BG.Feature.MyHomePlus.Models.ApiModels;
using BG.Feature.MyHomePlus.Services.ApiServices;
using BG.Foundation.JsonResults.Controllers;
using Sitecore.Diagnostics;
using Sitecore.SecurityModel;
using System;
using System.Web.Mvc;

namespace BG.Feature.MyHomePlus.Controllers.ApiControllers
{
    public class MhpApiDevelopmentController : BaseExposedJsController
    {
        private readonly IMhpApiDevelopmentService _developmentService;

        public MhpApiDevelopmentController(IMhpApiDevelopmentService developmentService)
        {
            _developmentService = developmentService;
        }

        [HttpGet]
        public ActionResult Development(string sitecode)
        {
            if(!IsAuthenticated())
            {
                return JsonFailure(Constants.ErrorMessages.UnauthorizedErrorMessage);
            }

            if (string.IsNullOrWhiteSpace(sitecode))
            {
                return JsonFailure(Constants.ErrorMessages.BadRequestMissingSiteCode);
            }

            try
            {
                using (new SecurityDisabler())
                {
                    var data = _developmentService.GetDevelopmentModel(sitecode);
                    return data != null ? 
                        JsonSuccess(data, Constants.ApiMessages.Success) : 
                        JsonSuccess<DevelopmentApiModel>(null, Constants.ApiMessages.NoResults);
                }
            }
            catch (Exception e)
            {
                Log.Error($"{Constants.ErrorMessages.InternalErrorMessage}: {e.Message}", e, typeof(MhpApiPropertiesController));

                return JsonFailure(Constants.ErrorMessages.InternalErrorMessage);
            }
        }
    }
}