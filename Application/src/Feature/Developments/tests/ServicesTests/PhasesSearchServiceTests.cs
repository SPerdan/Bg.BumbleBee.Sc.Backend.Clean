using BG.Feature.Developments.Models.PhasesSearch;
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
    public class PhasesSearchServiceTests : IDisposable
    {
        private readonly Db _db;

        private DbItem DbContextItem { get; }

        private FakeSiteContext SiteContext { get; }

        public PhasesSearchServiceTests()
        {
            _db = new Db();
            DbContextItem = GetContextItem();
            Context.Item = _db.GetItem(DbContextItem.ID);

            SiteContext = SetFakeContext();
        }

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
        public void SearchPhases_Default_ReturnsModel()
        {
            using (new SiteContextSwitcher(SiteContext))
            {
                var searchService = new TestablePhasesSearchService(GetItems());

                var query = new PhasesQuery();

                var result = searchService.SearchPhases(query);

                Assert.NotNull(result);
                Assert.Equal(GetItems().Count(), result.Count());
            }
        }

        [Fact]
        public void SearchPhases_FilterPhaseOnDynamicsIds_ReturnsFilteredData()
        {
            using (new SiteContextSwitcher(SiteContext))
            {
                var indexedItems = GetItems().ToList();
                var searchService = new TestablePhasesSearchService(indexedItems);

                var query = new PhasesQuery
                {
                    DynamicsPhaseIds = indexedItems.Select(x => x.DynamicsPhaseId)
                };

                var result = searchService.SearchPhases(query);

                Assert.NotNull(result);
                Assert.Equal(GetItems().Count(), result.Count());
            }
        }

        [Fact]
        public void SearchPhases_FilterPhaseOnIsAvailable_ReturnsFilteredData()
        {
            using (new SiteContextSwitcher(SiteContext))
            {
                var indexedItems = GetItems().ToList();
                var searchService = new TestablePhasesSearchService(indexedItems);

                var query = new PhasesQuery
                {
                    DynamicsPhaseIds = indexedItems.Where(x => x.IsAvailable).Select(x => x.DynamicsPhaseId)
                };

                var result = searchService.SearchPhases(query);

                Assert.NotNull(result);
                Assert.Equal(GetItems().Count(), result.Count());
            }
        }

        [Fact]
        public void SearchPhases_NoPhases_ReturnsEmptyResult()
        {
            using (new SiteContextSwitcher(SiteContext))
            {
                var searchService =
                    new TestablePhasesSearchService(new List<PhasesSearchResultItem>());

                var query = new PhasesQuery();

                var result = searchService.SearchPhases(query);

                Assert.NotNull(result);
                Assert.Empty(result);
            }
        }

        private static IEnumerable<PhasesSearchResultItem> GetItems()
        {
            return new List<PhasesSearchResultItem>
            {
                new PhasesSearchResultItem
                {
                    AllTemplates = new List<string> {IdHelper.NormalizeGuid(Templates.Pages.PhasePage.ID)},
                    Language = "en",
                    PageId = ID.NewID,
                    IsLatestVersion = true,
                    PhaseName = "Phase 4",
                    PhaseDevelopmentName = "Development 4",
                    PhaseUrl ="DevelopmentCity/Development 4/Phase 4",
                    PhaseStatus = "Available",
                    PhaseAddress ="London",
                    PhasePhoneNumber ="",
                    DynamicsPhaseId= IdHelper.NormalizeGuid(ID.NewID),
                    IsAvailable = true
                },
                new PhasesSearchResultItem
                {
                    AllTemplates = new List<string> {IdHelper.NormalizeGuid(Templates.Pages.PhasePage.ID)},
                    Language = "en",
                    PageId = ID.NewID,
                    IsLatestVersion = true,
                    PhaseName = "Phase 5",
                    PhaseDevelopmentName = "Development 5",
                    PhaseUrl ="DevelopmentCity/Development 5/Phase 5",
                    PhaseStatus = "Available",
                    PhaseAddress ="London",
                    PhasePhoneNumber ="",
                    DynamicsPhaseId= IdHelper.NormalizeGuid(ID.NewID),
                    IsAvailable = true
                },
                new PhasesSearchResultItem
                {
                    AllTemplates = new List<string> {IdHelper.NormalizeGuid(Templates.Pages.PhasePage.ID)},
                    Language = "en",
                    PageId = ID.NewID,
                    IsLatestVersion = true,
                    PhaseName = "Phase 1",
                    PhaseDevelopmentName = "Development 1",
                    PhaseUrl ="DevelopmentCity/Development 1/Phase 1",
                    PhaseStatus = "Available",
                    PhaseAddress ="London",
                    PhasePhoneNumber ="",
                    DynamicsPhaseId= IdHelper.NormalizeGuid(ID.NewID),
                    IsAvailable = true
                },
                new PhasesSearchResultItem
                {
                    AllTemplates = new List<string> {IdHelper.NormalizeGuid(Templates.Pages.PhasePage.ID)},
                    Language = "en",
                    PageId = ID.NewID,
                    IsLatestVersion = true,
                    PhaseName = "Phase 2",
                    PhaseDevelopmentName = "Development 2",
                    PhaseUrl ="DevelopmentCity/Development 2/Phase 2",
                    PhaseStatus = "Available",
                    PhaseAddress ="London",
                    PhasePhoneNumber ="",
                    DynamicsPhaseId= IdHelper.NormalizeGuid(ID.NewID),
                    IsAvailable = true
                },
                new PhasesSearchResultItem
                {
                    AllTemplates = new List<string> {IdHelper.NormalizeGuid(Templates.Pages.PhasePage.ID)},
                    Language = "en",
                    PageId = ID.NewID,
                    IsLatestVersion = true,
                    PhaseName = "Phase 3",
                    PhaseDevelopmentName = "Development 3",
                    PhaseUrl ="DevelopmentCity/Development 3/Phase 3",
                    PhaseStatus = "Forthcoming",
                    PhaseAddress ="London",
                    PhasePhoneNumber ="",
                    DynamicsPhaseId= IdHelper.NormalizeGuid(ID.NewID),
                    IsAvailable = true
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
            var dbContextItem = new DbItem("Home", new ID())
            {
                new DbItem("Phase", ID.NewID)
            };
            _db.Add(dbContextItem);

            return dbContextItem;
        }
    }
}