using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models
{
    [ExcludeFromCodeCoverage]
    public class PropertyEnergyEfficiencyRating
    {
        public string BandName { get; set; }

        public string BandRange { get; set; }

        public string BandColor { get; set; }

        public string CurrentEnergyEfficiencyRate { get; set; }

        public string Description { get; set; }
    }
}