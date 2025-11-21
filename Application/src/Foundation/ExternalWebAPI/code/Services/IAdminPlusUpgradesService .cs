using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.Upgrades;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.Upgrades.PostModels;

namespace BG.Foundation.ExternalWebAPI.Services
{
    public interface IAdminPlusUpgradesService
    {
	    AdminPlusUpgrades GetUpgrades(string userEmail, AdminPlusUpgradeParameters upgradesParameters);
	    AdminPlusStatus SetUpgrades(AdminPlusSetUpgrades adminPlusSetUpgrades);
	    AdminPlusStatus SetUpgrades(AdminPlusSetPreviewUpgrades adminPlusSetPreviewUpgrades);
    }
}
