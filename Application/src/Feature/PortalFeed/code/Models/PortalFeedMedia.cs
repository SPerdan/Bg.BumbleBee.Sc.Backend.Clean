using Sitecore.Data.Items;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Serialization;

namespace BG.Feature.PortalFeed.Models
{
    [Serializable]
    [System.ComponentModel.DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    [ExcludeFromCodeCoverage]
    public class PortalFeedMedia
    {
        [XmlIgnore]
        public MediaItem MediaItem { get; set; }

        [XmlElement("caption")]
        public string Caption { get; set; }
        
        [XmlElement("type")]
        public string Type { get; set; }
        
        [XmlElement("filename")]
        public string Filename { get; set; }
    }
}