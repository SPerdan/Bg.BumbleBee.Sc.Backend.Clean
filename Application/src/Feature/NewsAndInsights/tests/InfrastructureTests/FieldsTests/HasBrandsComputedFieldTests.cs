using BG.Feature.NewsAndInsights.Infrastructure.Fields;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using Xunit;

namespace BG.Feature.NewsAndInsights.Tests.InfrastructureTests.FieldsTests
{
    public class HasBrandsComputedFieldTests : IDisposable
    {
        private readonly Db _db;

        public HasBrandsComputedFieldTests()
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
        public void HasBrandsComputedField_NoNewsArticle_ReturnsFalse()
        {
            var dbItem = new DbItem("News Article", ID.NewID);
            _db.Add(dbItem);

            var item = _db.GetItem(dbItem.ID);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var hasBrandsComputedField = new HasBrandsComputedField();

                var result = hasBrandsComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(item));

                Assert.NotNull(result);
                Assert.False((bool)result);
            }
        }

        [Fact]
        public void HasBrandsComputedField_Default_ReturnsTrue()
        {
            var brandId = ID.NewID;
            var dbBrandItem = new DbItem("Brand", brandId);
            var dbItem = new DbItem("News Article", ID.NewID, Templates.NewsArticle.ID)
            {
                new DbField("Brands", Templates.NewsArticle.Fields.Brands)
                {
                    Value = brandId.ToString()
                }
            };
            _db.Add(dbBrandItem);
            _db.Add(dbItem);

            var item = _db.GetItem(dbItem.ID);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var hasBrandsComputedField = new HasBrandsComputedField();

                var result = hasBrandsComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(item));

                Assert.NotNull(result);
                Assert.True((bool)result);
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
