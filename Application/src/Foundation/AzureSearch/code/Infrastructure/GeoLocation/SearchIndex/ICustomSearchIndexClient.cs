using BG.Foundation.AzureSearch.Models.GeoLocation;
using Microsoft.Azure.Search;
using Microsoft.Azure.Search.Models;

namespace BG.Foundation.AzureSearch.Infrastructure.GeoLocation.SearchIndex
{
    public interface ICustomSearchIndexClient
    {
        SearchIndexClient CreateSearchIndex(string searchServiceName, string indexName, string apiKey);
        DocumentSearchResult<T> Search<T>(string searchTerm, SearchParameters parameters) where T : GeoLocationSearchResultItem;
        DocumentSearchResult Search(string searchTerm, SearchParameters parameters);
    }
}
