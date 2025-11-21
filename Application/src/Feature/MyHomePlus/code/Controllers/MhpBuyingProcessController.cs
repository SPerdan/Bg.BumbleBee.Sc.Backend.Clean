using BG.Feature.MyHomePlus.Services;
using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.SessionManager.Services;
using System.Web.Mvc;

namespace BG.Feature.MyHomePlus.Controllers
{
    public class MhpBuyingProcessController : Controller
    {
        private readonly IMhpBuyingProcessService _buyingProcessService;
        private readonly ISessionManagerService _sessionManagerService;
        public MhpBuyingProcessController(IMhpBuyingProcessService buyingProcessService, ISessionManagerService sessionManagerService)
        {
            _buyingProcessService = buyingProcessService;
            _sessionManagerService = sessionManagerService;
        }

        public ActionResult BuyingProcess()
        {
            var contactInformation = _sessionManagerService.GetSessionValue<ContactInformation>(Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey) ??
                                     new ContactInformation();

            var buyingProcessModel = _buyingProcessService.GetBuyingProcessModel(contactInformation);

            return View("~/Views/Feature/MyHomePlus/BuyingProcess.cshtml", buyingProcessModel);
        }
    }
}