using BG.Feature.MyHomePlus.Services;
using System.Web.Mvc;

namespace BG.Feature.MyHomePlus.Controllers
{
    public class MhpDevelopmentAndPropertyDescriptionController : Controller
    {

        private readonly IMhpDevelopmentAndPropertyDescriptionService _developmentAndPropertyDescriptionService;

        public MhpDevelopmentAndPropertyDescriptionController(
            IMhpDevelopmentAndPropertyDescriptionService developmentAndPropertyDescriptionService)
        {
            _developmentAndPropertyDescriptionService = developmentAndPropertyDescriptionService;
        }

        public ActionResult GetDescription()
        {
            var model = _developmentAndPropertyDescriptionService.GetDevelopmentAndPropertyDescriptionFields();
            return View("~/Views/Feature/MyHomePlus/DevelopmentAndPropertyDescription.cshtml", model);
        }
    }
}