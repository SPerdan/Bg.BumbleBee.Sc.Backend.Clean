using BG.Feature.Developments.Services;
using System.Web.Mvc;

namespace BG.Feature.Developments.Controllers
{
    public class OwnNewFormController : Controller
    {
        private readonly IOwnNewFormService _ownNewFormService;

        public OwnNewFormController(IOwnNewFormService OwnNewFormService)
        {
            _ownNewFormService = OwnNewFormService;
        }

        public ActionResult OwnNewForm()
        {
            var model = _ownNewFormService.GetOwnNewFormModel();
            return View("~/Views/Feature/Developments/OwnNewForm.cshtml", model);
        }
    }
}