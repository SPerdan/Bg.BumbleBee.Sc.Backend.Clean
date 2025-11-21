using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.PhasesSearch
{
    [ExcludeFromCodeCoverage]
    public class PhaseItem
    {
        public ID PhaseId { get; set; }
        public string PhaseName { get; set; }
        public string PhaseDevelopmentName { get; set; }
        public string PhaseStatus { get; set; }
        public string PhaseAddress { get; set; }
        public string PhasePhoneNumber { get; set; }
        public string PhaseUrl { get; set; }
        public string DynamicsPhaseId { set; get; }
    }
}