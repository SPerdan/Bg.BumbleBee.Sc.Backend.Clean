using BG.Feature.Navigation.Services;
using System.Web.Mvc;

namespace BG.Feature.Navigation.Controllers
{
    public class CommercialUnitsSubmenuController : Controller
    {
        readonly ICommercialUnitsSubmenuService _commercialUnitsSubmenuServiceService;

        public CommercialUnitsSubmenuController(ICommercialUnitsSubmenuService commercialUnitsSubmenuServiceService)
        {
            _commercialUnitsSubmenuServiceService = commercialUnitsSubmenuServiceService;
        }

        // GET: CommercialUnitsSubmenu
        public ActionResult GenerateMenu()
        {
            var model = _commercialUnitsSubmenuServiceService.GetSubmenu(Sitecore.Context.Item);

            return View("~/Views/Feature/Navigation/CommercialUnitsSubmenu.cshtml", model);
        }
    }
}