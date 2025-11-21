using BG.Feature.NewsAndInsights.Services;
using System.Web.Mvc;

namespace BG.Feature.NewsAndInsights.Controllers
{
    public class RssNewsFeedController : Controller
    {
        private readonly IRssNewsFeedService _rssNewsFeedService;

        public RssNewsFeedController(IRssNewsFeedService rssNewsFeedService)
        {
            _rssNewsFeedService = rssNewsFeedService;
        }

        public ActionResult GenerateRssNewsFeed()
        {
            var xmlResult = _rssNewsFeedService.GenerateRssNewsXmlFeed();
            var finalResult = _rssNewsFeedService.GetXmlData(xmlResult);

            return Content(finalResult);
        }
    }
}