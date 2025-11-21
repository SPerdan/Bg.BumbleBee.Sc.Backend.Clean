using BG.Feature.GlobalSearch.Models;

namespace BG.Feature.GlobalSearch.Services
{
    public interface IGlobalSearchService
    {
        GlobalSearchResults SearchGlobalItems(IGlobalSearchQuery query);
    }
}
