using BG.Feature.Metadata.Services;
using System.Web.Mvc;

namespace BG.Feature.Metadata.Controllers
{
    public class MetadataController : Controller
    {
        private readonly IMetadataService _metadataService;
        public MetadataController(IMetadataService metadataService)
        {
            _metadataService = metadataService;
        }

        /// <summary>
        /// Return meta data view with model and context item.
        /// </summary>
        /// <returns></returns>
        public ActionResult GetMetaData()
        {
            var model = _metadataService.GetMetadata();
            return View("~/Views/Feature/Metadata/Metadata.cshtml", model);
        }
    }
}