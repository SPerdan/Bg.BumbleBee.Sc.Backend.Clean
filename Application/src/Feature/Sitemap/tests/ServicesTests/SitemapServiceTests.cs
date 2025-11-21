using BG.Feature.Sitemap.Models;
using BG.Feature.Sitemap.Repositories;
using BG.Feature.Sitemap.Services;
using NSubstitute;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Mvc.Presentation;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using Xunit;

namespace BG.Feature.Sitemap.Tests.ServicesTests
{
    public class SitemapServiceTests : IDisposable
    {
        private readonly Db _db;

        public SitemapServiceTests()
        {
            _db = new Db();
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
        public void GetSitemapXml_Default_ReturnsSitemap()
        {
            var renderingItem = SetRenderingItem();
            var rootItem = SetRootItem();
            var searchResults = SetSearchResults();

            var substituteSitemapSearchService = Substitute.For<ISitemapSearchService>();
            substituteSitemapSearchService.SearchSitemapItems(rootItem).Returns(searchResults);

            var substituteSitemapRepository = Substitute.For<ISitemapRepository>();
            substituteSitemapRepository.GetSitemapRootItem(renderingItem).Returns(rootItem);

            var siteContext = GetSiteContext();

            HttpContext.Current = new HttpContext(
                new HttpRequest("", "http://tempuri.org", ""),
                new HttpResponse(new StringWriter())
            );

            using (RenderingContext.EnterContext(new Rendering() {Item = renderingItem }))
            {
                // Create Fake Site Context
                using (new SiteContextSwitcher(siteContext))
                {
                    var sitemapService =
                        new SitemapService(substituteSitemapRepository, substituteSitemapSearchService);

                    var result = sitemapService.GetSitemapXml();
                    Assert.NotEmpty(result);
                }
            }
        }

        [Fact]
        public void GetSitemapXml_Default_ReturnsSitemapIndex()
        {
            var renderingItem = SetSitemapIndexRenderingItem();
            var sitemapItems = SetIndexSitemapItems();

            var substituteSitemapSearchService = Substitute.For<ISitemapSearchService>();

            var substituteSitemapRepository = Substitute.For<ISitemapRepository>();
            substituteSitemapRepository.GetIndexSitemapItems(renderingItem.Parent).Returns(sitemapItems);

            var siteContext = GetSiteContext();

            HttpContext.Current = new HttpContext(
                new HttpRequest("", "http://tempuri.org", ""),
                new HttpResponse(new StringWriter())
            );

            using (RenderingContext.EnterContext(new Rendering() {Item = renderingItem}))
            {
                // Create Fake Site Context
                using (new SiteContextSwitcher(siteContext))
                {
                    var sitemapService =
                        new SitemapService(substituteSitemapRepository, substituteSitemapSearchService);

                    var result = sitemapService.GetSitemapXml();
                    Assert.NotEmpty(result);
                }
            }
        }

        [Fact]
        public void GetSitemapXml_Default_ReturnsEmpty()
        {
            var dbItem = new DbItem("renderingItem", ID.NewID);
            _db.Add(dbItem);

            var item = _db.GetItem(dbItem.ID);
            var substituteSitemapSearchService = Substitute.For<ISitemapSearchService>();

            var substituteSitemapRepository = Substitute.For<ISitemapRepository>();

            var siteContext = GetSiteContext();

            HttpContext.Current = new HttpContext(
                new HttpRequest("", "http://tempuri.org", ""),
                new HttpResponse(new StringWriter())
            );

            using (RenderingContext.EnterContext(new Rendering() {Item = item}))
            {
                // Create Fake Site Context
                using (new SiteContextSwitcher(siteContext))
                {
                    var sitemapService =
                        new SitemapService(substituteSitemapRepository, substituteSitemapSearchService);

                    var result = sitemapService.GetSitemapXml();
                    Assert.Empty(result);
                }
            }
        }

        [Fact]
        public void GetSitemapXml_NullRootItem_ReturnsEmpty()
        {
            var renderingItem = SetRenderingItem();
            var rootItem = _db.GetItem(ID.NewID);
            var searchResults = SetSearchResults();

            var substituteSitemapSearchService = Substitute.For<ISitemapSearchService>();
            substituteSitemapSearchService.SearchSitemapItems(rootItem).Returns(searchResults);

            var substituteSitemapRepository = Substitute.For<ISitemapRepository>();
            substituteSitemapRepository.GetSitemapRootItem(renderingItem).Returns(rootItem);

            var siteContext = GetSiteContext();

            HttpContext.Current = new HttpContext(
                new HttpRequest("", "http://tempuri.org", ""),
                new HttpResponse(new StringWriter())
            );

            using (RenderingContext.EnterContext(new Rendering() {Item = renderingItem}))
            {
                // Create Fake Site Context
                using (new SiteContextSwitcher(siteContext))
                {
                    var sitemapService =
                        new SitemapService(substituteSitemapRepository, substituteSitemapSearchService);

                    var result = sitemapService.GetSitemapXml();
                    Assert.Empty(result);
                }
            }
        }

        [Fact]
        public void GetSitemapXml_NoSitemapItems_ReturnsEmpty()
        {
            var renderingItem = SetSitemapIndexRenderingItem();
            var sitemapItems = SetIndexSitemapItems();

            var substituteSitemapSearchService = Substitute.For<ISitemapSearchService>();

            var substituteSitemapRepository = Substitute.For<ISitemapRepository>();
            substituteSitemapRepository.GetIndexSitemapItems(renderingItem).Returns(sitemapItems);

            var siteContext = GetSiteContext();

            HttpContext.Current = new HttpContext(
                new HttpRequest("", "http://tempuri.org", ""),
                new HttpResponse(new StringWriter())
            );


            using (RenderingContext.EnterContext(new Rendering() {Item = renderingItem}))
            {
                // Create Fake Site Context
                using (new SiteContextSwitcher(siteContext))
                {
                    var sitemapService =
                        new SitemapService(substituteSitemapRepository, substituteSitemapSearchService);

                    var result = sitemapService.GetSitemapXml();
                    Assert.Empty(result);
                }
            }
        }

        private FakeSiteContext GetSiteContext()
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary()
            {
                ["database"] = "master"
            });
        }

