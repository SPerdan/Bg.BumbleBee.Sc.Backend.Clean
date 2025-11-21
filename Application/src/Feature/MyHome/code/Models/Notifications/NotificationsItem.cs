using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHome.Models.Notifications
{
    [ExcludeFromCodeCoverage]
    public class NotificationsItem 
    {
        public NotificationsItem()
        {
            Notifications = new List<NotificationItem>();
        }

        public string DevelopmentId { get; set; }
        public string DevelopmentName { get; set; }
        public List<NotificationItem> Notifications { get; set; }
    }
}