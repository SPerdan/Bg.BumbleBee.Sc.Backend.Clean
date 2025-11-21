using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ExternalWebAPI.Models.AdminPlusModels
{
    [ExcludeFromCodeCoverage]
    public class AdminPlusProperty : AdminPlusStatus
    {
        public AdminPlusProperty ()
        {
            FillingCabinet = new List<AdminPlusFilingCabinet>();
        }
        public DateTime? UpgradeDeadline { get; set; }
        public bool OptionsAndChoices { get; set; }
        public List<AdminPlusFilingCabinet> FillingCabinet { get; set; }
        public string PlotCode { get; set; }
        public DateTime? OptionsAndChoicesDeadline { get; set; }
        public string LanguageCode { get; set; }
        public bool Action { get; set; }
        public bool LivingGuide { get; set; }
        public bool BuyingGuide { get; set; }
        public int OptionsAndChoicesStatus { get; set; }
        public bool Upgrades { get; set; }
        public int UpgradeStatus { get; set; }
        public string SiteCode { get; set; }
        public string MarketingNumber { get; set; }
    }
}