using BG.Feature.MyHomePlus.Services;
using System.Web.Mvc;
using Sitecore;

namespace BG.Feature.MyHomePlus.Controllers
{
    public class MhpPropertyOptionUpgradesBuyingLivingController : Controller
    {
        private readonly IMhpPropertyOptionUpgradesBuyingLivingService _service;

        public MhpPropertyOptionUpgradesBuyingLivingController(IMhpPropertyOptionUpgradesBuyingLivingService service)
        {
            _service = service;
        }
        public ActionResult GetBoxesContent()
        {
            var model = _service.GetModel();

            return View("~/Views/Feature/MyHomePlus/PropertyOptionUpgradesBuyingLiving.cshtml", model);
        }
    }
}