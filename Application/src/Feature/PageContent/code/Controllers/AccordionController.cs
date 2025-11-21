using BG.Feature.PageContent.Services;
using System.Web.Mvc;

namespace BG.Feature.PageContent.Controllers
{
    public class AccordionController : Controller
    {
        private readonly IAccordionService _accordionService;

        public AccordionController(IAccordionService accordionService)
        {
            _accordionService = accordionService;
        }

        public ActionResult AccordionTabs()
        {
            var model = _accordionService.GetAccordionContent();
            return View("~/Views/Feature/PageContent/Accordion.cshtml", model);
        }
    }
}