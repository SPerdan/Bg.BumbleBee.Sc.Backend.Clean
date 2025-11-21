using BG.Feature.Sitemap.Models;
using BG.Feature.Sitemap.Tests.SearchBase;
using Sitecore;
using Sitecore.Collections;
using Sitecore.ContentSearch.Utilities;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BG.Feature.Sitemap.Tests.ServicesTests
{
    public class SitemapSearchServiceTests : IDisposable
    {
        private readonly Db _db;

        private DbItem DbContextItem { get; }
        private FakeSiteContext SiteContext { get; }

        public SitemapSearchServiceTests()
        {
            _db = new Db();
            _db.Configuration.Settings["SitemapRootPath"] = "/Home";

            DbContextItem = GetContextItem();
            Context.Item = _db.GetItem(DbContextItem.ID);

            SiteContext = SetFakeContext();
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
        public void SearchSitemapItems_Default_ReturnsItems()
        {
            var dataSourceItem = SetSourceRendering();
            var items = GetItems(dataSourceItem.ID).ToList();
            using (new SiteContextSwitcher(SiteContext))
            {
                var searchService = new TestableSitemapSearchService(items);
                var results = searchService.SearchSitemapItems(dataSourceItem).ToList();

                Assert.NotNull(results);
                Assert.Single(results);
                Assert.Equal(items.FirstOrDefault()?.ItemUrl, results.FirstOrDefault()?.ItemUrl);
            }
        }

        [Fact]
        public void SearchSitemapItems_NoResults_ReturnsEmptyList()
        {
            var dataSourceItem = SetSourceRendering();
            using (new SiteContextSwitcher(SiteContext))
            {
                var searchService = new TestableSitemapSearchService(new List<SitemapSearchResultItem>());
                var results = searchService.SearchSitemapItems(dataSourceItem).ToList();

                Assert.NotNull(results);
                Assert.Empty(results);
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

        private static IEnumerable<SitemapSearchResultItem> GetItems(ID parentId)
        {
            return new List<SitemapSearchResultItem>
            {
                new SitemapSearchResultItem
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
                    TemplateId = Foundation.BaseTemplates.Templates.BgWebsite.Page.ID,
                    IsLatestVersion = true,
                    ChangeFreq = "daily",
                    Priority = "0.8",
                    LastModified = new DateTime(2020, 5, 23),
                    ItemUrl = "www.google.com",
                    Parent = parentId,
                    IncludeInSearchResultsAndSitemap = true,
                    Paths = new List<ID> { ID.NewID, parentId, ID.NewID }
                }
            };
        }

        private Item SetSourceRendering()
        {
            var dbItem = new DbItem("My dataSource", ID.NewID);
            _db.Add(dbItem);

            return _db.GetItem(dbItem.ID);
        }

    }
}
