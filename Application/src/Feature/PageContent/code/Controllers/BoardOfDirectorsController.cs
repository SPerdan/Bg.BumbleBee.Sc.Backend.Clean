using BG.Feature.PageContent.Models;
using BG.Feature.PageContent.Services;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using System.Web.Mvc;

namespace BG.Feature.PageContent.Controllers
{
    public class BoardOfDirectorsController : Controller
    {

        private readonly IBoardOfDirectorsService _boardsOfDirectorsService;

        public BoardOfDirectorsController(IBoardOfDirectorsService boardOfDirectorsService)
        {
            _boardsOfDirectorsService = boardOfDirectorsService;
        }

        public ActionResult BoardOfDirectors()
        {
            var boardOfDirectors = new BoardOfDirectors();
            boardOfDirectors.BoardOfDirectorsItems = _boardsOfDirectorsService.GetBoardOfDirectorsItems();

            var defaultColumnCount = Sitecore.Configuration.Settings.GetSetting(BG.Foundation.BumbleBeeScSettings.Constants.DefaultValues.DefaultColumnCount);
            boardOfDirectors.ColumnCount = RenderingParametersHelper.GetColumnCount(defaultColumnCount);

            return View("~/Views/Feature/PageContent/BoardOfDirectors.cshtml", boardOfDirectors);
        }
    }
}