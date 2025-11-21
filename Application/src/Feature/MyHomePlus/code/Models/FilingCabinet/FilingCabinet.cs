using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.FilingCabinet
{
    [ExcludeFromCodeCoverage]
    public class FilingCabinet : AdminPlusStatus
    {
        public string Title { get; set; }
        public List<TabItem> TabItems { get; set; }
        public string PlotCode { get; set; }
        public string SiteCode { get; set; }
    }
}