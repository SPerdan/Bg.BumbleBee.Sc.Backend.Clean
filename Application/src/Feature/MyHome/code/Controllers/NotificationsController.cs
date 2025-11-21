using BG.Feature.MyHome.Services;
using BG.Foundation.JsonResults.Controllers;
using BG.Foundation.JsonResults.CustomAttributes;
using Sitecore.Configuration;
using Sitecore.Diagnostics;
using System;
using System.Web.Mvc;

namespace BG.Feature.MyHome.Controllers
{
    public class NotificationsController : JsonController
    {
        private readonly INotificationsService _notificationsService;

        private static readonly string EndpointNotifications = Settings.GetSetting(Foundation.ExternalWebAPI.Constants.AdminPlusSettings.NotificationsEndpoint);
        private static readonly string EndpointArchivedNotifications = Settings.GetSetting(Foundation.ExternalWebAPI.Constants.AdminPlusSettings.ArchivedNotificationsEndpoint);

        public NotificationsController(INotificationsService notificationsService)
        {
            _notificationsService = notificationsService;
        }

        [ApiAuthorize]
        [HttpGet]
        public JsonResult Notifications()
        {
            try
            {
                var result = _notificationsService.GetNotifications(EndpointNotifications);
                return result.Success == false ? JsonFailure(result.Message) : JsonSuccess(result);
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(NotificationsController));
                return JsonFailure();

            }
        }

        [ApiAuthorize]
        [HttpGet]
        public JsonResult ArchivedNotifications(string developmentId)
        {
            try
            {
                var result = _notificationsService.GetArchivedNotifications(EndpointArchivedNotifications, developmentId);
                return result.Success == false ? JsonFailure(result.Message) : JsonSuccess(result);
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(NotificationsController));
                return JsonFailure();

            }
        }

        [ApiAuthorize]
        [HttpPost]
        public JsonResult ArchiveNotifications(string notificationId)
        {
            try
            {
                var result = _notificationsService.SetArchiveNotification(notificationId);
                return result.Success == false ? JsonFailure(result.Message) : JsonSuccess(result);
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(NotificationsController));
                return JsonFailure();

            }
        }
    }
}