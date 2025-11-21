using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHome.Models
{
    [ExcludeFromCodeCoverage]
    public class DashboardMenuModel
    {
        public IEnumerable<Item> DashboardItems { get; set; }
        public bool IsMyHomePlus { get; set; }
        public string HelpButtonUrl { get; set; }
        public Item NotificationsMenuItem { get; set; }
    }
}