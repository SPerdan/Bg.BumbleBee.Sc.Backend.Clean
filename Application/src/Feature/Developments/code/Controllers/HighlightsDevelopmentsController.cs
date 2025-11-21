using BG.Feature.Developments.Services;
using System.Web.Mvc;

namespace BG.Feature.Developments.Controllers
{
    public class HighlightsDevelopmentsController : Controller
    {
        private readonly IHighlightsDevelopmentsService _highlightsDevelopmentsService;

        public HighlightsDevelopmentsController(IHighlightsDevelopmentsService highlightsDevelopmentsService)
        {
            _highlightsDevelopmentsService = highlightsDevelopmentsService;
        }

        // GET: HighlightsDevelopments
        public ActionResult GetHighlightsDevelopments()
        {
            var model = _highlightsDevelopmentsService.GetHighlightsDevelopments();

            return View("~/Views/Feature/Developments/HighlightsDevelopments.cshtml", model);
        }
    }
}