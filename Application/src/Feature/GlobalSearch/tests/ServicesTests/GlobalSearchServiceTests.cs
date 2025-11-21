using BG.Feature.GlobalSearch.Models;
using BG.Feature.GlobalSearch.Tests.SearchBase;
using BG.Foundation.Dictionary.Helpers;
using NSubstitute;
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

namespace BG.Feature.GlobalSearch.Tests.ServicesTests
{
    public class GlobalSearchServiceTests : IDisposable
    {
        private readonly Db _db;

        private DbItem DbContextItem { get; }
        private FakeSiteContext SiteContext { get; }

        private readonly IDictionaryExtensions _substituteDictionaryExtensions;

        public GlobalSearchServiceTests()
        {
            _db = new Db();
            _db.Configuration.Settings["GlobalSearchRootPath"] = "/Home";

            DbContextItem = GetContextItem();
            Context.Item = _db.GetItem(DbContextItem.ID);

            SiteContext = SetFakeContext();

            _substituteDictionaryExtensions = Substitute.For<IDictionaryExtensions>();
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
        public void SearchGlobalItems_Default_ReturnsValues()
        {
            var query = new GlobalSearchQuery
            {
                NoOfResults = 3,
                Page = 0,
                QueryText = "Test"
            };

            var items = GetItems().ToList();
            using (new SiteContextSwitcher(SiteContext))
            {
                var searchService = new TestableGlobalSearchService(_substituteDictionaryExtensions, items);
                var results = searchService.SearchGlobalItems(query);

                Assert.NotNull(results);
                Assert.Equal(items.Count, results.GlobalSearchItems.Count);
            }
        }

        [Fact]
        public void SearchGlobalItems_NoResults_ReturnsNull()
        {
            var query = new GlobalSearchQuery
            {
                NoOfResults = 3,
                Page = 0,
                QueryText = "Test"
            };

            using (new SiteContextSwitcher(SiteContext))
            {
                var searchService = new TestableGlobalSearchService(_substituteDictionaryExtensions, new List<GlobalSearchResultItem>());
                var results = searchService.SearchGlobalItems(query);

                Assert.Null(results);
            }
        }

        private static FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary
            {
                ["rootPath"] = "/sitecore/content",
                ["database"] = "master"
            });
        }

        private DbItem GetContextItem()
        {
            var dbContextItem = new DbItem("Home", new ID());
            _db.Add(dbContextItem);

            return dbContextItem;
        }

        private static IEnumerable<GlobalSearchResultItem> GetItems()
        {
            return new List<GlobalSearchResultItem>
            {
                new GlobalSearchResultItem
                {
                    AllTemplates = new List<string>
                    {
                        IdHelper.NormalizeGuid(Templates.HomePage.ID),
                        IdHelper.NormalizeGuid(Foundation.BaseTemplates.Templates.BgWebsite.MainPage.ID),
                        IdHelper.NormalizeGuid(Foundation.BaseTemplates.Templates.BgWebsite.Page.ID),
                        IdHelper.NormalizeGuid(Foundation.BumbleBeeScSettings.Templates.NewsAndInsights.ID),
                        IdHelper.NormalizeGuid(Templates.NewsLandingPage.ID),
                        IdHelper.NormalizeGuid(Templates.NewsArticles.ID),
                        IdHelper.NormalizeGuid(Templates.OtherDevelopmentsProjects.ID),
                        IdHelper.NormalizeGuid(Templates.DevelopmentCityPage.ID),
                        IdHelper.NormalizeGuid(Templates.DevelopmentAreaPage.ID),
                        IdHelper.NormalizeGuid(Templates.DevelopmentPage.ID),
                        IdHelper.NormalizeGuid(Templates.PhasePage.ID),
                        IdHelper.NormalizeGuid(Templates.PropertyPage.ID)
                    },
                    Language = "en",
                    TemplateId = Foundation.BaseTemplates.Templates.BgWebsite.MainPage.ID,
                    IsLatestVersion = true,
                    PageTitle = "Test",
                    ShortDescription = "Test short description",
                    IncludeInSearchResultsAndSitemap = true,
                    IsPublic = true,
                    ItemUrl = "/home/test"
                },
                new GlobalSearchResultItem
                {
                    AllTemplates = new List<string>
                    {
                        IdHelper.NormalizeGuid(Templates.HomePage.ID),
                        IdHelper.NormalizeGuid(Foundation.BaseTemplates.Templates.BgWebsite.MainPage.ID),
                        IdHelper.NormalizeGuid(Foundation.BaseTemplates.Templates.BgWebsite.Page.ID),
                        IdHelper.NormalizeGuid(Foundation.BumbleBeeScSettings.Templates.NewsAndInsights.ID),
                        IdHelper.NormalizeGuid(Templates.NewsLandingPage.ID),
                        IdHelper.NormalizeGuid(Templates.NewsArticles.ID),
                        IdHelper.NormalizeGuid(Templates.OtherDevelopmentsProjects.ID),
                        IdHelper.NormalizeGuid(Templates.DevelopmentCityPage.ID),
                        IdHelper.NormalizeGuid(Templates.DevelopmentAreaPage.ID),
                        IdHelper.NormalizeGuid(Templates.DevelopmentPage.ID),
                        IdHelper.NormalizeGuid(Templates.PhasePage.ID),
                        IdHelper.NormalizeGuid(Templates.PropertyPage.ID)
                    },
                    Language = "en",
                    TemplateId = Foundation.BaseTemplates.Templates.BgWebsite.MainPage.ID,
                    IsLatestVersion = true,
                    PageTitle = "Test",
                    ShortDescription = "Test short description 2",
                    IncludeInSearchResultsAndSitemap = true,
                    IsPublic = true,
                    ItemUrl = "/home/test 2"
                }
            };
        }
    }
}
