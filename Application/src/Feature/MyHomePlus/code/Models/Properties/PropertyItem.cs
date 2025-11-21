using BG.Foundation.BumbleBeeScSettings.Models;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.Properties
{
    [ExcludeFromCodeCoverage]
    public class PropertyItem
    {
        public ViewButton PropertyNumber { get; set; }
        public int? PropertyBedrooms { get; set; }
        public string PropertyPrice { get; set; }
        public string PropertyStatus { get; set; }
        public PropertyIconButton PropertyActionRequired { get; set; }
        public PropertyIconButton PropertyFilingCabinet { get; set; }
        public PropertyIconButton PropertyBuyingGuide { get; set; }
        public PropertyIconButton PropertyOptionsAndChoices { get; set; }
        public PropertyIconButton PropertyUpgrades { get; set; }
        public PropertyIconButton PropertyLivingGuide { get; set; }
    }
}