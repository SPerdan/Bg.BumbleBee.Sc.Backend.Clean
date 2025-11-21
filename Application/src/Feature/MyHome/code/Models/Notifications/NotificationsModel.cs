using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHome.Models.Notifications
{
    [ExcludeFromCodeCoverage]
    public class NotificationsModel: AdminPlusStatus
    {
        public NotificationsModel()
        {
            Items =  new List<NotificationsItem>();
        }

        public List<NotificationsItem> Items { get; set; }
    }
}