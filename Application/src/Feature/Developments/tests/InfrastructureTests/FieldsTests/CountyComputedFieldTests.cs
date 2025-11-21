using BG.Feature.Developments.Infrastructure.Fields;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using Xunit;

namespace BG.Feature.Developments.Tests.InfrastructureTests.FieldsTests
{
    public class CountyComputedFieldTests : IDisposable
    {
        Db _db { get; }

        public CountyComputedFieldTests()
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
        public void CountyComputedField_Default_ReturnsValue()
        {
            var dbItem = new DbItem("Development", ID.NewID, Templates.Pages.DevelopmentPage.ID);
            _db.Add(dbItem);

            var item = _db.GetItem(dbItem.ID);
            var expectedResult = "sitecore";

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var countyComputedField = new CountyComputedField();
                var result = countyComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(item));

                Assert.NotNull(result);
                Assert.Equal(expectedResult, (string)result);
            }
        }

        [Fact]
        public void CountyComputedField_NoDevelopmentItem_ReturnsNull()
        {
            var dbItem = new DbItem("Development", ID.NewID);
            _db.Add(dbItem);

            var item = _db.GetItem(dbItem.ID);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var countyComputedField = new CountyComputedField();
                var result = countyComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(item));

                Assert.Null(result);
            }
        }

        [Fact]
        public void CountyComputedField_NoIndexableItem_ReturnsNull()
        {
            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var countyComputedField = new CountyComputedField();
                var result = countyComputedField.ComputeFieldValue(null);

                Assert.Null(result);
            }
        }

        private static FakeSiteContext SetFakeContext()
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary
            {
                ["database"] = "master"
            });
        }
    }
}
