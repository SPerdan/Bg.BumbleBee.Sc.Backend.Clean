using BG.Feature.PageContent.Services;
using System.Web.Mvc;

namespace BG.Feature.PageContent.Controllers
{
    public class ImageCarouselController : Controller
    {
        private readonly IImageCarouselService _imageCarouselService;

        public ImageCarouselController(IImageCarouselService imageCarouselService)
        {
            _imageCarouselService = imageCarouselService;
        }

        public ActionResult ImageCarousel()
        {
            var model = _imageCarouselService.GetImagesCarousel();
            return View("~/Views/Feature/PageContent/ImageCarousel.cshtml", model);
        }
    }
}