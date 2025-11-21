using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ExternalWebAPI.Models.AdminPlusModels
{
    [ExcludeFromCodeCoverage]
    public class AdminPlusNotificationsItem
    {
        public AdminPlusNotificationsItem()
        {
            Notifications = new List<AdminPlusNotification>();
        }
        public string SiteCode { get; set; }
        public List<AdminPlusNotification> Notifications { get; set; }
    }
}