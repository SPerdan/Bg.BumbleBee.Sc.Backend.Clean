using BG.Foundation.AzureSearch.Infrastructure.Geolocation.Configuration;
using BG.Foundation.AzureSearch.Infrastructure.GeoLocation.SearchIndex;
using BG.Foundation.AzureSearch.Models.GeoLocation;
using BG.Foundation.AzureSearch.Services.GeoLocation;
using Microsoft.Azure.Search;
using Microsoft.Azure.Search.Models;
using NSubstitute;
using Sitecore.ContentSearch.Azure.Utils;
using Sitecore.ContentSearch.Utilities;
using Sitecore.Data;
using Sitecore.FakeDb;
using System;
using System.Collections.Generic;
using Xunit;

namespace BG.Foundation.AzureSearch.Tests.Services
{
    public class GeoLocationSearchServiceTests : IDisposable
    {
        private readonly Db _db;
        private readonly ICustomSearchIndexClient _substituteCustomSearchIndexClient;

        private const string ServiceName = "my-dummy-service";
        private const string ApiKey = "11111111111111111111111111111111";
        private const string IndexName = "bgwebsite_developments_master_geo_index";
        private const string IndexCatalog = "index-catalog";

        public GeoLocationSearchServiceTests()
        {
            _db = new Db();
            _db.Configuration.Settings["AzureSearchServiceName"] = "my-dummy-service";
            _db.Configuration.Settings["DevelopmentCompletedStatusPath"] = "/sitecore/content/Completed";

            _substituteCustomSearchIndexClient = Substitute.For<ICustomSearchIndexClient>();
        }

