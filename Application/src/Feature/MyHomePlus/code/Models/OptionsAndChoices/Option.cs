using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.OptionsAndChoices
{
    [ExcludeFromCodeCoverage]
    public class Option : OptionAndChoicesBase
    {
        public Option()
        {
            Features = new List<OptionFeature>();
        }
        public bool Selected { get; set; }
        public string Image { get; set; }
        public string Description { get; set; }
        public string Text { get; set; }
        public List<OptionFeature> Features { get; set; }
        public string SaveSelectionButtonAction { get; set; }
    }
}