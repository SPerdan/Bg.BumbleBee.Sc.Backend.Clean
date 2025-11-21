using BG.Feature.Developments.Models.DevelopmentsSearch;
using Sitecore.ContentSearch;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.PhasesSearch
{
    [ExcludeFromCodeCoverage]
    public class PhasesSearchResultItem : BaseSearchResultItem
    {
        [IndexField(Constants.IndexFields.Name)]
        public string PhaseName { get; set; }

        [IndexField(Constants.IndexFields.DevelopmentName)]
        public string PhaseDevelopmentName { get; set; }

        [IndexField(Constants.IndexFields.Url)]
        public string PhaseUrl { get; set; }

        [IndexField(Constants.IndexFields.Status)]
        public string PhaseStatus { get; set; }

        [IndexField(Constants.IndexFields.Address)]
        public string PhaseAddress { get; set; }

        [IndexField(Constants.IndexFields.PhoneNumber)]
        public string PhasePhoneNumber { get; set; }

        [IndexField(Constants.IndexFields.DynamicsPhaseId)]
        public string DynamicsPhaseId { get; set; }

        [IndexField(Constants.IndexFields.IsAvailable)]
        public bool IsAvailable { get; set; }
    }
}