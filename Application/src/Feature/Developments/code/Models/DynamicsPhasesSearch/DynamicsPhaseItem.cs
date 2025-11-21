using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.DynamicsPhasesSearch
{
    [ExcludeFromCodeCoverage]
    public class DynamicsPhaseItem
    {
        public ID Id { get; set; }
        public string DevelopmentId { get; set; }
        public string PhaseId { get; set; }
        public string PhaseMarketingName { get; set; }
    }
}