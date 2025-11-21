using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Serialization;

namespace BG.Feature.PortalFeed.Models
{
    [Serializable]
    [System.ComponentModel.DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    [ExcludeFromCodeCoverage]
    public class PortalFeedProperty
    {
        [XmlElement("name-number")]
        public string NameNumber { get; set; }

        [XmlElement("price")]
        public double? Price { get; set; }

        [XmlElement("bedrooms")]
        public int? Bedrooms { get; set; }

        [XmlElement("status")]
        public string Status { get; set; }

        [XmlElement("description")]
        public CData Description { get; set; }

        [XmlElement("property-type")]
        public string PropertyType { get; set; }

        [XmlElement("media")]
        public List<PortalFeedMedia> Media { get; set; }

        [XmlElement("price-qualifier")]
        public string PriceQualifier { get; set; }
    }
}