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
    public class HasCategoriesComputedFieldTests : IDisposable
    {
        private readonly Db _db;

        public HasCategoriesComputedFieldTests()
        {
            _db = new Db();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        [Fact]
        public void HasCategoriesComputedField_NoNewsArticle_ReturnsFalse()
        {
            var dbItem = new DbItem("News Article", ID.NewID);
            _db.Add(dbItem);

            var item = _db.GetItem(dbItem.ID);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var hasCategoriesComputedField = new HasCategoriesComputedField();

                var result = hasCategoriesComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(item));

                Assert.NotNull(result);
                Assert.False((bool)result);
            }
        }

        [Fact]
        public void HasCategoriesComputedField_Default_ReturnsTrue()
        {
            var categoryId = ID.NewID;
            var dbCategory = new DbItem("Category", categoryId);
            var dbItem = new DbItem("News Article", ID.NewID, Templates.NewsArticle.ID)
            {
                new DbField("Categories", Templates.NewsArticle.Fields.Categories)
                {
                    Value = categoryId.ToString()
                }
            };
            _db.Add(dbCategory);
            _db.Add(dbItem);

            var item = _db.GetItem(dbItem.ID);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var hasCategoriesComputedField = new HasCategoriesComputedField();

                var result = hasCategoriesComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(item));

                Assert.NotNull(result);
                Assert.True((bool)result);
            }
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing && _db != null)
            {
                _db.Dispose();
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
