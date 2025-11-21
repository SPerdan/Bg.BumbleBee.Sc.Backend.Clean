using BG.Feature.Developments.Services;
using BG.Foundation.Common.Helpers;
using BG.Foundation.JsonResults.Controllers;
using System.Web.Mvc;

namespace BG.Feature.Developments.Controllers
{
    [RoutePrefix("api")]
    public class NotificationEmailController : JsonController
    {
        private readonly ISendNotificationEmailService _sendNotificationEmailService;

        public NotificationEmailController(ISendNotificationEmailService sendNotificationEmailService)
        {
            _sendNotificationEmailService = sendNotificationEmailService;
        }

        [Route("sendnotificationemail/{userName}/{hashKey}")]
        [HttpGet]
        public string SendNotificationEmail(string userName = "", string hashKey = "")
        {
            if (ApiHelper.Proceed(userName, hashKey))
            {
                DeveloperLogHelper.Log("Start api/sendnotificationemail");
                _sendNotificationEmailService.SendNotificationEmail(true);
                DeveloperLogHelper.Log("End api/sendnotificationemail");
                return Foundation.Common.Constants.Success;
            }
            return null;
        }
    }
}