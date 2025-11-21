using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.OptionsAndChoices
{
    [ExcludeFromCodeCoverage]
    public class AdminPlusFeature : AdminPlusOptionsBase
    {
        public string ToolTipTitle { get; set; }
        public string Image { get; set; }
        public string Description { get; set; }
        public string PositionX { get; set; }
        public string PositionY { get; set; }
        public string ToolTipDescription { get; set; }
    }
}