using BG.Feature.MyHomePlus.Models.ApiModels;
using BG.Feature.MyHomePlus.Services.ApiServices;
using BG.Foundation.AzureSearch.Models.PropertiesSearch;
using BG.Foundation.JsonResults.Controllers;
using BG.Foundation.Utilities.Extensions;
using Sitecore.Diagnostics;
using Sitecore.Globalization;
using System;
using System.Web.Mvc;

namespace BG.Feature.MyHomePlus.Controllers.ApiControllers
{
    [RoutePrefix("api/mhp/properties")]
    public class MhpApiPropertiesController : BaseExposedJsController
    {
        private readonly IMhpApiPropertiesService _propertiesService;

        public MhpApiPropertiesController(IMhpApiPropertiesService propertiesService)
        {
            _propertiesService = propertiesService;
        }

        [HttpGet]
        [Route("")]
        public JsonResult GetProperties(string siteCode, string language)
        {
            if (!IsAuthenticated())
            {
                return JsonFailure(Constants.ErrorMessages.UnauthorizedErrorMessage);
            }

            if (!ModelState.IsValid)
            {
                return JsonFailure(string.Join(string.Empty, ModelState.ErrorMessages()));
            }

            try
            {
                var propertiesQuery = new PropertiesQuery
                {
                    SiteCode = siteCode
                };

                if (Language.TryParse(language, out var scLanguage))
                {
                    propertiesQuery.Language = scLanguage;
                }

                var properties = _propertiesService.GetProperties(propertiesQuery, out var totalResults);
                return JsonSuccess(new PropertiesApiResultModel { Properties = properties, TotalResults = totalResults });
            }
            catch (Exception e)
            {
                Log.Error($"{Constants.ErrorMessages.InternalErrorMessage}: {e.Message}", e, typeof(MhpApiPropertiesController));

                return JsonFailure(Constants.ErrorMessages.InternalErrorMessage);
            }
        }

        [HttpGet]
        [Route("property")]
        public JsonResult GetProperty(PropertyApiQueryModel queryParams)
        {
            if (!IsAuthenticated())
            {
                return JsonFailure(Constants.ErrorMessages.UnauthorizedErrorMessage);
            }

            if (!ModelState.IsValid)
            {
                return JsonFailure(string.Join(string.Empty, ModelState.ErrorMessages()));
            }

            try
            {
                var propertyQuery = new PropertiesQuery() { SiteCode = queryParams.SiteCode, PlotCode = queryParams.PlotCode};

                if (Language.TryParse(queryParams.Language, out var scLanguage))
                {
                    propertyQuery.Language = scLanguage;
                }

                var property = _propertiesService.GetProperty(propertyQuery);
                return JsonSuccess(property);

            }
            catch (Exception e)
            {
                Log.Error($"{Constants.ErrorMessages.InternalErrorMessage}: {e.Message}", e, typeof(MhpApiPropertiesController));

                return JsonFailure(Constants.ErrorMessages.InternalErrorMessage);
            }
        }
    }
}