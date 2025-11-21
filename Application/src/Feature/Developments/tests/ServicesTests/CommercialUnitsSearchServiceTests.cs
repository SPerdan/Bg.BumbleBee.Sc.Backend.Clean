using BG.Feature.Developments.Models.DevelopmentsSearch;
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
    public class CommercialUnitsSearchServiceTests : IDisposable
    {
        Db _db { get; }

        private DbItem DbContextItem { get; }

        private FakeSiteContext SiteContext { get; }

        public CommercialUnitsSearchServiceTests()
        {
            _db = new Db();
            DbContextItem = GetContextItem();
            Context.Item = _db.GetItem(DbContextItem.ID);

            SiteContext = SetFakeContext();
            _db.Configuration.Settings["DevelopmentsRootPath"] = "/Home/Developments";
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
        public void SearchCommercialUnits_Default_ReturnsModel()
        {
            using (new SiteContextSwitcher(SiteContext))
            {
                var searchService = new TestableCommercialUnitsSearchService(GetItems());

                var query = new CommercialUnitsQuery();

                var result = searchService.SearchCommercialUnits(query);

                Assert.NotNull(result);
                Assert.Equal(GetItems().Count(), result.Count());
            }
        }

        [Fact]
        public void SearchCommercialUnits_NoCommercialUnits_ReturnsEmptyResult()
        {
            using (new SiteContextSwitcher(SiteContext))
            {
                var searchService = new TestableCommercialUnitsSearchService(new List<CommercialUnitsSearchResultItem>());

                var query = new CommercialUnitsQuery();

                var result = searchService.SearchCommercialUnits(query);

                Assert.NotNull(result);
                Assert.Empty(result);
            }
        }

        private static IEnumerable<CommercialUnitsSearchResultItem> GetItems()
        {
            return new List<CommercialUnitsSearchResultItem>
            {
                new CommercialUnitsSearchResultItem
                {
                    AllTemplates = new List<string> { IdHelper.NormalizeGuid(Templates.Pages.CommercialUnitPage.ID)},
                    Language = "en",
                    PageId = ID.NewID,
                    IsLatestVersion = true
                },
                new CommercialUnitsSearchResultItem
                {
                    AllTemplates = new List<string> { IdHelper.NormalizeGuid(Templates.Pages.CommercialUnitPage.ID)},
                    Language = "en",
                    PageId = ID.NewID,
                    IsLatestVersion = true
                },
                new CommercialUnitsSearchResultItem
                {
                    AllTemplates = new List<string> { IdHelper.NormalizeGuid(Templates.Pages.CommercialUnitPage.ID)},
                    Language = "en",
                    PageId = ID.NewID,
                    IsLatestVersion = true
                },
                new CommercialUnitsSearchResultItem
                {
                    AllTemplates = new List<string> { IdHelper.NormalizeGuid(Templates.Pages.CommercialUnitPage.ID)},
                    Language = "en",
                    PageId = ID.NewID,
                    IsLatestVersion = true
                },
                new CommercialUnitsSearchResultItem
                {
                    AllTemplates = new List<string> { IdHelper.NormalizeGuid(Templates.Pages.CommercialUnitPage.ID)},
                    Language = "en",
                    PageId = ID.NewID,
                    IsLatestVersion = true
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
                new DbItem("Developments", ID.NewID)
            };
            _db.Add(dbContextItem);

            return dbContextItem;
        }
    }
}
