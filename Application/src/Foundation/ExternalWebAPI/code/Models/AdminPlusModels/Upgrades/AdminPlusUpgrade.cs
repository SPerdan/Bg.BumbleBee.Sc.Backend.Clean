using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.Upgrades
{
    [ExcludeFromCodeCoverage]
    public class AdminPlusUpgrade
    {
        public string CurrencySymbol { get; set; }
        public bool Selected { get; set; }
        public List<AdminPlusUpgradeOption> UpgradeOptions{ get; set; }
        public string Status { get; set; }
        public string Image { get; set; }
        public string Title { get; set; }
        public string Text { get; set; }
        public int Id { get; set; }
        public int HasMultipleOptions { get; set; }
    }
}