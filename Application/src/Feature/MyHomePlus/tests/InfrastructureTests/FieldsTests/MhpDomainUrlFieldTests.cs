using BG.Feature.MyHomePlus.Infrastructure.Fields;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using Xunit;

namespace BG.Feature.MyHomePlus.Tests.InfrastructureTests.FieldsTests
{
    public class MhpDomainUrlFieldTests : IDisposable
    {
        private readonly Db _db;

        public MhpDomainUrlFieldTests()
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
            if (!disposing || _db == null)
            {
                return;
            }
            _db?.Dispose();
            SiteContextFactory.Reset();
        }

        [Fact]
        public void MMhpDomainUrlFieldTests_NoMyHomePlusItem_ReturnsNull()
        {
            var dbFakeDevItem = new DbItem("Item", ID.NewID);
            _db.Add(dbFakeDevItem);

            var fakeDevItem = _db.GetItem(dbFakeDevItem.ID);

            var siteContext = SetFakeContext("/sitecore");
            using (new SiteContextSwitcher(siteContext))
            {
                var mhpDomainUrlComputedField = new MhpDomainUrlField();
                var result =
                    mhpDomainUrlComputedField.ComputeFieldValue(
                        new Sitecore.ContentSearch.SitecoreIndexableItem(fakeDevItem));

                Assert.Null(result);
            }
        }

        [Fact]
        public void MMhpDomainUrlFieldTests_SiteInfoMissing_ReturnsNull()
        {
            var dbFakeDevItem = new DbItem("Item", ID.NewID, Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage);
            _db.Add(dbFakeDevItem);

            var fakeDevItem = _db.GetItem(dbFakeDevItem.ID);

            var siteContext = SetFakeContext("/newroot");
            using (new SiteContextSwitcher(siteContext))
            {
                Context.Site = siteContext;
                SiteContextFactory.Sites.Add(siteContext.SiteInfo);

                var mhpDomainUrlComputedField = new MhpDomainUrlField();
                var result =
                    mhpDomainUrlComputedField.ComputeFieldValue(
                        new Sitecore.ContentSearch.SitecoreIndexableItem(fakeDevItem));

                Assert.Null(result);
            }
        }

        [Fact]
        public void MhpDomainUrlFieldTests_Default_ReturnsValue()
        {
            var dbFakeDevItem = new DbItem("Item", ID.NewID, Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage);
            _db.Add(dbFakeDevItem);

            var fakeDevItem = _db.GetItem(dbFakeDevItem.ID);

            var siteContext = SetFakeContext("/sitecore");
            using (new SiteContextSwitcher(siteContext))
            {
                Context.Site = siteContext;
                SiteContextFactory.Sites.Add(siteContext.SiteInfo);

                var mhpDomainUrlComputedField = new MhpDomainUrlField();
                var result =
                    mhpDomainUrlComputedField.ComputeFieldValue(
                        new Sitecore.ContentSearch.SitecoreIndexableItem(fakeDevItem));

                Assert.NotNull(result);
            }
        }


        private static FakeSiteContext SetFakeContext(string rootPath)
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary
            {
                ["rootPath"] = rootPath,
                ["database"] = "master",
                ["name"] = "bgwebsite",
                ["hostName"] = "dev.berkeley.local",
                ["scheme"] = "https",
                ["startItem"] = "/content"
            });
        }
    }
}