        // Will run after each test
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db?.Dispose();
            }
        }

        [Fact]
        public void GetSpatialResultsByDistance_Default_ReturnsValues()
        {
            SetCompletedStatus();
            var coordinates = new LocationCoordinates(51.489317, -0.168145);

            var expectedResults = SetResults();

            var searchIndexClient = new SearchIndexClient(ServiceName, IndexName, new SearchCredentials(ApiKey));

            _substituteCustomSearchIndexClient.CreateSearchIndex(ServiceName, IndexName, ApiKey)
                .ReturnsForAnyArgs(searchIndexClient);
            _substituteCustomSearchIndexClient.Search<GeoLocationSearchResultItem>("*", new SearchParameters())
                .ReturnsForAnyArgs(expectedResults);

            var indexConfiguration = new IndexConfiguration();
            var geoLocationSearchService = new GeoLocationSearchService(ServiceName, ApiKey, IndexName, _substituteCustomSearchIndexClient, indexConfiguration);
            var result = geoLocationSearchService.GetSpatialResultsByDistance(coordinates, 50, ID.NewID, "en");

            Assert.NotNull(result);
            Assert.Equal(expectedResults.Results.Count, result.Count);
        }

        [Fact]
        public void GetSpatialResultsByDistance_IndexNotFound_ReturnsEmptyList()
        {
            SetCompletedStatus();
            var coordinates = new LocationCoordinates(51.489317, -0.168145);

            var indexConfiguration = new IndexConfiguration();
            var geoLocationSearchService = new GeoLocationSearchService(ServiceName, ApiKey, "", _substituteCustomSearchIndexClient, indexConfiguration);
            var result = geoLocationSearchService.GetSpatialResultsByDistance(coordinates, 50, ID.NewID, "en");

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public void ExtractServiceName_Default_ReturnsValue()
        {
            const string connectionString = "serviceUrl=https://my-dummy-service.search.windows.net;apiVersion=2019-05-06;apiKey=11111111111111111111111111111111";
            const string expectedValue = "my-dummy-service";
            var dictionarySettings = ConnectionStringParser.Parse(connectionString);
            var indexConfiguration = new IndexConfiguration();

            var geoLocationSearchService = new GeoLocationSearchService(ServiceName, ApiKey, IndexName, _substituteCustomSearchIndexClient, indexConfiguration);

            var result = geoLocationSearchService.ExtractServiceName(dictionarySettings);

            Assert.NotNull(result);
            Assert.Equal(expectedValue, result);
        }

        [Fact]
        public void GetIndexName_Default_ReturnsValue()
        {
            var indexCatalogKey = (IndexName + Constants.IndexSettings.IndexCatalogSearch).ToUpperInvariant();
            var indexServiceName = IndexName.Replace("_", "-");
            var documentResult = new Document
            {
                { "key", indexCatalogKey },
                { "servicename", indexServiceName }
            };
            var expectedResults = new DocumentSearchResult
            {
                Count = 1,
                Results = new List<SearchResult>
                {
                    new SearchResult
                    {
                        Document = documentResult

                    }
                }
            };

            var searchIndexClient = new SearchIndexClient(ServiceName, IndexCatalog, new SearchCredentials(ApiKey));
            _substituteCustomSearchIndexClient.CreateSearchIndex(ServiceName, IndexCatalog, ApiKey)
                .ReturnsForAnyArgs(searchIndexClient);
            _substituteCustomSearchIndexClient.Search("*", new SearchParameters())
                .ReturnsForAnyArgs(expectedResults);

            var indexConfiguration = new IndexConfiguration();
            var geoLocationSearchService = new GeoLocationSearchService(ServiceName, ApiKey, IndexName, _substituteCustomSearchIndexClient, indexConfiguration);
            var result = geoLocationSearchService.GetIndexName(ServiceName, ApiKey);

            Assert.NotNull(result);
            Assert.Equal(indexServiceName, result);
        }

        [Fact]
        public void GetIndexName_NoIndex_ReturnsEmpty()
        {
            var searchIndexClient = new SearchIndexClient(ServiceName, IndexCatalog, new SearchCredentials(ApiKey));
            _substituteCustomSearchIndexClient.CreateSearchIndex(ServiceName, IndexCatalog, ApiKey)
                .ReturnsForAnyArgs(searchIndexClient);

            var indexConfiguration = new IndexConfiguration();
            var geoLocationSearchService = new GeoLocationSearchService(ServiceName, ApiKey, IndexName, _substituteCustomSearchIndexClient, indexConfiguration);
            var result = geoLocationSearchService.GetIndexName(ServiceName, ApiKey);

            Assert.Empty(result);
        }

        private static DocumentSearchResult<GeoLocationSearchResultItem> SetResults()
        {
            IList<SearchResult<GeoLocationSearchResultItem>> results = new List<SearchResult<GeoLocationSearchResultItem>>
            {
                new SearchResult<GeoLocationSearchResultItem>
                {
                    Document = new GeoLocationSearchResultItem
                    {
                        DevelopmentId = ID.NewID,
                        DynamicsRelatedDevelopmentId = IdHelper.NormalizeGuid(ID.NewID),
                        GeoLocation = new GeoLocationModel
                        {
                            Coordinates = new List<double> { 51.489316, -0.168144 }
                        }
                    }
                },
                new SearchResult<GeoLocationSearchResultItem>
                {
                    Document = new GeoLocationSearchResultItem
                    {
                        DevelopmentId = ID.NewID,
                        DynamicsRelatedDevelopmentId = IdHelper.NormalizeGuid(ID.NewID),
                        GeoLocation = new GeoLocationModel
                        {
                            Coordinates = new List<double> { 51.489315, -0.168143 }
                        }
                    }
                }
            };

            return new DocumentSearchResult<GeoLocationSearchResultItem>
            {
                Count = 2,
                Results = results
            };
        }

        private void SetCompletedStatus()
        {
            var dbStatus = new DbItem("Completed", ID.NewID)
            {
                new DbField("Value", Templates.Status.Fields.Value)
                {
                    Value = "Completed"
                }
            };

            _db.Add(dbStatus);
            _db.GetItem(dbStatus.ID);
        }
    }
}
