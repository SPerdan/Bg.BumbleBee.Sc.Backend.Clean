using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.Upgrades.PostModels
{
    [ExcludeFromCodeCoverage]
    public class AdminPlusSetUpgrade 
    {
        public int CategoryId { get; set; }
        public int OptionId { get; set; }
    }
}