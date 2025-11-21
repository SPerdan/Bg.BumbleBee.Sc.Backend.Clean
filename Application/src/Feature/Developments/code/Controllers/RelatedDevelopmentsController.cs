using BG.Feature.Developments.Services;
using System.Web.Mvc;

namespace BG.Feature.Developments.Controllers
{
    public class RelatedDevelopmentsController : Controller
    {
        private readonly IRelatedDevelopmentsService _relatedDevelopmentsService;

        public RelatedDevelopmentsController(IRelatedDevelopmentsService relatedDevelopmentsService)
        {
            _relatedDevelopmentsService = relatedDevelopmentsService;
        }

        public ActionResult GetRelatedDevelopments()
        {
            var model = _relatedDevelopmentsService.GetRelatedDevelopments();
            return View("~/Views/Feature/Developments/RelatedDevelopments.cshtml", model);
        }
    }
}