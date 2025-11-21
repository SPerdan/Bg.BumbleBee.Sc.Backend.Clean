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
    public class DevelopmentsSearchServiceTests : IDisposable
    {
        Db _db { get; }
        private DbItem DbContextItem { get; }

        private FakeSiteContext SiteContext { get; }

        public DevelopmentsSearchServiceTests()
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

        [Theory]
        [MemberData(nameof(GetDevelopmentsQuery))]
        public void SearchDevelopments_Default_ReturnsModel(DevelopmentsQuery developmentsQuery)
        {
            using (new SiteContextSwitcher(SiteContext))
            {
                var searchService = new TestableDevelopmentsSearchService(GetItems());

                var result = searchService.SearchDevelopments(developmentsQuery);

                Assert.NotNull(result);
                Assert.InRange(result.Count(), 0, GetItems().Count());
            }
        }

        [Fact]
        public void SearchDevelopments_NoDevelopments_ReturnsEmptyResult()
        {
            using (new SiteContextSwitcher(SiteContext))
            {
                var searchService = new TestableDevelopmentsSearchService(new List<DevelopmentsSearchResultItem>());

                var query = new DevelopmentsQuery()
                {
                    DevelopmentStatuses = new List<string>()
                };

                var result = searchService.SearchDevelopments(query);

                Assert.NotNull(result);
                Assert.Empty(result);
            }
        }

        [Fact]
        public void SearchDevelopment_Default_ReturnsModel()
        {
            using (new SiteContextSwitcher(SiteContext))
            {

                var indexItems = GetItems().ToList();
                var searchService = new TestableDevelopmentsSearchService(indexItems);

                var query = new DevelopmentsQuery()
                {
                    DevelopmentStatuses = new List<string>(),
                    DevelopmentId = indexItems.FirstOrDefault()?.PageId
                };

                var result = searchService.SearchDevelopment(query);

                Assert.NotNull(result);
                Assert.Equal(indexItems.FirstOrDefault()?.PageId, result.DevelopmentId);
                Assert.Equal(indexItems.FirstOrDefault()?.DevelopmentStatus, result.DevelopmentStatus);
            }
        }

        [Fact]
        public void SearchDevelopment_Default_ReturnsModels()
        {
            using (new SiteContextSwitcher(SiteContext))
            {

                var indexItems = GetItems().ToList();
                var searchService = new TestableDevelopmentsSearchService(indexItems);

                var developmentIds = indexItems.Select(s => s.PageId).ToList();

                var query = new DevelopmentsQuery()
                {
                    DevelopmentIds = developmentIds
                };

                var result = searchService.SearchDevelopments(query);

                Assert.NotNull(result);
                Assert.Equal(result.Count(), developmentIds.Count);

                developmentIds.Add(ID.NewID);
                result = searchService.SearchDevelopments(query);
                Assert.NotNull(result);
                Assert.NotEqual(result.Count(), developmentIds.Count);
            }
        }

        [Fact]
        public void SearchDevelopment_IncorrectDevelopmentId_ReturnsNull()
        {
            using (new SiteContextSwitcher(SiteContext))
            {
                var searchService = new TestableDevelopmentsSearchService(GetItems());

                var query = new DevelopmentsQuery()
                {
                    DevelopmentStatuses = new List<string>(),
                    DevelopmentId = ID.NewID
                };

                var result = searchService.SearchDevelopment(query);

                Assert.Null(result);
            }
        }

        public static IEnumerable<object[]> GetDevelopmentsQuery()
        {
            var data = new List<object[]>
            {
                new object[] { new DevelopmentsQuery
                    {
                     DevelopmentStatuses = new List<string>{"Forthcoming"}
                    }
                },
                new object[] { new DevelopmentsQuery
                    {
                    DevelopmentStatuses = new List<string> {"ReadyToMove"}
                    }
                },
                new object[] { new DevelopmentsQuery
                {
                    DevelopmentStatuses = new List<string>{"Available", "ReadyToMove", "Forthcoming"},
                    DevelopmentCities = "CityA"
                } },
                new object[] { new DevelopmentsQuery
                {
                    DevelopmentStatuses = new List<string>{"Completed"}
                } },
                new object[] { new DevelopmentsQuery
                {
                    DevelopmentStatuses = new List<string>{"Forthcoming"},
                    DevelopmentCounties = "CountyA"
                } }
            };

            return data;
        }

        private static IEnumerable<DevelopmentsSearchResultItem> GetItems()
        {
            return new List<DevelopmentsSearchResultItem>
            {
                new DevelopmentsSearchResultItem
                {
                    AllTemplates = new List<string> { IdHelper.NormalizeGuid(Templates.Pages.DevelopmentPage.ID)},
                    Language = "en",
                    PageId = ID.NewID,
                    DevelopmentCity = "CityA",
                    DevelopmentCityRaw = "CityA",
                    DevelopmentCounty = "CountyA",
                    DevelopmentStatus = "Available",
                    IsLatestVersion = true
                },
                new DevelopmentsSearchResultItem
                {
                    AllTemplates = new List<string> { IdHelper.NormalizeGuid(Templates.Pages.DevelopmentPage.ID)},
                    Language = "en",
                    PageId = ID.NewID,
                    DevelopmentCity = "CityA",
                    DevelopmentCityRaw = "CityA",
                    DevelopmentCounty = "CountyA",
                    DevelopmentStatus = "Forthcoming",
                    IsLatestVersion = true
                },
                new DevelopmentsSearchResultItem
                {
                    AllTemplates = new List<string> { IdHelper.NormalizeGuid(Templates.Pages.DevelopmentPage.ID)},
                    Language = "en",
                    PageId = ID.NewID,
                    DevelopmentCity = "CityC",
                    DevelopmentCityRaw = "CityC",
                    DevelopmentCounty = "CountyA",
                    DevelopmentStatus = "Completed",
                    IsLatestVersion = true
                },
                new DevelopmentsSearchResultItem
                {
                    AllTemplates = new List<string> { IdHelper.NormalizeGuid(Templates.Pages.DevelopmentPage.ID)},
                    Language = "en",
                    PageId = ID.NewID,
                    DevelopmentCity = "CityB",
                    DevelopmentCityRaw = "CityB",
                    DevelopmentCounty = "CountyB",
                    DevelopmentStatus = "ReadyToMove",
                    IsLatestVersion = true
                },
                new DevelopmentsSearchResultItem
                {
                    AllTemplates = new List<string> { IdHelper.NormalizeGuid(Templates.Pages.DevelopmentPage.ID)},
                    Language = "en",
                    PageId = ID.NewID,
                    DevelopmentCity = "CityA",
                    DevelopmentCityRaw = "CityA",
                    DevelopmentCounty = "CountyA",
                    DevelopmentStatus = "Available",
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
