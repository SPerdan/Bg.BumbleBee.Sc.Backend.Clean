using BG.Feature.NewsAndInsights.Models;
using BG.Feature.NewsAndInsights.Repositories;
using BG.Feature.NewsAndInsights.Services;
using NSubstitute;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BG.Feature.NewsAndInsights.Tests.ServicesTests
{
    public class NewsServiceTests : IDisposable
    {
        private readonly Db _db;
        private readonly INewsRepository _substituteNewsRepository;
        private readonly INewsSearchService _substituteNewsSearchService;

        private readonly NewsService _newsService;

        public NewsServiceTests()
        {
            _db = new Db();
            _db.Configuration.Settings[Constants.RelatedLatestNews.MaxItems.ToString()] = "5";
            _db.Configuration.Settings[Constants.RelatedLatestNews.MinCategories.ToString()] = "1";

            _substituteNewsRepository = Substitute.For<INewsRepository>();
            _substituteNewsSearchService = Substitute.For<INewsSearchService>();

            _newsService = new NewsService(_substituteNewsRepository, _substituteNewsSearchService);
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
        public void GetDevelopmentNews_Default_ReturnsValue()
        {
            const string selectedDevelopment = "Selected Development";

            var dbItem = new DbItem("development page");
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            _substituteNewsRepository.GetSelectedNews(item).ReturnsForAnyArgs(selectedDevelopment);

            var result = _newsService.GetDevelopmentNews(item);

            Assert.NotNull(result);
            Assert.Equal(selectedDevelopment, result);
        }

        [Fact]
        public void GetRelatedLatestNews_CorporateNewsItem_ReturnsData()
        {
            var relatedLatestNewsModel = CreateRelatedLatestNewsModel();
            relatedLatestNewsModel.SelectedCategories = new List<ID> { new ID(), new ID(), new ID() };

            const string title1 = "Groups full year";
            const string description1 = "Group has today announced its audited results for the financial year";
            const string linkHref1 = "";

            const string title2 = "Creating communities: lessons";
            const string description2 = "We are working in partnership with local people";
            const string linkHref2 = "";

            var siteContext = SetFakeContext();
            SetDictionaryStructure();
            using (new SiteContextSwitcher(siteContext))
            {
                _substituteNewsRepository.GetCurrentNewsItemData().ReturnsForAnyArgs(relatedLatestNewsModel);
                _substituteNewsSearchService.SearchRelatedLatestNews(new NewsQuery()).ReturnsForAnyArgs(new NewsResults()
                {
                    NewsItems = new List<NewsItem>
                    {
                        new NewsItem
                        {
                            Title = title1,
                            Description = description1,
                            LinkHref = linkHref1
                        },
                        new NewsItem
                        {
                            Title = title2,
                            Description = description2,
                            LinkHref = linkHref2
                        }

                    },
                    TotalNoOfItems = 2
                });

                var result = _newsService.GetRelatedLatestNews();

                Assert.NotNull(result);

                Assert.Equal(title1, result.First().Title);
                Assert.Equal(description1, result.First().ShortDescription);
                Assert.Equal(linkHref1, result.First().LinkHref);

                Assert.Equal(title2, result.Last().Title);
                Assert.Equal(description2, result.Last().ShortDescription);
                Assert.Equal(linkHref2, result.Last().LinkHref);
            }
        }


        [Fact]
        public void GetRelatedLatestNews_NonCorporateNewsItem_ReturnsData()
        {
            var relatedLatestNewsModel = CreateRelatedLatestNewsModel();
            relatedLatestNewsModel.SelectedCategories = new List<ID> { };

            const string title1 = "Groups full year";
            const string description1 = "Group has today announced its audited results for the financial year";
            const string linkHref1 = "";

            const string title2 = "Creating communities: lessons";
            const string description2 = "We are working in partnership with local people";
            const string linkHref2 = "";

            var siteContext = SetFakeContext();
            SetDictionaryStructure();
            using (new SiteContextSwitcher(siteContext))
            {
                _substituteNewsRepository.GetCurrentNewsItemData().ReturnsForAnyArgs(relatedLatestNewsModel);
                _substituteNewsSearchService.SearchRelatedLatestNews(new NewsQuery()).ReturnsForAnyArgs(new NewsResults()
                {
                    NewsItems = new List<NewsItem>
                {
                    new NewsItem
                    {
                        Title = title1,
                        Description = description1,
                        LinkHref = linkHref1
                    },
                    new NewsItem
                    {
                        Title = title2,
                        Description = description2,
                        LinkHref = linkHref2
                    }

                },
                    TotalNoOfItems = 2
                });

                var result = _newsService.GetRelatedLatestNews();

                Assert.NotNull(result);

                Assert.Equal(title1, result.First().Title);
                Assert.Equal(description1, result.First().ShortDescription);
                Assert.Equal(linkHref1, result.First().LinkHref);

                Assert.Equal(title2, result.Last().Title);
                Assert.Equal(description2, result.Last().ShortDescription);
                Assert.Equal(linkHref2, result.Last().LinkHref);
            }
        }

        [Fact]
        public void GetRelatedLatestNews_NonCorporateNewsItem_ReturnsEmptyData()
        {
            var relatedLatestNewsModel = CreateRelatedLatestNewsModel();
            relatedLatestNewsModel.SelectedCategories = new List<ID> { };

            var siteContext = SetFakeContext();
            SetDictionaryStructure();
            using (new SiteContextSwitcher(siteContext))
            {
                _substituteNewsRepository.GetCurrentNewsItemData().ReturnsForAnyArgs(relatedLatestNewsModel);
                _substituteNewsSearchService.SearchRelatedLatestNews(new NewsQuery()).ReturnsForAnyArgs(new NewsResults());

                var result = _newsService.GetRelatedLatestNews();

                Assert.NotNull(result);
            }
        }

        private static RelatedLatestNews CreateRelatedLatestNewsModel()
        {
            return new RelatedLatestNews
            {
                CurrentNewsId = new ID(),
                SelectedDevelopments = new List<ID> { new ID(), new ID(), new ID() },
                SelectedBrands = new List<ID> { new ID(), new ID(), new ID() }
            };
        }

        private void SetDictionaryStructure()
        {
            var dbStructure =
                new DbItem("BGTenant", new ID())
                {
                    new DbItem("GroupWebsite", new ID())
                    {
                        new DbItem("Home", new ID())
                        {
                            new DbItem("Data", new ID())
                            {
                                new DbItem("Dictionary", new ID())
                            }
                        }
                    }
                };

            _db.Add(dbStructure);
        }

        private FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary()
            {
                ["rootPath"] = "/sitecore/content",
                ["database"] = "master",
                ["dictionaryPath"] = "/sitecore/content/BGTenant/GroupWebsite/Home/Data/Dictionary"
            });
        }

    }
}
