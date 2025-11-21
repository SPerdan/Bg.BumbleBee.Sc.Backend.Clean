using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ExternalWebAPI.Models.AdminPlusModels
{
    [ExcludeFromCodeCoverage]
    public class AdminPlusNotificationsModel : AdminPlusStatus
    {
        public AdminPlusNotificationsModel()
        {
            AdminPlusItems = new List<AdminPlusNotificationsItem>();
        }
        public List<AdminPlusNotificationsItem> AdminPlusItems { set; get; }
    }
}