using BG.Feature.Awards.Repositories;
using BG.Feature.Awards.Tests.Helpers;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using Xunit;

namespace BG.Feature.Awards.Tests.RepositoriesTests
{
    public class AwardsRepositoryTests : IDisposable
    {
        Db _db { get; }

        private Item AwardItem { get; set; }

        private readonly AwardsRepository _awardsRepository;

        public AwardsRepositoryTests()
        {
            _db = new Db();
            _awardsRepository = new AwardsRepository();
        }

        // Will run after each test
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
        public void GetAwardsYearsFolder_Default_ReturnsGetAwardsYearsFolder()
        {
            var siteContext = SetFakeContext("/sitecore/content/Home/SiteSettings/AwardsYears");

            var awardItems = AwardsHelper.SetAwardsFolder();
            _db.Add(awardItems);

            using (new SiteContextSwitcher(siteContext))
            {

                var result = _awardsRepository.GetAwardsYears();

                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetAwardsYearsFolder_NoAwardsFolder_ReturnsEmptyAwardsYearsList()
        {
            var siteContext = SetFakeContext("/sitecore/content/Home/SiteSettings/AwardsYears");

            using (new SiteContextSwitcher(siteContext))
            {
                var result = _awardsRepository.GetAwardsYears();

                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetAwardsFolder_NoAwardsYearsItems_ReturnsEmptyAwardsYearsList()
        {
            var siteContext = SetFakeContext("/sitecore/content/Home/SiteSettings/AwardsYears");
            SetAwardsFolderWithoutItems();

            using (new SiteContextSwitcher(siteContext))
            {
                var result = _awardsRepository.GetAwardsYears();

                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetImageUrl_Default_ReturnsImageUrl()
        {
            var siteContext = SetFakeContext(string.Empty);
            AwardItem = AwardsHelper.SetAwardItem(_db);

            using (new SiteContextSwitcher(siteContext))
            {
                using (new Sitecore.FakeDb.Resources.Media.FakeMediaProvider())
                {
                    var result = _awardsRepository.GetImageUrl(AwardItem);

                    Assert.Empty(result);
                }
            }
        }

        [Fact]
        public void GetAwardItem_Default_ReturnsItem()
        {
            var siteContext = SetFakeContext(string.Empty);
            AwardItem = AwardsHelper.SetAwardItem(_db);

            var awardItem = _db.GetItem("/sitecore/content/Award Item");
            var awardSearchResultItem = AwardsHelper.GetAwardResultItem(awardItem);

            using (new SiteContextSwitcher(siteContext))
            {
                var result = _awardsRepository.GetAwardItem(awardSearchResultItem);

                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetAwardItem_Default_ReturnsNull()
        {
            var siteContext = SetFakeContext(string.Empty);

            var awardItem = _db.GetItem("/sitecore/content/Award Item");
            var awardSearchResultItem = AwardsHelper.GetAwardResultItem(awardItem);

            using (new SiteContextSwitcher(siteContext))
            {
                var result = _awardsRepository.GetAwardItem(awardSearchResultItem);

                Assert.Null(result);
            }
        }

        private FakeSiteContext SetFakeContext(string awardsFolderPath)
        {
            return new FakeSiteContext(new StringDictionary()
            {
                ["awardsFolderPath"] = awardsFolderPath,
                ["database"] = "master",
                ["rootPath"] = "/sitecore/content"
            });
        }

        private void SetAwardsFolderWithoutItems()
        {
            var dbHomeItem = new DbItem("Home", new ID())
            {
                new DbItem("SiteSettings", new ID(), TemplateIDs.Folder)
                {
                    new DbItem("AwardsYears", new ID(), TemplateIDs.Folder)
                }
            };

            _db.Add(dbHomeItem);
        }
    }
}
