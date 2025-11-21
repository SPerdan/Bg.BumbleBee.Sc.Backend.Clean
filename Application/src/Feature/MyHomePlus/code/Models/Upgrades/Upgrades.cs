using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.Upgrades
{
    [ExcludeFromCodeCoverage]
    public class Upgrades : AdminPlusStatus
    {
        public Upgrades()
        {
            UpgradesDataList = new List<Upgrade>();
        }
        public int Id { get; set; }
        public int Status { get; set; }
        public List<Upgrade> UpgradesDataList { get; set; }
        public bool IsPurchaser { get; set; }
    }
}