        private Item SetRenderingItem()
        {
            var renderingItem = new DbItem("sitemap-test", ID.NewID, Templates.SitemapItem.ID);
            _db.Add(renderingItem);

            return _db.GetItem(renderingItem.ID);
        }

        private Item SetRootItem()
        {
            var rootItem = new DbItem("news", ID.NewID, Templates.NewsLandingPage.ID);
            _db.Add(rootItem);

            return _db.GetItem(rootItem.ID);
        }

        private Item SetSitemapIndexRenderingItem()
        {
            var sitemapIndex = new DbItem("sitemap-index", ID.NewID, Templates.SitemapIndex.ID);
            var dbSitemap1 = new DbItem("sitemap1", ID.NewID, Templates.SitemapItem.ID);
            var dbSitemap2 = new DbItem("sitemap2", ID.NewID, Templates.SitemapItem.ID);
            var sitemaps = new DbItem("sitemaps", ID.NewID, Templates.Sitemaps.ID)
            {
                sitemapIndex, dbSitemap1, dbSitemap2
            };

            _db.Add(sitemaps);
            return _db.GetItem(sitemapIndex.ID);
        }

        private IEnumerable<Item> SetIndexSitemapItems()
        {
            var sitemapItems = new List<Item>();

            var sitemap1 = _db.GetItem("/sitecore/content/sitemaps/sitemap1");
            var sitemap2 = _db.GetItem("/sitecore/content/sitemaps/sitemap2");

            sitemapItems.Add(sitemap1);
            sitemapItems.Add(sitemap2);

            return sitemapItems;
        }

        private IEnumerable<SitemapResult> SetSearchResults()
        {
            var results = new List<SitemapResult>
            {
                new SitemapResult
                {
                    ChangeFreq = "weekly",
                    ItemUrl = "www.google.com",
                    LastModified = "2020-05-22T16:55:22+03:00",
                    Priority = "0.5"
                },
                new SitemapResult
                {
                    ChangeFreq = "daily",
                    ItemUrl = "https://www.berkeleygroup.co.uk/",
                    LastModified = ">2020-05-06T15:03:00+03:00",
                    Priority = "0.8"
                }
            };

            return results;
        }
    }
}
