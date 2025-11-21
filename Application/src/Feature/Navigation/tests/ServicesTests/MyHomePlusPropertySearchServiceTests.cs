using BG.Feature.Navigation.Models.MhpPropertiesSearch;
using BG.Feature.Navigation.Tests.SearchBase;
using Sitecore;
using Sitecore.Collections;
using Sitecore.ContentSearch.Utilities;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Globalization;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using Xunit;
using Version = Sitecore.Data.Version;

namespace BG.Feature.Navigation.Tests.ServicesTests
{
    public class MyHomePlusPropertySearchServiceTests : IDisposable
    {
        private readonly Db _db;
        private DbItem DbContextItem { get; }
        private FakeSiteContext SiteContext { get; }

        public MyHomePlusPropertySearchServiceTests()
        {
            _db = new Db();
            DbContextItem = GetContextItem();
            Context.Item = _db.GetItem(DbContextItem.ID);

            _db.Configuration.Settings["MhpDevelopmentsRootPath"] = "/Home/my-home";

            SiteContext = SetFakeContext();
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
        public void SearchProperty_Default_ReturnsItem()
        {
            var propId = ID.NewID;
            var dbPropertyItem = new DbItem("Prop1", propId);
            _db.Add(dbPropertyItem);
            var expectedProperty = _db.GetItem(dbPropertyItem.ID);

            const string siteCode = "sitecode456";
            const string plotCode = "abc123";

            var searchResultItem = new MhpPropertySearchResultItem
            {
                PropertyPlotCode = plotCode,
                PropertySiteCode = siteCode,
                AllTemplates = new List<string>
                    {IdHelper.NormalizeGuid(Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage)},
                Language = "en",
                TemplateId = Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage,
                IsLatestVersion = true,
                Uri = new ItemUri(propId, Language.Parse("en"), Version.Latest, _db.Database)
            };

            var query = new MhpPropertySearchQuery
            {
                PlotCode = plotCode,
                SiteCode = siteCode
            };

            using (new SiteContextSwitcher(SiteContext))
            {
                var searchService = new TestableMyHomePlusPropertySearchService(new List<MhpPropertySearchResultItem>{searchResultItem});
                var result = searchService.SearchProperty(query);

                Assert.NotNull(result);
                Assert.Equal(expectedProperty, result);
            }
        }

        [Fact]
        public void SearchProperty_NoProperty_ReturnsNull()
        {
            const string siteCode = "sitecode456";
            const string plotCode = "abc123";

            var query = new MhpPropertySearchQuery
            {
                PlotCode = plotCode,
                SiteCode = siteCode
            };

            using (new SiteContextSwitcher(SiteContext))
            {
                var searchService = new TestableMyHomePlusPropertySearchService(new List<MhpPropertySearchResultItem>());
                var result = searchService.SearchProperty(query);

                Assert.Null(result);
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
            var dbContextItem = new DbItem("Home", new ID())
            {
                new DbItem("my-home", ID.NewID)
            };
            _db.Add(dbContextItem);

            return dbContextItem;
        }
    }
}
