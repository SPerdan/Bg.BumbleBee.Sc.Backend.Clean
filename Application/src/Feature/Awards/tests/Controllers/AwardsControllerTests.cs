using BG.Feature.Awards.Controllers;
using BG.Feature.Awards.Models;
using BG.Feature.Awards.Services;
using BG.Feature.Awards.Tests.Helpers;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using Xunit;

namespace BG.Feature.Awards.Tests.Controllers
{
    public class AwardsControllerTests : IDisposable
    {
        Db _db { get; set; }

        public AwardsControllerTests()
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
        public void GetAllAwards_Default_ReturnsItems()
        {
            var dbAwardItems = AwardsHelper.SetAwardsFolder();
            _db.Add(dbAwardItems);

            var awardItems = _db.GetItem(dbAwardItems.ID);

            var awardYears = AwardsHelper.GetAwardsList(awardItems);

            var substituteAwardsService = Substitute.For<IAwardsService>();
            var substituteAwardsSearchService = Substitute.For<IAwardsSearchService>();

            substituteAwardsService.GetAwardsYears().Returns(awardYears);

            var awardsController = new AwardsController(substituteAwardsService, substituteAwardsSearchService);

            var result = awardsController.GetAllAwards();

            Assert.NotNull(result);
        }

        [Fact]
        public void Awards_Default_EmptyResult()
        {
            var query = new AwardsQuery
            {
                Page = 0,
                AwardYear = -2
            };

            var substituteAwardsService = Substitute.For<IAwardsService>();
            var substituteAwardsSearchService = Substitute.For<IAwardsSearchService>();

            substituteAwardsSearchService.SearchAwards(query).Returns(new AwardsResults());

            var awardsController = new AwardsController(substituteAwardsService, substituteAwardsSearchService);

            var siteContext = SetFakeContext();
            SetDictionaryStructure();
            using (new SiteContextSwitcher(siteContext))
            {
                var result = awardsController.Awards(-2, 0);

                Assert.NotNull(result);
            }

        }

        [Fact]
        public void Search_Default_ErrorResponse()
        {
            var substituteAwardsService = Substitute.For<IAwardsService>();

            var substituteAwardsSearchService = Substitute.For<IAwardsSearchService>();
            substituteAwardsSearchService.SearchAwards(Arg.Any<AwardsQuery>()).Throws(new Exception());

            var globalSearchController = new AwardsController(substituteAwardsService, substituteAwardsSearchService);

            var siteContext = SetFakeContext();
            SetDictionaryStructure();
            using (new SiteContextSwitcher(siteContext))
            {
                var result = globalSearchController.Awards(2010, 1, 6);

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
