using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Serialization;

namespace BG.Feature.PortalFeed.Models
{
    [System.Serializable]
    [System.ComponentModel.DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    [ExcludeFromCodeCoverage]
    public class PortalFeedDeveloperRegion
    {
        [XmlElement("development")]
        public List<PortalFeedDevelopment> Development { get; set; }

        [XmlAttribute("name")]
        public string Name { get; set; }
    }
}