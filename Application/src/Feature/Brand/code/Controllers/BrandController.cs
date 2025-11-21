using BG.Feature.Brand.Services;
using System.Web.Mvc;

namespace BG.Feature.Brand.Controllers
{
    public class BrandController : Controller
    {
        private readonly IBrandService _brandService;

        public BrandController(IBrandService brandService)
        {
            _brandService = brandService;
        }
        // GET: Brand
        public ActionResult GetBrands()
        {
            var model = _brandService.GetBrands();

            return View("~/Views/Feature/Brand/Brand.cshtml", model);
        }
    }
}