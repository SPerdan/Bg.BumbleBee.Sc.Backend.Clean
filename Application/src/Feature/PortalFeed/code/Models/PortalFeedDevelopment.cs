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
    public class PortalFeedDevelopment
    {
        [XmlElement("address1")]
        public CData Address1 { get; set; }

        [XmlElement("address2")]
        public CData Address2 { get; set; }

        [XmlElement("address3")]
        public string Address3 { get; set; }

        [XmlElement("town")]
        public CData Town { get; set; }

        [XmlElement("postcode")]
        public string Postcode { get; set; }

        [XmlElement("telephone")]
        public CData Telephone { get; set; }

        [XmlElement("fax")]
        public string Fax { get; set; }

        [XmlElement("email")]
        public CData Email { get; set; }

        [XmlElement("price-min")]
        public string PriceMin { get; set; }

        [XmlElement("price-max")]
        public string PriceMax { get; set; }

        [XmlElement("summary")]
        public CData Summary { get; set; }

        [XmlElement("description")]
        public CData Description { get; set; }

        [XmlElement("campaign")]
        public string Campaign { get; set; }

        [XmlElement("specification")]
        public string Specification { get; set; }

        [XmlElement("directions")]
        public string Directions { get; set; }

        [XmlElement("shopping")]
        public string Shopping { get; set; }

        [XmlElement("leisure")]
        public string Leisure { get; set; }

        [XmlElement("education")]
        public string Education { get; set; }

        [XmlElement("transport")]
        public string Transport { get; set; }

        [XmlElement("health")]
        public string Health { get; set; }

        [XmlElement("disclaimer")]
        public string Disclaimer { get; set; }

        [XmlElement("opening-hours")]
        public CData OpeningHours { get; set; }

        [XmlElement("media")]
        public List<PortalFeedMedia> Media { get; set; }

        [XmlElement("plot")]
        public List<PortalFeedProperty> Plot { get; set; }

        [XmlAttribute("code")]
        public string Code { get; set; }

        [XmlAttribute("name")]
        public string Name { get; set; }

        [XmlIgnore]
        public string Brand { get; set; }
    }
}