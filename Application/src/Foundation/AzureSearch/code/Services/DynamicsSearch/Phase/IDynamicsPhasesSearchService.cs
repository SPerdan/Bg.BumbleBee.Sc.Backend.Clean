using Sitecore.Data.Items;

namespace BG.Foundation.AzureSearch.Services.DynamicsSearch.Phase
{
    public interface IDynamicsPhasesSearchService
    {
        Item GetRelatedPhasePage(string dynamicsPhaseId);
    }
}