using BG.Feature.PageContent.Services;
using System.Web.Mvc;

namespace BG.Feature.PageContent.Controllers
{
    public class DownloadContentCardController : Controller
    {
        private readonly IDownloadContentCardService _downloadContentCardService;

        public DownloadContentCardController(IDownloadContentCardService downloadContentCardService)
        {
            _downloadContentCardService = downloadContentCardService;
        }
        public ActionResult GetDownloadCards()
        {
            var model = _downloadContentCardService.GetDownloadCardsData();
            return View("~/Views/Feature/PageContent/DownloadContentCard.cshtml", model);
        }
    }
}