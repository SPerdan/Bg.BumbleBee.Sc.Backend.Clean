using BG.Feature.MyHome.Models.Notifications;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;

namespace BG.Feature.MyHome.Services
{
    public interface INotificationsService
    {
        NotificationsModel GetNotifications(string endpoint);
        NotificationsModel GetArchivedNotifications(string endpoint, string developmentId);
        AdminPlusStatus SetArchiveNotification(string notificationId);
    }
}
