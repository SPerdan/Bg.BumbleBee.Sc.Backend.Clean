using BG.Feature.Navigation.Models;
using BG.Feature.Navigation.Services;
using System.Web.Mvc;

namespace BG.Feature.Navigation.Controllers
{
    public class PhaseSubmenuController : Controller
    {
        private readonly IPhaseSubmenuService _phaseSubmenuService;

        public PhaseSubmenuController(IPhaseSubmenuService phaseSubmenuService)
        {
            _phaseSubmenuService = phaseSubmenuService;
        }
        // GET: PhaseSubmenu
        public ActionResult GenerateMenu()
        {
            PhaseSubMenuNavigationModel model = _phaseSubmenuService.GetPhaseMenuModel(Sitecore.Context.Item);

            return View("~/Views/Feature/Navigation/PhaseSubMenu.cshtml", model);
        }
    }
}