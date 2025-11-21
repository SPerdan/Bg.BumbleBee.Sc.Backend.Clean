using BG.Feature.Developments.Models.CollectionMapsSearch;
using BG.Feature.Developments.Tests.SearchBase;
using Sitecore;
using Sitecore.Collections;
using Sitecore.ContentSearch.Utilities;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BG.Feature.Developments.Tests.ServicesTests
{
    public class CollectionMapsSearchServiceTests
    {
        Db _db { get; }

        private DbItem DbContextItem { get; }

        private FakeSiteContext SiteContext { get; }

        public CollectionMapsSearchServiceTests()
        {
            _db = new Db();
            DbContextItem = GetContextItem();
            Context.Item = _db.GetItem(DbContextItem.ID);

            SiteContext = SetFakeContext();
            _db.Configuration.Settings["CollectionMapsFolder"] = "/Home/Data/DynamicsCollectionData";
        }

        [Fact]
        public void CollectionMapsSearch_ReturnsCollectionMapData()
        {
            using (new SiteContextSwitcher(SiteContext))
            {
                var searchService = new TestableCollectionMapsSearchService(GetItems());

                var query = new CollectionMapsQuery();

                var result = searchService.SearchCollectionMapsService(query);

                Assert.NotNull(result);
                Assert.Equal(GetItems().Count(), result.Count());
            }
        }

        /// <summary>
        /// Tests for filtered results list. Result list should contain a single item.
        /// </summary>
        [Fact]
        public void CollectionMapsSearch_FilterByCollectionId_ReturnsFilteredData()
        {
            using (new SiteContextSwitcher(SiteContext))
            {
                var collectionId = ID.NewID.ToString();
                var items = GetItems(collectionId);
                var searchService = new TestableCollectionMapsSearchService(items);

                var query = new CollectionMapsQuery();
                query.CollectionId = collectionId;

                var result = searchService.SearchCollectionMapsService(query);

                Assert.NotNull(result);
                Assert.Equal(items.Count(c => c.CollectionId == collectionId), result.Count());
            }
        }

        private static IEnumerable<CollectionMapsSearchResultItem> GetItems(string collectionId = null)
        {
            if (collectionId == null)
            {
                collectionId = ID.NewID.ToString();
            }

            var list = new List<CollectionMapsSearchResultItem>();

            list.Add(new CollectionMapsSearchResultItem
            {
                AllTemplates = new List<string> { IdHelper.NormalizeGuid(Templates.DynamicsData.CollectionMap.ID) },
                Language = "en",
                PageId = ID.NewID,
                CollectionPropertyMapID = ID.NewID.ToString(),
                CollectionId = collectionId,
                PropertyId = ID.NewID.ToString()
            });

            list.Add(new CollectionMapsSearchResultItem
            {
                AllTemplates = new List<string> { IdHelper.NormalizeGuid(Templates.DynamicsData.CollectionMap.ID) },
                Language = "en",
                PageId = ID.NewID,
                CollectionPropertyMapID = ID.NewID.ToString(),
                CollectionId = ID.NewID.ToString(),
                PropertyId = ID.NewID.ToString()
            });

            list.Add(new CollectionMapsSearchResultItem
            {
                AllTemplates = new List<string> { IdHelper.NormalizeGuid(Templates.DynamicsData.CollectionMap.ID) },
                Language = "en",
                PageId = ID.NewID,
                CollectionPropertyMapID = ID.NewID.ToString(),
                CollectionId = ID.NewID.ToString(),
                PropertyId = ID.NewID.ToString()
            });

            list.Add(new CollectionMapsSearchResultItem
            {
                AllTemplates = new List<string> { IdHelper.NormalizeGuid(Templates.DynamicsData.CollectionMap.ID) },
                Language = "en",
                PageId = ID.NewID,
                CollectionPropertyMapID = ID.NewID.ToString(),
                CollectionId = ID.NewID.ToString(),
                PropertyId = ID.NewID.ToString()
            });

            list.Add(new CollectionMapsSearchResultItem
            {
                AllTemplates = new List<string> { IdHelper.NormalizeGuid(Templates.DynamicsData.CollectionMap.ID) },
                Language = "en",
                PageId = ID.NewID,
                CollectionPropertyMapID = ID.NewID.ToString(),
                CollectionId = ID.NewID.ToString(),
                PropertyId = ID.NewID.ToString()
            });

            return list;
        }

        private static FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary()
            {
                ["rootPath"] = "/sitecore/content",
                ["database"] = "master"
            });
        }

        private DbItem GetContextItem()
        {
            var dbContextItem = new DbItem("Home", ID.NewID)
            {
                new DbItem("Data", ID.NewID)
                {
                    new DbItem("DynamicsData", ID.NewID)
                    {
                        new DbItem("Properties", ID.NewID)
                    }
                }
            };
            _db.Add(dbContextItem);

            return dbContextItem;
        }
    }
}
