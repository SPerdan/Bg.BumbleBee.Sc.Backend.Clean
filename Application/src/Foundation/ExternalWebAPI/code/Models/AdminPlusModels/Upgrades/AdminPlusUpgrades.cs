using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.Upgrades
{
    [ExcludeFromCodeCoverage]
    public class AdminPlusUpgrades : AdminPlusStatus
    {
        public AdminPlusUpgrades()
        {
            Upgrades = new List<AdminPlusUpgrade>();
        }
        public int Status { get; set; }
        public List<AdminPlusUpgrade> Upgrades { get; set; }
        public int Id { get; set; }
    }
}