using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models
{
    [ExcludeFromCodeCoverage]
    public class PropertyDescriptionConfiguration
    {
        public string PropertyCode { get; set; }
        public bool ShowDynamicsBasedDescription { get; set; } = true;
        public bool ShowLeftSideDescription { get; set; } = true;
        public string CustomDescription { get; set; }
    }
}