using BG.Feature.MyHomePlus.Models.DevelopmentsSearch;
using BG.Feature.MyHomePlus.Tests.SearchBase;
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

namespace BG.Feature.MyHomePlus.Tests.ServicesTests
{
    public class MhpDevelopmentsSearchServiceTests : IDisposable
    {
        private readonly Db _db;
        private DbItem DbContextItem { get; }

        public MhpDevelopmentsSearchServiceTests()
        {
            _db = new Db();
            _db.Configuration.Settings["MhpDevelopmentsRootPath"] = "/Home/my-home/Developments";

            DbContextItem = GetContextItem();
            Context.Item = _db.GetItem(DbContextItem.ID);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposing || _db == null)
            {
                return;
            }
            _db.Dispose();
        }

        [Fact]
        public void SearchDevelopments_Default_ReturnsValue()
        {
            var devId1 = ID.NewID.ToShortID().ToString();
            var devId2 = ID.NewID.ToShortID().ToString();
            var query = new DevelopmentsSearchQuery
            {
                DevelopmentsIds = new List<string> {devId1, devId2}
            };
            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var searchService = new TestableMhpDevelopmentsSearchService(GetItems(devId2, devId2));

                var result = searchService.SearchDevelopments(query);

                Assert.NotNull(result);
                Assert.Equal(query.DevelopmentsIds.Count(), result.Count());
            }
        }

        private static IEnumerable<DevelopmentsSearchResultItem> GetItems(string devId1, string devId2)
        {
            return new List<DevelopmentsSearchResultItem>
            {
                new DevelopmentsSearchResultItem
                {
                    AllTemplates = new List<string> { IdHelper.NormalizeGuid(Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentPage) },
                    Language = "en",
                    DevelopmentId = ID.NewID,
                    DynamicsDevelopmentId = devId1,
                    TemplateId = Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentPage,
                    IsLatestVersion = true
                },
                new DevelopmentsSearchResultItem
                {
                    AllTemplates = new List<string> { IdHelper.NormalizeGuid(Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentPage) },
                    Language = "en",
                    DevelopmentId = ID.NewID,
                    DynamicsDevelopmentId = devId2,
                    TemplateId = Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentPage,
                    IsLatestVersion = true
                }
            };
        }

        private DbItem GetContextItem()
        {
            var dbContextItem = new DbItem("Home", new ID())
            {
                new DbItem("my-home", ID.NewID)
                {
                    new DbItem("Developments", ID.NewID)
                }
            };
            _db.Add(dbContextItem);

            return dbContextItem;
        }

        private static FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary
            {
                ["rootPath"] = "/sitecore/content",
                ["database"] = "master"
            });
        }
    }
}
