using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.MailNotification
{
    [ExcludeFromCodeCoverage]
    public class MailNotificationModel
    {
        public Guid SearchId { get; set; }
        public string SearchLocation { get; set; }
        public string SearchBedrooms { get; set; }
        public string SearchPropertyType { get; set; }
        public string SearchPrice { get; set; }
        public string SearchLatitude { get; set; }
        public string SearchLongitude { get; set; }
        public string SearchBoundaryEntityType { get; set; }
        public string Email { get; set; }
        public IEnumerable<DevelopmentMailNotification> Items { get; set; }
    }
}