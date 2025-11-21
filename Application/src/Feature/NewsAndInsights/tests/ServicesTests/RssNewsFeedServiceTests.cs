using BG.Feature.NewsAndInsights.Models;
using BG.Feature.NewsAndInsights.Repositories;
using BG.Feature.NewsAndInsights.Services;
using BG.Feature.NewsAndInsights.Tests.Helpers;
using BG.Feature.NewsAndInsights.Tests.SearchBase;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Dictionary.Helpers;
using NSubstitute;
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
using System.IO;
using System.Linq;
using System.Web;
using Xunit;

namespace BG.Feature.NewsAndInsights.Tests.ServicesTests
{
    public class RssNewsFeedServiceTests : IDisposable
    {
        private readonly Db _db;

        private DbItem DbContextItem { get; }
        private FakeSiteContext SiteContext { get; }

        private readonly INewsRepository _substituteNewsRepository;

        public RssNewsFeedServiceTests()
        {
            _db = new Db();
            _db.Configuration.Settings["NewsRootPath"] = "/Home";

            DbContextItem = GetContextItem();
            Context.Item = _db.GetItem(DbContextItem.ID);

            SiteContext = SetFakeContext();

            var substituteDictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            substituteDictionaryExtensions.Dictionary(Arg.Any<string>(), Arg.Any<string>()).Returns("Test");
            var substituteMediaItemExtensions = Substitute.For<IMediaItemExtensions>();
            substituteMediaItemExtensions.GetImageUrl(Arg.Any<Item>(), Arg.Any<ID>()).Returns("Test");

            _substituteNewsRepository = Substitute.For<INewsRepository>();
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
        public void GetXmlData_Default_ReturnsString()
        {
            var dbRssItem = NewsHelper.GetRssFeedItem(DbContextItem);
            _db.Add(dbRssItem);

            var rssItem = _db.GetItem(dbRssItem.ID);

            var syndicationFeed = NewsHelper.CreateFeedItem(rssItem);

            HttpContext.Current = new HttpContext(
                new HttpRequest("", "http://tempuri.org", ""),
                new HttpResponse(new StringWriter())
            );

            // Create Fake Site Context
            using (new SiteContextSwitcher(SiteContext))
            {
                var rssService = new RssNewsFeedService(_substituteNewsRepository);

                //Act
                var xmlResult = rssService.GetXmlData(syndicationFeed);

                //Assert
                Assert.NotEmpty(xmlResult);
            }
        }

        [Fact]
        public void GenerateRssNewsXmlFeed_Default_ReturnsValues()
        {
            var newsItem = SetSourceItem();

            var rssNewsFeed = new RssNewsFeed
            {
                Description = "News from the Berkeley Group Berkeley Group",
                Link = "http://dev.berkeley.local",
                Source = "/sitecore/content/News",
                Title = "Berkeley Group",
                Language = "en"
            };

            var items = GetItems(newsItem.ID).ToList();

            _substituteNewsRepository.GetRssNewsFeed().ReturnsForAnyArgs(rssNewsFeed);

            using (new SiteContextSwitcher(SiteContext))
            {
                var rssFeedService = new TestableRssNewsFeedService(_substituteNewsRepository, items);
                var result = rssFeedService.GenerateRssNewsXmlFeed();

                Assert.NotNull(result);
                Assert.Equal(items.Count, result.Items.Count());
            }
        }

        [Fact]
        public void GenerateRssNewsXmlFeed_NoResults_ReturnsValues()
        {
            var rssNewsFeed = new RssNewsFeed
            {
                Description = "News from the Berkeley Group Berkeley Group",
                Link = "http://dev.berkeley.local",
                Source = "/sitecore/content/News",
                Title = "Berkeley Group",
                Language = "en"
            };

            _substituteNewsRepository.GetRssNewsFeed().ReturnsForAnyArgs(rssNewsFeed);

            using (new SiteContextSwitcher(SiteContext))
            {
                var rssFeedService = new TestableRssNewsFeedService(_substituteNewsRepository, new List<NewsSearchResultItem>());
                var result = rssFeedService.GenerateRssNewsXmlFeed();

                Assert.NotNull(result);
                Assert.Empty(result.Items);
            }
        }

        [Fact]
        public void GenerateRssNewsXmlFeed_NoDataSourceItem_ReturnsNull()
        {
            using (new SiteContextSwitcher(SiteContext))
            {
                var rssService = new RssNewsFeedService(_substituteNewsRepository);
                var result = rssService.GenerateRssNewsXmlFeed();

                Assert.Null(result);
            }
        }

        private static FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary
            {
                ["rootPath"] = "/sitecore/content",
                ["database"] = "master",
                ["targetHostName"] = "dev.berkeley.local",
                ["scheme"] = "https"
            });
        }

        private DbItem GetContextItem()
        {
            var dbContextItem = new DbItem("Home", new ID());
            _db.Add(dbContextItem);

            return dbContextItem;
        }

        private Item SetSourceItem()
        {
            var dbNews = new DbItem("News", ID.NewID);
            _db.Add(dbNews);

            return _db.GetItem(dbNews.ID);
        }

        private static IEnumerable<NewsSearchResultItem> GetItems(ID parentId)
        {
            return new List<NewsSearchResultItem>
            {
                new NewsSearchResultItem
                {
                    AllTemplates = new List<string>
                    {
                        IdHelper.NormalizeGuid(Templates.NewsArticle.ID)
                    },
                    Language = "en",
                    TemplateId = Templates.NewsArticle.ID,
                    IsLatestVersion = true,
                    Paths = new List<ID> { ID.NewID, parentId, ID.NewID },
                    NewsImageDetails = "https://dev.berkeley.local/-/media/Feature/Brand/Brand/Images-Left/st-james-left-image.ashx?rev=406cccb236e140d5a656022e1808ed0b|image/pipeg|42038",
                    NewsTitle = "My news item",
                    NewsDescription = "News from the Berkeley Group Berkeley Group",
                    NewsArticleUrl = "/my news article",
                    UpdatedDate = DateTime.Now
                }
            };
        }
    }
}
