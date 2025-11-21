using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.OptionsAndChoices
{
    [ExcludeFromCodeCoverage]
    public class Schemes : OptionAndChoicesBase
    {
        public bool Selected { get; set; }
        public string Image { get; set; }
        public string Description { get; set; }
        public string ButtonText { get; set; }
        public string ButtonAction { get; set; }
        public string ButtonTooltip { get; set; }
        public string SelectionText { get; set; }
    }
}