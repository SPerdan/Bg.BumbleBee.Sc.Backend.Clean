using System.Diagnostics.CodeAnalysis;
using System.Xml.Serialization;

namespace BG.Feature.PortalFeed.Models
{
    [System.Serializable]
    [System.ComponentModel.DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    [XmlRoot(IsNullable = false)]
    [ExcludeFromCodeCoverage]
    public class PortalFeedDeveloper
    {
        [XmlElement("developer-region")]
        public PortalFeedDeveloperRegion DeveloperRegion { get; set; }

        [XmlAttribute("name")]
        public string Name { get; set; }
    }
}