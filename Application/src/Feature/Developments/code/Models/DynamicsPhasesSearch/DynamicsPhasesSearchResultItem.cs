using BG.Feature.Developments.Models.DevelopmentsSearch;
using Sitecore.ContentSearch;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.Developments.Models.DynamicsPhasesSearch
{
    [ExcludeFromCodeCoverage]
    public class DynamicsPhasesSearchResultItem : BaseSearchResultItem
    {
        [IndexField(Constants.IndexFields.DevelopmentId)]
        public string DevelopmentId { get; set; }

        [IndexField(Constants.IndexFields.PhaseId)]
        public string PhaseId { get; set; }

        [IndexField(Constants.IndexFields.PhaseMarketingName)]
        public string PhaseMarketingName { get; set; }

        [IndexField(Constants.IndexFields.UpdateDate)]
        public System.DateTime UpdatedDate { get; set; }
    }
}