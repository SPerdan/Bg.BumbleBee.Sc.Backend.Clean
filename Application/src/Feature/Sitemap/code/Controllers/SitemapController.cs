using BG.Feature.Sitemap.Services;
using System.Web.Mvc;

namespace BG.Feature.Sitemap.Controllers
{
    public class SitemapController : Controller
    {
        private readonly ISitemapService _sitemapService;

        public SitemapController(ISitemapService sitemapService)
        {
            _sitemapService = sitemapService;
        }

        public ActionResult GenerateSitemapXml()
        {
            var results = _sitemapService.GetSitemapXml();
            return Content(results);
        }
    }
}