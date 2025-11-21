using BG.Feature.Sitemap.Repositories;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Linq;
using Xunit;

namespace BG.Feature.Sitemap.Tests.RepositoriesTests
{
    public class SitemapRepositoryTests : IDisposable
    {
        private readonly Db _db;
        private readonly SitemapRepository _sitemapRepository;

        public SitemapRepositoryTests()
        {
            _db = new Db();
            _sitemapRepository = new SitemapRepository();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            // clean up code
            if (!disposing || _db == null)
            {
                return;
            }
            _db.Dispose();
        }

        [Fact]
        public void GetSitemapRootItem_Default_ReturnsItem()
        {
            // Arrange

            var dbRootItem = new DbItem("RootItem", ID.NewID);
            var dbDataSourceItem = new DbItem("Item", ID.NewID)
            {
                new DbField("SitemapRoot", Templates.SitemapItem.Fields.SitemapRoot)
                {
                    Value = "/sitecore/content/RootItem"
                }
            };

            _db.Add(dbDataSourceItem);
            _db.Add(dbRootItem);

            var rootItem = _db.GetItem(dbRootItem.ID);
            var dataSourceItem = _db.GetItem(dbDataSourceItem.ID);

            var siteContext = SetFakeContext();

            using (new SiteContextSwitcher(siteContext))
            {
                var result = _sitemapRepository.GetSitemapRootItem(dataSourceItem);

                Assert.Equal(rootItem.ID, result.ID);
            }
        }

        [Fact]
        public void GetSitemapRootItem_Default_ReturnsNull()
        {
            // Arrange
            var dbDataSourceItem = new DbItem("Item", ID.NewID)
            {
                new DbField("SitemapRoot", Templates.SitemapItem.Fields.SitemapRoot)
            };

            _db.Add(dbDataSourceItem);

            var dataSourceItem = _db.GetItem(dbDataSourceItem.ID);

            var siteContext = SetFakeContext();

            using (new SiteContextSwitcher(siteContext))
            {
                var result = _sitemapRepository.GetSitemapRootItem(dataSourceItem);

                Assert.Null(result);
            }
        }

        [Fact]
        public void GetIndexSitemapItems_Default_ReturnsItems()
        {
            var generalSitemapId = new ID();
            var sitemaps = SetSitecoreItems(generalSitemapId);

            var sitemapsChildren = sitemaps.Children.Where(i => i.ID != generalSitemapId);

            var siteContext = SetFakeContext();

            using (new SiteContextSwitcher(siteContext))
            {
                var result = _sitemapRepository.GetIndexSitemapItems(sitemaps);

                Assert.Equal(sitemapsChildren.Count(), result.Count());
            }
        }

        [Fact]
        public void GetIndexSitemapItems_Default_ReturnsAllItems()
        {
            var generalSitemapId = ID.Null;
            var sitemaps = SetSitecoreItems(generalSitemapId);

            var siteContext = SetFakeContext();

            using (new SiteContextSwitcher(siteContext))
            {
                var result = _sitemapRepository.GetIndexSitemapItems(sitemaps);

                Assert.Equal(sitemaps.Children.Count, result.Count());
            }
        }

        private FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary()
            {
                ["database"] = "master",
                ["rootPath"] = "/sitecore/content"
            });
        }

        private Item SetSitecoreItems(ID generalSitemapId)
        {
            var generalId = generalSitemapId == ID.Null ? new ID() : generalSitemapId;
            var sitemaps = new DbItem("sitemaps", new ID())
            {
                new DbLinkField("Link", Templates.Sitemaps.Fields.GeneralSitemap)
                {
                    LinkType = "internal",
                    TargetID = generalSitemapId
                },
                new DbItem("sitemap1", ID.NewID, Templates.SitemapItem.ID),
                new DbItem("generalSitemap", generalId, Templates.SitemapItem.ID)
            };

            _db.Add(sitemaps);

            return _db.GetItem(sitemaps.ID);
        }
    }
}
