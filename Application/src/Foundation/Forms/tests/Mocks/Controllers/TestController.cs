using System.Diagnostics.CodeAnalysis;
using System.Web.Mvc;

namespace BG.Foundation.Forms.Tests.Mocks.Controllers
{
    [ExcludeFromCodeCoverage]
    public class TestController : Controller
    {
        public ActionResult Index()
        {
            return View("~/Mocks/Views/TestView.cshtml");
        }
    }
}
