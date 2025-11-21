using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using System.Collections.Generic;

namespace BG.Foundation.ExternalWebAPI.Services
{
    public interface IAdminPlusNotificationsService
    {
        AdminPlusNotificationsModel GetNotifications(string endpoint, string language);
        AdminPlusStatus SetArchiveNotification(string idNotification);
    }
}
