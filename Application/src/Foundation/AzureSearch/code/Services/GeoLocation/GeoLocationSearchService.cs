using BG.Foundation.AzureSearch.Infrastructure.Geolocation.Configuration;
using BG.Foundation.AzureSearch.Infrastructure.GeoLocation.SearchIndex;
using BG.Foundation.AzureSearch.Models.GeoLocation;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Microsoft.Azure.Search.Models;
using Sitecore;
using Sitecore.Configuration;
using Sitecore.ContentSearch.Azure.Utils;
using Sitecore.ContentSearch.Utilities;
using Sitecore.Data;
using System.Collections.Generic;
using System.Linq;

namespace BG.Foundation.AzureSearch.Services.GeoLocation
{
    [Service(typeof(IGeoLocationSearchService))]
    public class GeoLocationSearchService : IGeoLocationSearchService
    {
        private readonly IIndexConfiguration _indexingConfiguration;
        private readonly string _serviceName;
        private readonly string _apiKey;
        private readonly string _indexName;
        private readonly ICustomSearchIndexClient _customSearchIndexClient;

        public GeoLocationSearchService(IIndexConfiguration indexingConfiguration, ICustomSearchIndexClient customSearchIndexClient)
        {
            _indexingConfiguration = indexingConfiguration;
            _customSearchIndexClient = customSearchIndexClient;
        }

        public GeoLocationSearchService(string serviceName, string apiKey, string indexName, ICustomSearchIndexClient customSearchIndexClient, IIndexConfiguration indexingConfiguration)
        {
            _serviceName = serviceName;
            _apiKey = apiKey;
            _indexName = indexName;
            _customSearchIndexClient = customSearchIndexClient;
            _indexingConfiguration = indexingConfiguration;
        }

        public List<GeoLocationSearchResultItem> GetSpatialResultsByDistance(LocationCoordinates coordinate, double searchRadius, ID developmentId, string currentLanguage)
        {
            return GetComputedByCoordinate<GeoLocationSearchResultItem>(coordinate, searchRadius, developmentId, currentLanguage).ToList();
        }

        public IEnumerable<T> GetComputedByCoordinate<T>(LocationCoordinates coordinate, double settingsSearchRadius, ID developmentId, string currentLanguage) where T : GeoLocationSearchResultItem
        {
            var settingsDictionary = ConnectionStringParser.Parse(_indexingConfiguration.AzureSearchConnectionString);
            var apiKey = string.IsNullOrWhiteSpace(_apiKey) ? settingsDictionary[Constants.IndexSettings.ApiKey] : _apiKey;
            var serviceName = string.IsNullOrWhiteSpace(_serviceName) ? ExtractServiceName(settingsDictionary) : _serviceName;

            var azureIndex = string.IsNullOrWhiteSpace(_indexName) ? GetIndexName(serviceName, apiKey) : _indexName;
            if (string.IsNullOrWhiteSpace(azureIndex))
            {
                return new List<T>();
            }

            var completedStatusItem = ItemExtensions.GetItemByPath(Settings.GetSetting(Constants.Geolocation.DevelopmentCompletedStatusPath), false);
            var completedStatusValue = completedStatusItem.Fields[Templates.Status.Fields.Value].Value;

            var azureId = IdHelper.NormalizeGuid(developmentId);
            var fieldName = Settings.GetSetting(Constants.Geolocation.GeoLocationJsonFieldName, Constants.IndexFields.GeoLocation);

            var parameters = new SearchParameters
            {
                Filter = $"geo.distance({fieldName}, geography'POINT({coordinate.Longitude} {coordinate.Latitude})') le {settingsSearchRadius} and id_1 ne '{azureId}' and status_s ne '{completedStatusValue}' and compat_prefix__latestversion_b",
                OrderBy = new[] { $"geo.distance({fieldName}, geography'POINT({coordinate.Longitude} {coordinate.Latitude})') asc" }
            };

            var searchTerm = $"language_1:({currentLanguage})";

            _customSearchIndexClient.CreateSearchIndex(serviceName, azureIndex, apiKey);

            var results = _customSearchIndexClient.Search<T>(searchTerm, parameters);
            return results?.Results.Select(d => d.Document);
        }

        public string GetIndexName(string serviceName, string apiKey)
        {
            var indexCatalogKey = (string.Format(_indexingConfiguration.IndexName, Context.Database.Name.ToLower()) + Constants.IndexSettings.IndexCatalogSearch).ToUpperInvariant();
            //get index-catalog
            _customSearchIndexClient.CreateSearchIndex(serviceName, Constants.IndexSettings.IndexCatalog, apiKey);

            //create search params
            var indexCatalogParams = new SearchParameters
            {
                Filter = $"key eq '{indexCatalogKey}'"
            };

            //get active index name from index catalog (avoid returning an inactive index)
            var indexCatalogResults = _customSearchIndexClient.Search("*", indexCatalogParams)?.Results;

            if (indexCatalogResults == null || !indexCatalogResults.Any())
            {
                return string.Empty;
            }

            return indexCatalogResults[0].Document[Constants.IndexSettings.ServiceName].ToString();
        }

        public string ExtractServiceName(IReadOnlyDictionary<string, string> settingsDictionary)
        {
            var serviceUrl = settingsDictionary[Constants.IndexSettings.ServiceUrl];

            return serviceUrl.Replace(Constants.Geolocation.HttpsScheme, string.Empty)
                .Replace(Constants.Geolocation.SearchWindowsNet, string.Empty).Trim(new[] { '/' });
        }
    }
}