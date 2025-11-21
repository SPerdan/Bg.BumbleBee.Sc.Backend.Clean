using BG.Foundation.ContentImport.Enums;
using BG.Foundation.ContentImport.Models;
using BG.Foundation.ContentImport.Services;
using Sitecore.Mvc.Controllers;
using Sitecore.Sites;
using System.Linq;
using System.Web.Mvc;

namespace BG.Foundation.ContentImport.Controllers
{
    public class PropertyImportController : SitecoreController
    {
        private readonly IPropertyImportService _propertyImportService;

        private readonly IPropertyFileReaderService _propertyFileReaderService;

        public PropertyImportController(IPropertyImportService propertyImportService, IPropertyFileReaderService propertyFileReaderService)
        {
            _propertyImportService = propertyImportService;
            _propertyFileReaderService = propertyFileReaderService;
        }


        public ActionResult ImportFromFile()
        {
            if (!Sitecore.Context.IsLoggedIn)
            {
                return  new EmptyResult();
            }

            Sitecore.Context.Site.SetDisplayMode(DisplayMode.Normal, DisplayModeDuration.ResetAfterRequest);

            var model = new ImportModel();
            return View("~/Views/Foundation/ContentImport/PropertyImportFromFile.cshtml", model);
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
                return View("~/Views/Foundation/ContentImport/PropertyImportFromFile.cshtml", model);
            }

            var propertyItems = _propertyFileReaderService.GetItems(model.File?.InputStream, true);

            if (propertyItems == null || !propertyItems.Any())
            {
                model.ImportStatus.ErrorMessage = "There are no properties to import.";
                model.ImportStatus.Status = Status.Error;

                return View("~/Views/Foundation/ContentImport/PropertyImportFromFile.cshtml", model);
            }

            model.ImportStatus = _propertyImportService.ImportItems(propertyItems);

            return View("~/Views/Foundation/ContentImport/PropertyImportFromFile.cshtml", model);
        }
    }
}