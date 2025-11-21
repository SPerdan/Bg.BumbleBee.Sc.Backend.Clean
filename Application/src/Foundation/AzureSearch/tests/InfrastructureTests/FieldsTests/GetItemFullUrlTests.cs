using BG.Foundation.AzureSearch.Infrastructure.Fields;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using Xunit;

namespace BG.Foundation.AzureSearch.Tests.InfrastructureTests.FieldsTests
{
    public class GetItemFullUrlTests : IDisposable
    {
        private readonly Db _db;

        public GetItemFullUrlTests()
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
            if (disposing && _db != null)
            {
                _db.Dispose();
            }
        }

        [Fact]
        public void GetItemFullUrl_Default_ReturnsValue()
        {
            var dbItem = new DbItem("Item", ID.NewID);
            _db.Add(dbItem);

            var item = _db.GetItem(dbItem.ID);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                Context.Site = siteContext;
                SiteContextFactory.Sites.Add(siteContext.SiteInfo);

                var getItemFullUrlComputedField = new GetItemFullUrl();
                var result = getItemFullUrlComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(item));

                Assert.NotNull(result);
                Assert.NotEmpty((string)result);
            }
        }

        [Fact]
        public void GetItemFullUrl_NoIndexableItem_ReturnsValue()
        {
            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var getItemFullUrlComputedField = new GetItemFullUrl();
                var result = getItemFullUrlComputedField.ComputeFieldValue(null);

                Assert.Null(result);
            }
        }

        private static FakeSiteContext SetFakeContext()
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary
            {
                ["database"] = "master",
                ["name"] = "website",
                ["rootPath"] = "/sitecore",
                ["startItem"] = "/content"
            });
        }
    }
}
