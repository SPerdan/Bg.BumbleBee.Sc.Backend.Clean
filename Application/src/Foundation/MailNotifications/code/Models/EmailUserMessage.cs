using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Web;

namespace BG.Foundation.MailNotifications.Models
{
    [ExcludeFromCodeCoverage]
    public class EmailUserMessage : EmailMessage
    {
        public bool SendingMailToUser { get; set; }
    }
}