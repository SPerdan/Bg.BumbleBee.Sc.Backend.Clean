using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.MailNotifications.Models
{
    [ExcludeFromCodeCoverage]
    public class EmailLoggingControlModel
    {
        public bool Log { get; set; }
        public string EmailAddress { get; set; }
    }
}