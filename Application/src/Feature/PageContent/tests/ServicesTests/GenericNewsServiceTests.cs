using BG.Feature.PageContent.Models;
using BG.Feature.PageContent.Repositories;
using BG.Feature.PageContent.Services;
using BG.Feature.PageContent.Tests.Helpers;
using BG.Foundation.BumbleBeeScSettings.Models;
using BG.Foundation.Dictionary.Helpers;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Xunit;

namespace BG.Feature.PageContent.Tests.ServicesTests
{
    public class GenericNewsServiceTests : IDisposable
    {
        private readonly Db _db;

        private readonly IPageContentRepository _pageContentRepository;

        private readonly IDictionaryExtensions _dictionaryExtensions;

        private readonly GenericNewsService _genericNewsService;

        public GenericNewsServiceTests()
        {
            _db = new Db();

            _pageContentRepository = Substitute.For<IPageContentRepository>();

            _dictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            _dictionaryExtensions.Dictionary("/FirstTab", "All").Returns("All");

            _genericNewsService = new GenericNewsService(_pageContentRepository, _dictionaryExtensions);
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
        public void GetGenericNews_Default_ReturnsGenericNewsItems()
        {
            const string nameArticle1 = "Article 1";
            const string nameArticle2 = "Article 2";

            const string shortDescriptionArticle1 = "Article 1 is a generic news item";
            const string shortDescriptionArticle2 = "Article 2 is a generic news item";

            const string typeOfCategoryArticle1 = "2020";
            const string typeOfCategoryArticle2 = "2021";

            const int itemsPerPage = 9;

            _pageContentRepository.GetGenericNewsArticleItems().Returns(new List<Item>());

            var genericNewsArticle1 = CreateGenericNewsArticleStructure(nameArticle1, shortDescriptionArticle1);
            var genericNewsArticle2 = CreateGenericNewsArticleStructure(nameArticle2, shortDescriptionArticle2);

            var genericNewsArticles = new List<GenericNewsArticle> { genericNewsArticle1, genericNewsArticle2 };

            _pageContentRepository.GetGenericNewsArticleItemsDate(Arg.Any<List<Item>>(), "All").Returns(genericNewsArticles);

            var tags = new List<string> { typeOfCategoryArticle1, typeOfCategoryArticle2 };

            _pageContentRepository.GetGenericNewsTags(Arg.Any<List<Item>>()).Returns(tags);

            var siteContext = PageContentHelper.SetFakeContext();
            PageContentHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _genericNewsService.GetGenericNews("All", itemsPerPage);

                // Assert
                Assert.NotNull(result);
                Assert.Equal(genericNewsArticles.Count, result.News.Count());
                Assert.Equal(nameArticle1, result.News.FirstOrDefault().Title);
                Assert.Equal(nameArticle2, result.News.LastOrDefault().Title);
                Assert.Equal(shortDescriptionArticle1, result.News.FirstOrDefault().ShortDescription);
                Assert.Equal(shortDescriptionArticle2, result.News.LastOrDefault().ShortDescription);
                Assert.Equal(itemsPerPage, result.Configuration.ItemsPerPage);
            }
        }

        [Fact]
        public void GetGenericNews_Default_ReturnsGenericNewsItemsEmpty()
        {
            const int itemsPerPage = 9;
            const string noGenericNewsMessage = "No generic news available";

            _pageContentRepository.GetGenericNewsArticleItems().Returns(new List<Item>());
            _pageContentRepository.GetGenericNewsArticleItemsDate(Arg.Any<List<Item>>(), "2020").Returns(new List<GenericNewsArticle>());
            _pageContentRepository.GetGenericNewsTags(Arg.Any<List<Item>>()).Returns(new List<string>());

            _dictionaryExtensions.Dictionary("/NoGenericNewsMessage",
                "No generic news available").Returns(noGenericNewsMessage);

            var siteContext = PageContentHelper.SetFakeContext();
            PageContentHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _genericNewsService.GetGenericNews("2020", itemsPerPage);

                // Assert
                Assert.NotNull(result);
                Assert.Equal(itemsPerPage, result.Configuration.ItemsPerPage);
                Assert.Equal(noGenericNewsMessage, result.Configuration.HeaderTemplateMessage);
            }
        }

        [Fact]
        public void GetGenericNews_Default_ReturnsExceptions()
        {
            _pageContentRepository.GetGenericNewsArticleItems().Throws(new Exception());

            // Act
            var result = _genericNewsService.GetGenericNews("2020", 9);

            // Assert
            Assert.Null(result);
        }


        [Fact]
        public void GetGenericNewsTags_Default_ReturnsItems()
        {
            _pageContentRepository.GetGenericNewsArticleItems().Returns(new List<Item>());

            // Act
            var result = _genericNewsService.GetGenericNewsTags();

            // Assert
            Assert.NotNull(result);
        }

        private static GenericNewsArticle CreateGenericNewsArticleStructure(string title, string shortDescription)
        {
            return new GenericNewsArticle()
            {
                Date = DateTime.Now.ToString(CultureInfo.InvariantCulture),
                Image = new Image
                {
                    Alt = "image 1",
                    Path = "/home/image1"
                },
                Title = title,
                ShortDescription = shortDescription,
                Button = new Button
                {
                    Name = "Read More",
                    Url = "home/item"
                }
            };
        }
    }
}
