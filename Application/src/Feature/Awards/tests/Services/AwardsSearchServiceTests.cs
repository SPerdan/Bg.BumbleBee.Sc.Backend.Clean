using BG.Feature.Awards.Models;
using BG.Feature.Awards.Repositories;
using BG.Feature.Awards.Tests.SearchBase;
using NSubstitute;
using Sitecore;
using Sitecore.Collections;
using Sitecore.ContentSearch.Utilities;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Xunit;

namespace BG.Feature.Awards.Tests.Services
{
    public class AwardsSearchServiceTests : IDisposable
    {
        private readonly Db _db;
        private DbItem DbContextItem { get; }

        private readonly IAwardsRepository _substituteAwardsRepository;
        private FakeSiteContext SiteContext { get; }

        public AwardsSearchServiceTests()
        {
            _db = new Db();
            _db.Configuration.Settings["AwardsRootPath"] = "/Home/Data/Awards";

            DbContextItem = GetContextItem();
            Context.Item = _db.GetItem(DbContextItem.ID);

            _substituteAwardsRepository = Substitute.For<IAwardsRepository>();
            SiteContext = SetFakeContext();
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
        public void SearchAwards_Default_ReturnsValues()
        {
            var query = new AwardsQuery
            {
                AwardYear = DateTime.Now.AddYears(-1).Year,
                NoOfResults = 3,
                Page = 0
            };

            var awardResult = new AwardItem
            {
                Date = DateTime.Now.ToString(CultureInfo.InvariantCulture),
                Description = "my test award",
                Title = "Test Award"
            };

            var items = GetItems();

            _substituteAwardsRepository.GetAwardItem(items.FirstOrDefault()).ReturnsForAnyArgs(awardResult);

            using (new SiteContextSwitcher(SiteContext))
            {
                var searchService = new TestableAwardsSearchService(_substituteAwardsRepository, items);

                var result = searchService.SearchAwards(query);

                Assert.NotNull(result);
                Assert.Equal(awardResult, result.AwardsItems[0]);
            }
        }

        [Fact]
        public void SearchAwards_NoResults_ReturnsNull()
        {
            var query = new AwardsQuery
            {
                AwardYear = DateTime.Now.AddYears(-1).Year,
                NoOfResults = 3,
                Page = 0
            };

            var awardResult = new AwardItem
            {
                Date = DateTime.Now.ToString(CultureInfo.InvariantCulture),
                Description = "my test award",
                Title = "Test Award"
            };

            var items = GetItems();

            _substituteAwardsRepository.GetAwardItem(items.FirstOrDefault()).ReturnsForAnyArgs(awardResult);

            using (new SiteContextSwitcher(SiteContext))
            {
                var searchService = new TestableAwardsSearchService(_substituteAwardsRepository, new List<AwardsSearchResultItem>());

                var result = searchService.SearchAwards(query);

                Assert.Null(result);
            }
        }

        private static FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary
            {
                ["rootPath"] = "/sitecore/content",
                ["database"] = "master"
            });
        }

        private static IEnumerable<AwardsSearchResultItem> GetItems()
        {
            return new List<AwardsSearchResultItem>
            {
                new AwardsSearchResultItem
                {
                    AllTemplates = new List<string> {IdHelper.NormalizeGuid(Templates.Award.ID)},
                    Language = "en",
                    TemplateId = Templates.Award.ID,
                    IsLatestVersion = true,
                    AwardDate = DateTime.Now.AddYears(-1),
                    AwardId = ID.NewID
                },
                new AwardsSearchResultItem
                {
                    AllTemplates = new List<string> {IdHelper.NormalizeGuid(Templates.Award.ID)},
                    Language = "en",
                    TemplateId = Templates.Award.ID,
                    IsLatestVersion = true,
                    AwardDate = DateTime.Now,
                    AwardId = ID.NewID
                },
                new AwardsSearchResultItem
                {
                    AllTemplates = new List<string> {IdHelper.NormalizeGuid(Templates.Award.ID)},
                    Language = "en",
                    TemplateId = Templates.Award.ID,
                    IsLatestVersion = true,
                    AwardDate = DateTime.Now.AddYears(-2),
                    AwardId = ID.NewID
                }
            };
        }

        private DbItem GetContextItem()
        {
            var dbContextItem = new DbItem("Home", new ID())
            {
                new DbItem("Data", ID.NewID)
                {
                    new DbItem("Awards", ID.NewID)
                }
            };
            _db.Add(dbContextItem);

            return dbContextItem;
        }
    }
}
