using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.MailNotifications.Models
{
    [ExcludeFromCodeCoverage]
    public class EmailMessage
    {
        public string Subject { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public string BodyRichText { get; set; }
        public string BodyText { get; set; }
        public string BCC { get; set; }
    }
}