using BG.Foundation.Common.Services;
using System.Web.Mvc;

namespace BG.Foundation.Common.Controllers
{
    public class BrightEdgeController : Controller
    {
        private readonly IBrightEdgeService _brightEdgeservice;

        public BrightEdgeController(IBrightEdgeService brightEdgeservice)
        {
            _brightEdgeservice = brightEdgeservice;
        }

        public string GetScript()
        {
            return _brightEdgeservice.GetScript();
        }

        public string GetFooterMarkup()
        {
            return _brightEdgeservice.GetFooterMarkup();
        }
    }
}