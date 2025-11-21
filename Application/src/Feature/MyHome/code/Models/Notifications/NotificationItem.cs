using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHome.Models.Notifications
{
    [ExcludeFromCodeCoverage]
    public class NotificationItem
    {
        public int Id { get; set; }
        public string Message { get; set; }
        public string Url { get; set; }
        public bool Action { get; set; }
    }
}