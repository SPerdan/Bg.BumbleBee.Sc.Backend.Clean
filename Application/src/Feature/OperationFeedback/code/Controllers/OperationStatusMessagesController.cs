using BG.Foundation.SessionManager.Models;
using BG.Foundation.SessionManager.Services;
using System.Web.Mvc;

namespace BG.Feature.OperationFeedback.Controllers
{
    public class OperationStatusMessagesController : Controller
    {
        private readonly ISessionManagerService _sessionManagerService;

        public OperationStatusMessagesController(ISessionManagerService sessionManagerService)
        {
            _sessionManagerService = sessionManagerService;
        }

        // GET: OperationMessages
        public ActionResult GetOperationStatus()
        {
            var model = _sessionManagerService.GetSessionValue<OperationStatus>(Foundation.SessionManager.Constants.SessionKeys.OperationStatusKey, true);
            return View("~/Views/Feature/OperationFeedback/OperationStatusMessages.cshtml", model);
        }
    }
}