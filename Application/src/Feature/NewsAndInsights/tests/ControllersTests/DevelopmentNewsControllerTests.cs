using BG.Feature.NewsAndInsights.Controllers;
using BG.Feature.NewsAndInsights.Models;
using BG.Feature.NewsAndInsights.Services;
using BG.Foundation.Dictionary.Helpers;
using NSubstitute;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using Xunit;

namespace BG.Feature.NewsAndInsights.Tests.ControllersTests
{
    public class DevelopmentNewsControllerTests : IDisposable
    {
        private readonly Db _db;
        private readonly IDevelopmentNewsSearchService _substituteNewsSearchService;
        private readonly INewsService _substituteNewsService;
        private readonly DevelopmentNewsController _developmentNewsController;
        private readonly IDictionaryExtensions _substituteDictionary;

        public DevelopmentNewsControllerTests()
        {
            _db = new Db();

            _substituteNewsSearchService = Substitute.For<IDevelopmentNewsSearchService>();
            _substituteNewsService = Substitute.For<INewsService>();
            _substituteDictionary = Substitute.For<IDictionaryExtensions>();

            _developmentNewsController = new DevelopmentNewsController(_substituteNewsSearchService, _substituteNewsService, _substituteDictionary);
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
            var DbContextItem = _db.GetItem(dbItem.ID);
            Context.Item = _db.GetItem(DbContextItem.ID);

            var siteContext = SetFakeContext();
            SetDictionaryStructure();
            using (new SiteContextSwitcher(siteContext))
            {
                _substituteNewsService.GetDevelopmentNews(DbContextItem).ReturnsForAnyArgs(selectedDevelopment);
                _substituteNewsSearchService.SearchDevelopmentNews(new NewsQuery()).ReturnsForAnyArgs(new NewsResults());

                var result = _developmentNewsController.GetDevelopmentNews();

                Assert.NotNull(result);
            }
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