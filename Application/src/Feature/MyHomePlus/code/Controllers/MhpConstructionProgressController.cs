using BG.Feature.MyHomePlus.Services;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.JsonResults.Controllers;
using BG.Foundation.JsonResults.CustomAttributes;
using Sitecore.Data;
using Sitecore.Diagnostics;
using System;
using System.Text.RegularExpressions;
using System.Web.Mvc;

namespace BG.Feature.MyHomePlus.Controllers
{
    public class MhpConstructionProgressController : JsonController
    {
        private readonly IMhpConstructionProgressService _constructionProgressService;

        public MhpConstructionProgressController(IMhpConstructionProgressService constructionProgressService)
        {
            _constructionProgressService = constructionProgressService;
        }

        public ActionResult GetConstructionProgress()
        {
            var filters = _constructionProgressService.GetFilterValues();
            return View("~/Views/Feature/MyHomePlus/MhpConstructionProgress.cshtml", filters);
        }

        [ApiAuthorize]
        public JsonResult Articles(int filterType, string filterValue, int noOfItemsPerPage, string cpId)
        {
            try
            {
                if (!ShortID.TryParse(cpId, out _))
                {
                    var incorrectCpId = DictionaryHelper.Dictionary("/IncorrectConstructionProgressId",
                        "Incorrect Construction Progress id");
                    Log.Error(incorrectCpId, typeof(MhpConstructionProgressController));
                    return JsonFailure(incorrectCpId);
                }

                var cleanFilterValue = Regex.Match(filterValue, Constants.SettingsItems.RegexRuleForFilterValue).Value;
                var results = _constructionProgressService.GetArticles(filterType, cleanFilterValue, noOfItemsPerPage, cpId);
                return JsonSuccess(results);
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(MhpConstructionProgressController));
                return JsonFailure();
            }
        }
    }
}