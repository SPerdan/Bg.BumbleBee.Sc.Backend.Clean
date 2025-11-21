using BG.Feature.Awards.Models;
using BG.Feature.Awards.Services;
using BG.Foundation.JsonResults.Controllers;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace BG.Feature.Awards.Controllers
{
    public class AwardsController : JsonController
    {
        private readonly IAwardsService _awardsService;
        private readonly IAwardsSearchService _awardsSearchService;

        public AwardsController(IAwardsService awardsService, IAwardsSearchService awardsSearchService)
        {
            _awardsService = awardsService;
            _awardsSearchService = awardsSearchService;
        }

        public ActionResult GetAllAwards()
        {
            var model = _awardsService.GetAwardsYears();

            return View("~/Views/Feature/Awards/Awards.cshtml", model);
        }

        public JsonResult Awards(int year = 0, int page = 1, int noOfItemsPerPage = 6)
        {
            try
            {
                if (page == 0)
                {
                    page = 1;
                }

                var awardsResults = SearchAwards(year, page, noOfItemsPerPage);

                var results = new AwardsItemsModel
                {
                    NoOfItemsPerPage = noOfItemsPerPage,
                    AwardItems = awardsResults != null ? awardsResults.AwardsItems : new List<AwardItem>(),
                    SelectedPage = page,
                    TotalNoOfItems = awardsResults?.TotalNumberResults ?? 0
                };

                return JsonSuccess(results);
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(AwardsController));
                return JsonFailure();
            }
        }

        private AwardsResults SearchAwards(int year, int page, int noOfItemsPerPage)
        {
            var query = new AwardsQuery
            {
                Page = page,
                AwardYear = year,
                NoOfResults = noOfItemsPerPage
            };

            return _awardsSearchService.SearchAwards(query);
        }
    }
}