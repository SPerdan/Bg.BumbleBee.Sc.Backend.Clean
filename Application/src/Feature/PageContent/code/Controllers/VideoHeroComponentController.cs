using BG.Feature.PageContent.Models;
using BG.Feature.PageContent.Services;
using Sitecore.Mvc.Presentation;
using System.Web.Mvc;

namespace BG.Feature.PageContent.Controllers
{
    public class VideoHeroComponentController : Controller
    {

        public ActionResult GetHeroVideo()
        {
            var model = new RenderingModel();
            model.Initialize(RenderingContext.CurrentOrNull.Rendering);
            return View("~/Views/Feature/PageContent/VideoHeroComponent.cshtml", model);
        }

    }
}