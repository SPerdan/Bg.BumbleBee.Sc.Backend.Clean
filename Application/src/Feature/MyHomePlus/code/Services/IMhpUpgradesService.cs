using BG.Feature.MyHomePlus.Models;
using BG.Feature.MyHomePlus.Models.Upgrades;
using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.Upgrades;

namespace BG.Feature.MyHomePlus.Services
{
    public interface IMhpUpgradesService
    {
        UpgradesInfo GetUpgradesInfo(AdminPlusUpgradeParameters upgradeParameters);
        Upgrades GetUpgrades(AdminPlusUpgradeParameters upgradeParameters);
        AdminPlusStatus SetAdminPlusUpgrades(SetUpgrades upgrades, AdminPlusUpgradeParameters upgradesParameters);
    }
}