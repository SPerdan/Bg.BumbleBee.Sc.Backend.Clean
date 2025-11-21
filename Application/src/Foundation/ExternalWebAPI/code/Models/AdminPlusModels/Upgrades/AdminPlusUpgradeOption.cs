using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.Upgrades
{
    [ExcludeFromCodeCoverage]
    public class AdminPlusUpgradeOption
    {
        public bool Selected { get; set; }
        public int ShowPOA { get; set; }
        public string Status { get; set; }
        public string Image { get; set; }
        public string Price { get; set; }
        public string Title { get; set; }
        public string Text { get; set; }
        public int Id { get; set; }
    }
}