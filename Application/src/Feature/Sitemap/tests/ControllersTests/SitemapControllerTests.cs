using BG.Feature.Sitemap.Controllers;
using BG.Feature.Sitemap.Services;
using NSubstitute;
using Sitecore.FakeDb;
using System;
using Xunit;

namespace BG.Feature.Sitemap.Tests.ControllersTests
{
    public class SitemapControllerTests : IDisposable
    {
        Db _db { get; set; }

        public SitemapControllerTests()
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
            _db.Dispose();
        }

        [Fact]
        public void GenerateSitemapXml_Default_ReturnsString()
        {
            var substituteSitemapService = Substitute.For<ISitemapService>();
            substituteSitemapService.GetSitemapXml().Returns("Lorem Ipsum");

            var sitemapController = new SitemapController(substituteSitemapService);

            var result = sitemapController.GenerateSitemapXml();

            Assert.NotNull(result);
        }
    }
}
