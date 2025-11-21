using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.OptionsAndChoices
{
    [ExcludeFromCodeCoverage]
    public class OptionFeature : OptionAndChoicesBase
    {
        public string ToolTipTitle { get; set; }
        public string Image { get; set; }
        public string Description { get; set; }
        public string PositionX { get; set; }
        public string PositionY { get; set; }
        public string ToolTipDescription { get; set; }
    }
}

