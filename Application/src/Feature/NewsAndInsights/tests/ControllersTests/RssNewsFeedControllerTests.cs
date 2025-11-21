using BG.Feature.NewsAndInsights.Controllers;
using BG.Feature.NewsAndInsights.Services;
using BG.Feature.NewsAndInsights.Tests.Helpers;
using NSubstitute;
using Sitecore.Data;
using Sitecore.FakeDb;
using System;
using Xunit;

namespace BG.Feature.NewsAndInsights.Tests.ControllersTests
{
    public class RssNewsFeedControllerTests : IDisposable
    {
        Db _db { get; set; }

        public RssNewsFeedControllerTests()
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
        public void GenerateRssNewsFeed_Default_ReturnsString()
        {
            var dbRssItem = NewsHelper.GetRssFeedItem(GetContextItem());
            _db.Add(dbRssItem);

            var rssItem = _db.GetItem(dbRssItem.ID);

            var syndicationFeed = NewsHelper.CreateFeedItem(rssItem);

            var substituteRssNewsFeedService = Substitute.For<IRssNewsFeedService>();
            substituteRssNewsFeedService.GenerateRssNewsXmlFeed().Returns(syndicationFeed);
            substituteRssNewsFeedService.GetXmlData(syndicationFeed).Returns("random text");

            var rssFeedController = new RssNewsFeedController(substituteRssNewsFeedService);

            var result = rssFeedController.GenerateRssNewsFeed();

            Assert.NotNull(result);
        }

        private DbItem GetContextItem()
        {
            var dbContextItem = new DbItem("Home", new ID());
            _db.Add(dbContextItem);

            return dbContextItem;
        }
    }
}
