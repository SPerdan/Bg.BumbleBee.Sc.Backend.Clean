using BG.Feature.GenericPageGrid.Model;
using BG.Feature.GenericPageGrid.Services;
using BG.Foundation.JsonResults.Controllers;
using Sitecore.Data;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace BG.Feature.GenericPageGrid.Controllers
{
    public class GenericPageGridController : JsonController
    {
        private readonly IGenericPageGridService _genericPageGridService;

        public GenericPageGridController(IGenericPageGridService genericPageGridService)
        {
            _genericPageGridService = genericPageGridService;
        }

        public ActionResult Grid()
        {
            var model = _genericPageGridService.GetGridSource();

            return View("~/Views/Feature/GenericPageGrid/GenericPageGrid.cshtml", model);
        }

        // GET: GenericPageGrid
        public JsonResult GetGrid(int page = 1, int noOfItemsPerPage = 9, string parentId = Constants.Fields.FallbackSourcePageID)
        {
            try
            {
                if (page == 0)
                {
                    page = 1;
                }
                var sourceItemId = new ID(parentId);

                if (noOfItemsPerPage == 0)
                {
                    var defaultNoOfItemsPerPage = int.Parse(Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.GenericPageGridNoOfItemsPerPage, "9"));
                    noOfItemsPerPage = defaultNoOfItemsPerPage;
                }

                var gridResults = SearchGrid(page, noOfItemsPerPage, sourceItemId);

                var results = new GridItemModel
                {
                    NoOfItemsPerPage = noOfItemsPerPage,
                    GenericPageGridItems = gridResults != null ? gridResults.GenericGridItems : new List<GenericPageGridItem>(),
                    SelectedPage = page,
                    TotalNoOfItems = gridResults?.TotalNumberResults ?? 0
                };

                return JsonSuccess(results);
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(GenericPageGridController));
                return JsonFailure();
            }
        }

        private GenericPageGridResults SearchGrid(int page, int noOfItemsPerPage, ID sourceItemId)
        {
            var query = new GenericPageGridQuery
            {
                Page = page,
                NoOfResults = noOfItemsPerPage,
                SourceItemID = sourceItemId
            };

            return _genericPageGridService.SearchGridItems(query);
        }
    }
}