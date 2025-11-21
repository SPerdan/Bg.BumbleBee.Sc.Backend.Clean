using BG.Foundation.AzureSearch.Models.AzureSearch;
using BG.Foundation.AzureSearch.Services.AzureSearch;
using BG.Foundation.AzureSearch.Tests.Models;
using BG.Foundation.AzureSearch.Tests.SearchBase;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using NSubstitute;
using Sitecore;
using Sitecore.Collections;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.Utilities;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BG.Foundation.AzureSearch.Tests.Services
{
    public class SearchServiceTests : IDisposable
    {
        private readonly Db _db;
        private FakeSiteContext SiteContext { get; }
        private DbItem DbContextItem { get; }

        public SearchServiceTests()
        {
            _db = new Db();
            SiteContext = GetSiteContext();

            DbContextItem = GetContextItem();
            Context.Item = _db.GetItem(DbContextItem.ID);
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
        public void SearchService_Default_ReturnsValue()
        {
            using (new SiteContextSwitcher(SiteContext))
            {
                var settings = GetSettings();
                var items = GetItems();
                var searchService = new SearchService<IndexedItem>(settings);
                using (var context = GetSearchContext(items))
                {
                    var queryable = searchService.CreateAndInitializeQuery(context);
                    Assert.NotNull(queryable);
                }
            }
        }

        [Fact]
        public void SearchService_WithPaging_ReturnsValue()
        {
            using (new SiteContextSwitcher(SiteContext))
            {
                var query = new QueryModel
                {
                    Page = 2,
                    NoOfResults = 3,
                    QueryText = ""
                };

                var settings = GetSettings();
                var items = GetItems();
                var searchService = new SearchService<IndexedItem>(settings);
                using (var context = GetSearchContext(items))
                {
                    var queryable = searchService.CreateAndInitializeQuery(context);

                    var result = searchService.AddPaging(queryable, query, 3);
                    Assert.NotNull(result);
                }
            }
        }

        [Fact]
        public void ContextItem_Default_ReturnsValue()
        {
            using (new SiteContextSwitcher(SiteContext))
            {
                var settings = GetSettings();
                var contextItem = _db.GetItem(DbContextItem.ID);
                var searchService = new SearchService<IndexedItem>(settings);

                var result = searchService.ContextItem;

                Assert.NotNull(result);
                Assert.Equal(contextItem, result.Item);
            }
        }

        private static IProviderSearchContext GetSearchContext(IEnumerable<IndexedItem> items)
        {
            var queryable = new SearchProviderQueryable<IndexedItem>(items.AsQueryable());
            var searchContext = Substitute.For<IProviderSearchContext>();
            searchContext.GetQueryable<IndexedItem>().ReturnsForAnyArgs(queryable);

            return searchContext;
        }

        private static IEnumerable<IndexedItem> GetItems()
        {
            return new List<IndexedItem>
            {
                new IndexedItem
                {
                    AllTemplates = new List<string>
                    {
                        IdHelper.NormalizeGuid(Templates.DevelopmentsPage.ID)
                    },
                    Language = "en",
                    TemplateId = Templates.DevelopmentsPage.ID,
                    IsLatestVersion = true,
                    PageTitle = "my test item"
                }
            };
        }

        private static FakeSiteContext GetSiteContext()
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary()
            {
                ["database"] = "master"
            });
        }

        private DbItem GetContextItem()
        {
            var dbContextItem = new DbItem("Home", new ID());
            _db.Add(dbContextItem);

            return dbContextItem;
        }

        private static SearchSettingsBase GetSettings()
        {
            return new SearchSettingsBase
            {
                Root = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting("/home")),
                Templates = new[] { Templates.DevelopmentsPage.ID }
            };
        }
    }
}
