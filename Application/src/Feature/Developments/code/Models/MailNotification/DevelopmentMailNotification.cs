using BG.Feature.Developments.Models.PropertiesSearch;
using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.MailNotification
{
    [ExcludeFromCodeCoverage]
    public class DevelopmentMailNotification
    {
        public Item DevelopmentPage { get; set; }
        public IEnumerable<PropertyItem> Properties { get; set; }

        public DevelopmentMailNotification()
        {
            Properties = new List<PropertyItem>();
        }
    }
}