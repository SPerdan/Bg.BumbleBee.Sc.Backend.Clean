using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.OptionsAndChoices
{
    [ExcludeFromCodeCoverage]
    public class Styles : OptionAndChoicesBase
    {
        public Styles()
        {
            Schemes = new List<Schemes>();
        }
        public bool Selected { get; set; }
        public List<Schemes> Schemes { get; set; }
    }
}