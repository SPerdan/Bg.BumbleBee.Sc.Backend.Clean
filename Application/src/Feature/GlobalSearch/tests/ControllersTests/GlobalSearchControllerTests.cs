using BG.Feature.GlobalSearch.Controllers;
using BG.Feature.GlobalSearch.Models;
using BG.Feature.GlobalSearch.Services;
using BG.Foundation.Dictionary.Helpers;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using Xunit;

namespace BG.Feature.GlobalSearch.Tests.ControllersTests
{
    public class GlobalSearchControllerTests : IDisposable
    {
        Db _db { get; set; }

        public GlobalSearchControllerTests()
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
        public void Search_Default_EmptyResult()
        {
            var query = new GlobalSearchQuery
            {
                Page = 1,
                QueryText = "test",
                NoOfResults = 10
            };

            var substituteGlobalSearchService = Substitute.For<IGlobalSearchService>();
            substituteGlobalSearchService.SearchGlobalItems(query).Returns(new GlobalSearchResults());

            var substituteDictionary = Substitute.For<IDictionaryExtensions>();

            var globalSearchController = new GlobalSearchController(substituteGlobalSearchService, substituteDictionary);

            var siteContext = SetFakeContext();
            SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = globalSearchController.Search("test", 0);

                Assert.NotNull(result);
            }
        }

        [Fact]
        public void Search_EmptyQueryString_EmptyResult()
        {
            var query = new GlobalSearchQuery
            {
                Page = 1,
                QueryText = "",
                NoOfResults = 10
            };

            var substituteGlobalSearchService = Substitute.For<IGlobalSearchService>();
            substituteGlobalSearchService.SearchGlobalItems(query).Returns(new GlobalSearchResults());

            var substituteDictionary = Substitute.For<IDictionaryExtensions>();

            var globalSearchController = new GlobalSearchController(substituteGlobalSearchService, substituteDictionary);

            var siteContext = SetFakeContext();
            SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = globalSearchController.Search("", 1);

                Assert.NotNull(result);
            }
        }

        [Fact]
        public void Search_Default_ErrorResponse()
        {
            var substituteGlobalSearchService = Substitute.For<IGlobalSearchService>();
            substituteGlobalSearchService.SearchGlobalItems(Arg.Any<GlobalSearchQuery>()).Throws(new Exception());

            var substituteDictionary = Substitute.For<IDictionaryExtensions>();
            var globalSearchController =
                new GlobalSearchController(substituteGlobalSearchService, substituteDictionary);

            var siteContext = SetFakeContext();
            SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = globalSearchController.Search("test");

                Assert.NotNull(result);
            }
        }

        private FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary
            {
                ["database"] = "master",
                ["rootPath"] = "/sitecore/content",
                ["dictionaryPath"] = "/sitecore/content/BGTenant/GroupWebsite/Home/Data/Dictionary"
            });
        }

        private void SetDictionaryStructure(Db _db)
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

    }
}
