using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.Upgrades.PostModels
{
    [ExcludeFromCodeCoverage]
    public class AdminPlusSetUpgrades 
    {
        public string UserEmail { get; set; }
        public string SiteCode { get; set; }
        public string PlotCode { get; set; }
        public int CategorySetId { get; set; }
        public int IsConfirmed { get; set; }
        public int SubmittedByCustomer { get; set; }
        public string Requests { get; set; }
    }
}