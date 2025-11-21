using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.Properties
{
    [ExcludeFromCodeCoverage]
    public class PropertyOptionUpgradesBuyingLivingModel
    {
        public bool ShowComponent { get; set; }
        public IEnumerable<OptionAndChoicesListElement> Boxes { get; set; }

    }
}