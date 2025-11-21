using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.Properties
{
    [ExcludeFromCodeCoverage]
    public class PropertyIconButton
    {
        public string Url { get; set; }
        public string ActiveIconPath { get; set; }
        public string HoverIconPath { get; set; }
        public string DisabledIconPath { get; set; }
        public string Tooltip { get; set; }
        public string State { get; set; }
    }
}