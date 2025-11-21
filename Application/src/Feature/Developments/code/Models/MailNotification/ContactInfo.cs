using System;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.MailNotification
{
    [ExcludeFromCodeCoverage]
    public class ContactInfo
    {
        public Guid ContactId { get; set; }
        public string EmailAddress { get; set; }
    }
}