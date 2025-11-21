using BG.Foundation.AzureSearch.Models.GeoLocation;
using Microsoft.Azure.Search;
using Microsoft.Azure.Search.Models;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.AzureSearch.Infrastructure.GeoLocation.SearchIndex
{
    [ExcludeFromCodeCoverage]
    public class CustomSearchIndexClient : ICustomSearchIndexClient
    {
        private SearchIndexClient _searchIndexClient;

        public SearchIndexClient CreateSearchIndex(string searchServiceName, string indexName, string apiKey)
        {
            _searchIndexClient = new SearchIndexClient(searchServiceName, indexName, new SearchCredentials(apiKey));
            return _searchIndexClient;
        }

        public DocumentSearchResult<T> Search<T>(string searchTerm, SearchParameters parameters) where T : GeoLocationSearchResultItem
        {
            return _searchIndexClient.Documents.Search<T>(searchTerm, parameters);
        }

        public DocumentSearchResult Search(string searchTerm, SearchParameters parameters)
        {
            return _searchIndexClient.Documents.Search(searchTerm, parameters);
        }
    }
}