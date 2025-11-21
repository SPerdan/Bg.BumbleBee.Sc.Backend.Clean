using Sitecore.ContentSearch;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.AzureSearch.Models.DynamicsSearch.Phase
{
    [ExcludeFromCodeCoverage]
    public class DynamicsPhasesSearchResultItem : BaseSearchResultItem
    {
        [IndexField(Constants.IndexFields.DynamicsSearch.Phase.PhaseId)]
        public string PhaseId { get; set; }

        [IndexField(Constants.IndexFields.DynamicsSearch.Phase.UpdateDate)]
        public System.DateTime UpdatedDate { get; set; }
    }
}