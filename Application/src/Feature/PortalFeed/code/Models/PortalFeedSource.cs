using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Serialization;

namespace BG.Feature.PortalFeed.Models
{
    [Serializable]
    [System.ComponentModel.DesignerCategory("code")]
    [XmlRoot(Namespace = "http://www.rightmove.co.uk/adf/rightmoveV4n.xsd", IsNullable = false, ElementName = "source")]
    [ExcludeFromCodeCoverage]
    public class PortalFeedSource
    {
        [XmlElement("version")]
        public string Version { get; set; }
        
        [XmlElement("name")]
        public string Name { get; set; }

        [XmlElement("Created")]
        public string Created { get; set; }

        [XmlElementAttribute("developer")]
        public List<PortalFeedDeveloper> Developer { get; set; }

    }
}