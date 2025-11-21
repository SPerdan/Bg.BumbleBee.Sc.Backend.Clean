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
    public class HasTypesComputedFieldTests : IDisposable
    {
        private readonly Db _db;

        public HasTypesComputedFieldTests()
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
        public void HasTypesComputedField_NoNewsArticle_ReturnsFalse()
        {
            var dbItem = new DbItem("News Article", ID.NewID);
            _db.Add(dbItem);

            var item = _db.GetItem(dbItem.ID);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var hasTypesComputedField = new HasTypesComputedField();
                var result = hasTypesComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(item));

                Assert.NotNull(result);
                Assert.False((bool)result);
            }
        }

        [Fact]
        public void HasTypesComputedField_NoContentTypeField_ReturnsFalse()
        {
            var dbItem = new DbItem("News Article", ID.NewID, Templates.NewsArticle.ID);
            _db.Add(dbItem);

            var item = _db.GetItem(dbItem.ID);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var hasTypesComputedField = new HasTypesComputedField();
                var result = hasTypesComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(item));

                Assert.NotNull(result);
                Assert.False((bool)result);
            }
        }

        [Fact]
        public void HasTypesComputedField_Default_ReturnsTrue()
        {
            var dbItem = new DbItem("News Article", ID.NewID, Templates.NewsArticle.ID)
            {
                new DbField("ContentType", Templates.NewsArticle.Fields.ContentType)
                {
                    Value = ID.NewID.ToString()
                }
            };
            _db.Add(dbItem);

            var item = _db.GetItem(dbItem.ID);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var hasTypesComputedField = new HasTypesComputedField();
                var result = hasTypesComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(item));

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
