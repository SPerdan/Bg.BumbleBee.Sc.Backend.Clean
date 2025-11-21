using BG.Feature.MyHome.Models.Notifications;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Common.Services;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.ExternalWebAPI.Services;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.MyHome.Services
{
    public class NotificationsService : INotificationsService
    {
        private readonly IAdminPlusNotificationsService _adminPlusNotificationsService;
        private readonly IMhpDevelopmentService _mhpDevelopmentService;
        private readonly IDictionaryExtensions _dictionaryExtensions;

        public NotificationsService(IAdminPlusNotificationsService adminPlusNotificationsService, IMhpDevelopmentService mhpDevelopmentService,
            IDictionaryExtensions dictionaryExtensions)
        {
            _adminPlusNotificationsService = adminPlusNotificationsService;
            _mhpDevelopmentService = mhpDevelopmentService;
            _dictionaryExtensions = dictionaryExtensions;
        }

        public NotificationsModel GetNotifications(string endpoint)
        {
            var notificationsModel = new NotificationsModel();

            var adminPlusArchivedNotifications = GetAdminPlusNotifications(endpoint);

            if (adminPlusArchivedNotifications.AdminPlusItems == null || adminPlusArchivedNotifications.Success.Equals(false))
            {
                notificationsModel.Success = false;
                notificationsModel.Message = _dictionaryExtensions.Dictionary("/ErrorReceivingJson",
                    "Data could not be loaded. Please refresh your page or try again later.");

                return notificationsModel;
            }

            notificationsModel.Items = MapNotificationsItemList(adminPlusArchivedNotifications).ToList();

            return notificationsModel;
        }

        public NotificationsModel GetArchivedNotifications(string endpoint, string developmentId)
        {
            var archivedNotifications = GetNotifications(endpoint);

            archivedNotifications.Items = archivedNotifications.Items.Where(n => n.DevelopmentId == developmentId).ToList();

            return archivedNotifications;
        }

        public AdminPlusStatus SetArchiveNotification(string notificationId)
        {
            var result = _adminPlusNotificationsService.SetArchiveNotification(notificationId);

            if (result.Success.Equals(false))
            {
                result.Message = _dictionaryExtensions.Dictionary("/ErrorReceivingJson",
                    "Data could not be loaded. Please refresh your page or try again later.");
            }

            return result;
        }

        private AdminPlusNotificationsModel GetAdminPlusNotifications(string endpoint)
        {
            return _adminPlusNotificationsService.GetNotifications(endpoint, Sitecore.Context.Language.ToString());
        }

        private IEnumerable<NotificationsItem> MapNotificationsItemList(AdminPlusNotificationsModel adminPlusNotificationsModel)
        {
            if (adminPlusNotificationsModel == null || adminPlusNotificationsModel.AdminPlusItems.Count <= 0)
            {
                return new List<NotificationsItem>();
            }

            var notificationsList = new NotificationsModel();
            foreach (var adminPlusNotificationsItem in adminPlusNotificationsModel.AdminPlusItems)
            {
                var propertyItem = _mhpDevelopmentService.GetProperty(adminPlusNotificationsItem.SiteCode);
                var developmentItem = _mhpDevelopmentService.GetDevelopment(propertyItem);

                notificationsList.Items.Add(new NotificationsItem()
                {
                    DevelopmentId = developmentItem?.ID.ToShortID().ToString(),
                    DevelopmentName = developmentItem?[Foundation.BumbleBeeScSettings.Templates.PageTemplatesIds.Fields.PageTitle] ?? string.Empty,
                    Notifications = MapNotifications(adminPlusNotificationsItem)
                });
            }

            return NotificationsItemList(notificationsList);
        }

        private static List<NotificationItem> MapNotifications(AdminPlusNotificationsItem adminPlusNotificationsItem)
        {
            var notificationsList = new List<NotificationItem>();

            foreach (var adminPlusNotification in adminPlusNotificationsItem.Notifications)
            {
                notificationsList.Add(new NotificationItem()
                {
                    Id = adminPlusNotification.Id,
                    Message = adminPlusNotification.Message,
                    Action = adminPlusNotification.Action,
                    Url = !string.IsNullOrEmpty(adminPlusNotification.ActionUrl) && adminPlusNotification.ActionUrl.Contains(Constants.MyHomePage.PropertiesPath)
                        ? ItemExtensions.GetAbsolutePathFromFullUrl(adminPlusNotification.ActionUrl) : adminPlusNotification.ActionUrl
                });
            }

            return notificationsList;
        }

        private static IEnumerable<NotificationsItem> NotificationsItemList(NotificationsModel notificationsItemList)
        {
            return notificationsItemList.Items.GroupBy(id => id.DevelopmentId)
                .Select(g => new NotificationsItem()
                {
                    DevelopmentId = g.Key,
                    DevelopmentName = g.Select(d => d.DevelopmentName).FirstOrDefault(),
                    Notifications = g.SelectMany(n => n.Notifications.Select(l => new NotificationItem()
                    {
                        Id = l.Id,
                        Message = l.Message,
                        Action = l.Action,
                        Url = l.Url
                    })).OrderByDescending(x => x.Id).ToList()
                }).OrderBy(item => item.DevelopmentName);
        }
    }
}
