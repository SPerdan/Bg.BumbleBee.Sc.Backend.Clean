using BG.Feature.Developments.Services;
using System.Web.Mvc;

namespace BG.Feature.Developments.Controllers
{
    public class PhasesController : Controller
    {
        private readonly IPhasesService _phasesService;

        public PhasesController(IPhasesService phasesService)
        {
            _phasesService = phasesService;
        }
        public ActionResult PhasesList()
        {
            var model = _phasesService.PhasesList();
            return View("~/Views/Feature/Developments/PhasesList.cshtml", model);
        }
    }
}