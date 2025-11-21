using BG.Feature.Developments.Models.DynamicsPhasesSearch;
using BG.Feature.Developments.Tests.SearchBase;
using Sitecore;
using Sitecore.Collections;
using Sitecore.ContentSearch.Utilities;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BG.Feature.Developments.Tests.ServicesTests
{
    public class DynamicsPhasesSearchServiceTests : IDisposable
    {
        Db _db { get; }

        private DbItem DbContextItem { get; }

        private FakeSiteContext SiteContext { get; }

        public DynamicsPhasesSearchServiceTests()
        {
            _db = new Db();
            DbContextItem = GetContextItem();
            Context.Item = _db.GetItem(DbContextItem.ID);

            SiteContext = SetFakeContext();
            _db.Configuration.Settings["DynamicsDataPhasesPath"] = "/Home/Data/DynamicsData/Phases";
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing && _db != null)
            {
                _db.Dispose();
            }
        }

        [Fact]
        public void SearchDynamicsPhase_Default_ReturnsModel()
        {
            using (new SiteContextSwitcher(SiteContext))
            {

                var indexItems = GetItems().ToList();
                var searchService = new TestableDynamicsPhasesSearchService(indexItems);

                var query = new DynamicsPhasesQuery()
                {
                    PhaseId = IdHelper.NormalizeGuid(indexItems.FirstOrDefault()?.PhaseId)
                };

                var result = searchService.SearchDynamicsPhase(query);

                Assert.NotNull(result);
                Assert.Equal(result.PhaseMarketingName, indexItems.FirstOrDefault()?.PhaseMarketingName);
            }
        }

        [Fact]
        public void SearchDynamicsPhase_IncorrectDynamicsPhaseId_ReturnsNull()
        {
            using (new SiteContextSwitcher(SiteContext))
            {
                var searchService = new TestableDynamicsPhasesSearchService(GetItems());

                var query = new DynamicsPhasesQuery()
                {
                    PhaseId = IdHelper.NormalizeGuid(ID.NewID)
                };

                var result = searchService.SearchDynamicsPhase(query);

                Assert.Null(result);
            }
        }

        [Fact]
        public void SearchDynamicsPhase_NoDynamicsPhases_ReturnsNull()
        {
            using (new SiteContextSwitcher(SiteContext))
            {
                var searchService = new TestableDynamicsPhasesSearchService(new List<DynamicsPhasesSearchResultItem>());

                var query = new DynamicsPhasesQuery()
                {
                    PhaseId = IdHelper.NormalizeGuid(ID.NewID)
                };

                var result = searchService.SearchDynamicsPhase(query);

                Assert.Null(result);
            }
        }

        private static IEnumerable<DynamicsPhasesSearchResultItem> GetItems()
        {
            return new List<DynamicsPhasesSearchResultItem>
            {
                new DynamicsPhasesSearchResultItem
                {
                    AllTemplates = new List<string> { IdHelper.NormalizeGuid(Templates.DynamicsData.Phase.ID) },
                    Language = "en",
                    PageId = ID.NewID,
                    IsLatestVersion = true,
                    PhaseId = IdHelper.NormalizeGuid(ID.NewID),
                    DevelopmentId = IdHelper.NormalizeGuid(ID.NewID),
                    PhaseMarketingName = "Phase 1"
                },
                new DynamicsPhasesSearchResultItem
                {
                    AllTemplates = new List<string> { IdHelper.NormalizeGuid(Templates.DynamicsData.Phase.ID) },
                    Language = "en",
                    PageId = ID.NewID,
                    IsLatestVersion = true,
                    PhaseId = IdHelper.NormalizeGuid(ID.NewID),
                    DevelopmentId = IdHelper.NormalizeGuid(ID.NewID),
                    PhaseMarketingName = "Phase 2"
                },
                new DynamicsPhasesSearchResultItem
                {
                    AllTemplates = new List<string> { IdHelper.NormalizeGuid(Templates.DynamicsData.Phase.ID) },
                    Language = "en",
                    PageId = ID.NewID,
                    IsLatestVersion = true,
                    PhaseId = IdHelper.NormalizeGuid(ID.NewID),
                    DevelopmentId = IdHelper.NormalizeGuid(ID.NewID),
                    PhaseMarketingName = "Phase 3"
                },
                new DynamicsPhasesSearchResultItem
                {
                    AllTemplates = new List<string> { IdHelper.NormalizeGuid(Templates.DynamicsData.Phase.ID) },
                    Language = "en",
                    PageId = ID.NewID,
                    IsLatestVersion = true,
                    PhaseId = IdHelper.NormalizeGuid(ID.NewID),
                    DevelopmentId = IdHelper.NormalizeGuid(ID.NewID),
                    PhaseMarketingName = "Phase 4"
                },
                new DynamicsPhasesSearchResultItem
                {
                    AllTemplates = new List<string> { IdHelper.NormalizeGuid(Templates.DynamicsData.Phase.ID)},
                    Language = "en",
                    PageId = ID.NewID,
                    IsLatestVersion = true,
                    PhaseId = IdHelper.NormalizeGuid(ID.NewID),
                    DevelopmentId = IdHelper.NormalizeGuid(ID.NewID),
                    PhaseMarketingName = "Phase 5"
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
                        new DbItem("Phases", ID.NewID)
                    }
                }
            };
            _db.Add(dbContextItem);

            return dbContextItem;
        }
    }
}
