using BG.Foundation.InteractiveBrochuresImport.Models;
using Sitecore.Mvc.Controllers;
using Sitecore.Sites;
using System.Web.Mvc;
using BG.Foundation.InteractiveBrochuresImport.Services;

namespace BG.Foundation.InteractiveBrochuresImport.Controllers
{
    public class InteractiveBrochuresImportController : SitecoreController
    {
        private readonly IInteractiveBrochuresImportService _interactiveBrochuresImportService;

        public InteractiveBrochuresImportController(IInteractiveBrochuresImportService interactiveBrochuresImportService)
        {
            _interactiveBrochuresImportService = interactiveBrochuresImportService;
        }

        public ActionResult ImportFromFile()
        {
            if (!Sitecore.Context.IsLoggedIn)
            {
                return  new EmptyResult();
            }

            Sitecore.Context.Site.SetDisplayMode(DisplayMode.Normal, DisplayModeDuration.ResetAfterRequest);

            var model = new ImportModel();
            return View("~/Views/Foundation/InteractiveBrochuresImport/InteractiveBrochuresImportFromFile.cshtml", model);
        }

        [HttpPost]
        public ActionResult ImportFromFile(ImportModel model)
        {
            if (!Sitecore.Context.IsLoggedIn)
            {
                return new EmptyResult();
            }

            Sitecore.Context.Site.SetDisplayMode(DisplayMode.Normal, DisplayModeDuration.ResetAfterRequest);

            if (!ModelState.IsValid)
            {
                return View("~/Views/Foundation/InteractiveBrochuresImport/InteractiveBrochuresImportFromFile.cshtml", model);
            }

            model.ImportStatus = _interactiveBrochuresImportService.ImportItem(model);

            return View("~/Views/Foundation/InteractiveBrochuresImport/InteractiveBrochuresImportFromFile.cshtml", model);
        }
    }
}