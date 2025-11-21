using BG.Feature.PageContent.Services;
using BG.Foundation.JsonResults.Controllers;
using BG.Foundation.JsonResults.CustomAttributes;
using Sitecore.Diagnostics;
using System;
using System.Web.Mvc;

namespace BG.Feature.PageContent.Controllers
{
    public class GenericNewsController : JsonController
    {
        private readonly IGenericNewsService _genericNewsService;

        public GenericNewsController(IGenericNewsService genericNewsService)
        {
            _genericNewsService = genericNewsService;
        }

        [ResolveCurrentSite]
        public JsonResult GetGenericNews(string filterTag, int noOfItemsPerPage)
        {
            try
            {
                var results = _genericNewsService.GetGenericNews(filterTag, noOfItemsPerPage);
                return JsonSuccess(results);
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(GenericNewsController));
                return JsonFailure();
            }
        }

        public ActionResult GetGenericNewsComponent()
        {
            var model = _genericNewsService.GetGenericNewsTags();

            return View("~/Views/Feature/PageContent/GenericNewsComponent.cshtml", model);
        }
    }
}