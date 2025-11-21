using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models
{
    [ExcludeFromCodeCoverage]
    public class BuyingProcessModel
    {
        public string Title { get; set; }
        public IEnumerable<BuyingProcessTab> Tabs { get; set; }
        public string SiteCode { get; set; }
        public string PlotCode { get; set; }
        public bool HasOptionsAndChoices { get; set; }
    }
}