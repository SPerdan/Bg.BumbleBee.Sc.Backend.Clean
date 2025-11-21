using BG.Feature.Developments.Models.PropertiesSearch;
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
    public class PropertiesSearchServiceTests
    {
        Db _db { get; }

        private DbItem DbContextItem { get; }

        private FakeSiteContext SiteContext { get; }

        public PropertiesSearchServiceTests()
        {
            _db = new Db();
            DbContextItem = GetContextItem();
            Context.Item = _db.GetItem(DbContextItem.ID);

            SiteContext = SetFakeContext();
            _db.Configuration.Settings["PropertiesFolder"] = "/Home/Data/DynamicsData/Properties";
        }

        [Fact]
        public void SearchCommercialUnits_Default_ReturnsAllData()
        {
            using (new SiteContextSwitcher(SiteContext))
            {
                var searchService = new TestablePropertiesSearchService(GetItems());

                var query = new PropertiesQuery();

                var result = searchService.SearchProperties(query);

                Assert.NotNull(result);
                Assert.Equal(GetItems().Count(), result.Count());
            }
        }

        [Fact]
        public void SearchProperties_FilterByDevelopmentId_ReturnsFilteredData()
        {
            using (new SiteContextSwitcher(SiteContext))
            {
                var indexedItems = GetItems().ToList();
                var searchService = new TestablePropertiesSearchService(indexedItems);

                var query = new PropertiesQuery
                {
                    DevelopmentId = IdHelper.NormalizeGuid(indexedItems.FirstOrDefault()?.DevelopmentId)
                };

                var result = searchService.SearchProperties(query);

                Assert.NotNull(result);
                Assert.Single(result);
            }
        }

        [Fact]
        public void SearchProperties_FilterByPhaseId_ReturnsFilteredData()
        {
            using (new SiteContextSwitcher(SiteContext))
            {
                var indexedItems = GetItems().ToList();
                var searchService = new TestablePropertiesSearchService(indexedItems);

                var query = new PropertiesQuery
                {
                    PhaseId = IdHelper.NormalizeGuid(indexedItems.FirstOrDefault()?.PhaseId)
                };

                var result = searchService.SearchProperties(query);

                Assert.NotNull(result);
                Assert.Single(result);
            }
        }

        [Fact]
        public void SearchProperties_FromPrice_ReturnsFilteredData()
        {
            using (new SiteContextSwitcher(SiteContext))
            {
                var indexedItems = GetItems().ToList();
                var searchService = new TestablePropertiesSearchService(indexedItems);

                var query = new PropertiesQuery
                {
                    SelectedPrice = "300000+"
                };

                var result = searchService.SearchProperties(query);

                Assert.NotNull(result);
                Assert.Equal(3, result.Count());
            }
        }

        [Fact]
        public void SearchProperties_AppliedFilters_ReturnsFilteredData()
        {
            using (new SiteContextSwitcher(SiteContext))
            {
                var indexedItems = GetItems().ToList();
                var searchService = new TestablePropertiesSearchService(indexedItems);

                var query = new PropertiesQuery
                {
                    SelectedPrice = "400000",
                    SelectedNoOfBedrooms = "3"
                };

                var result = searchService.SearchProperties(query);

                Assert.NotNull(result);
                Assert.Single(result);
            }
        }

        [Fact]
        public void SearchProperties_NoProperties_ReturnsEmptyResult()
        {
            using (new SiteContextSwitcher(SiteContext))
            {
                var searchService = new TestablePropertiesSearchService(new List<PropertiesSearchResultItem>());

                var query = new PropertiesQuery();

                var result = searchService.SearchProperties(query);

                Assert.NotNull(result);
                Assert.Empty(result);
            }
        }

        [Fact]
        public void SearchProperties_FilterByHelpToBuy_ReturnsFilteredData()
        {
            using (new SiteContextSwitcher(SiteContext))
            {
                var indexedItems = GetItems().ToList();
                var searchService = new TestablePropertiesSearchService(indexedItems);

                var query = new PropertiesQuery
                {
                    HelpToBuy = "Yes"
                };

                var result = searchService.SearchProperties(query);

                Assert.NotNull(result);
                Assert.Equal(2, result.Count());
            }
        }

        private static IEnumerable<PropertiesSearchResultItem> GetItems()
        {
            return new List<PropertiesSearchResultItem>
            {
                new PropertiesSearchResultItem
                {
                    AllTemplates = new List<string> { IdHelper.NormalizeGuid(Templates.DynamicsData.Property.ID)},
                    Language = "en",
                    PageId = ID.NewID,
                    DevelopmentId = IdHelper.NormalizeGuid(ID.NewID),
                    PhaseId =  IdHelper.NormalizeGuid(ID.NewID),
                    IsLatestVersion = true,
                    PropertyPrice = 300000,
                    PropertyNoOfBedrooms = 3,
                    PropertyType = "Flat",
                    HelpToBuy = "No"
                },
                new PropertiesSearchResultItem
                {
                    AllTemplates = new List<string> { IdHelper.NormalizeGuid(Templates.DynamicsData.Property.ID)},
                    Language = "en",
                    PageId = ID.NewID,
                    DevelopmentId = IdHelper.NormalizeGuid(ID.NewID),
                    PhaseId =  IdHelper.NormalizeGuid(ID.NewID),
                    IsLatestVersion = true,
                    PropertyPrice = 500000,
                    PropertyNoOfBedrooms = 4,
                    PropertyType = "Apartment",
                    HelpToBuy = "No"
                },
                new PropertiesSearchResultItem
                {
                    AllTemplates = new List<string> { IdHelper.NormalizeGuid(Templates.DynamicsData.Property.ID)},
                    Language = "en",
                    PageId = ID.NewID,
                    DevelopmentId = IdHelper.NormalizeGuid(ID.NewID),
                    PhaseId =  IdHelper.NormalizeGuid(ID.NewID),
                    IsLatestVersion = true,
                    PropertyPrice = 200000,
                    PropertyNoOfBedrooms = 0,
                    PropertyType = "Studio",
                    HelpToBuy = "No"
                },
                new PropertiesSearchResultItem
                {
                    AllTemplates = new List<string> { IdHelper.NormalizeGuid(Templates.DynamicsData.Property.ID)},
                    Language = "en",
                    PageId = ID.NewID,
                    DevelopmentId = IdHelper.NormalizeGuid(ID.NewID),
                    PhaseId =  IdHelper.NormalizeGuid(ID.NewID),
                    IsLatestVersion = true,
                    PropertyPrice = 600000,
                    PropertyNoOfBedrooms = 3,
                    PropertyType = "House",
                    HelpToBuy = "Yes"
                },
                new PropertiesSearchResultItem
                {
                    AllTemplates = new List<string> { IdHelper.NormalizeGuid(Templates.DynamicsData.Property.ID)},
                    Language = "en",
                    PageId = ID.NewID,
                    DevelopmentId = IdHelper.NormalizeGuid(ID.NewID),
                    PhaseId =  IdHelper.NormalizeGuid(ID.NewID),
                    IsLatestVersion = true,
                    PropertyPrice = null,
                    PropertyNoOfBedrooms = null,
                    PropertyType = "Flat",
                    HelpToBuy = "Yes"
                }
            };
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
