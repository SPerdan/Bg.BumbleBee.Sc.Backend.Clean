using BG.Feature.Developments.Services;
using System.Web.Mvc;

namespace BG.Feature.Developments.Controllers
{
    public class RecentlyViewedDevelopmentsController : Controller
    {
        private readonly IRecentlyViewedDevelopmentsService _recentlyViewedDevelopmentsServices;

        public RecentlyViewedDevelopmentsController(IRecentlyViewedDevelopmentsService recentlyViewedDevelopmentsServices)
        {
            _recentlyViewedDevelopmentsServices = recentlyViewedDevelopmentsServices;
        }
        // GET: RecentlyViewedDevelopments
        public ActionResult GetRecentlyViewedDevelopments()
        {
            var model = _recentlyViewedDevelopmentsServices.GetRecentlyViewDevelopments();
            return View("~/Views/Feature/Developments/RecentlyViewedDevelopments.cshtml", model);
        }
    }
}