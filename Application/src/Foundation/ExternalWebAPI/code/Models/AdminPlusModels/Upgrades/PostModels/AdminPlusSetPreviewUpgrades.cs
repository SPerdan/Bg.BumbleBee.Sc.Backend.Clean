using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.Upgrades.PostModels
{
    [ExcludeFromCodeCoverage]
    public class AdminPlusSetPreviewUpgrades 
    {
        public string SiteCode { get; set; }
        public string PlotCode { get; set; }
        public int CategorySetId { get; set; }
        public string Requests { get; set; }
    }
}