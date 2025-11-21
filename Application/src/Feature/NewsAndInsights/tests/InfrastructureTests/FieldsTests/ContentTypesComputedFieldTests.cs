using BG.Feature.NewsAndInsights.Infrastructure.Fields;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using Xunit;

namespace BG.Feature.NewsAndInsights.Tests.InfrastructureTests.FieldsTests
{
    public class ContentTypesComputedFieldTests : IDisposable
    {
        private readonly Db _db;

        public ContentTypesComputedFieldTests()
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
        public void ContentTypesComputedField_NoNewsArticle_ReturnsNull()
        {
            var dbItem = new DbItem("Item", ID.NewID);
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var contentTypesComputedField = new ContentTypesComputedField();

                var result = contentTypesComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(item));

                Assert.Null(result);
            }
        }

        [Fact]
        public void ContentTypesComputedField_NoContentTypeField_ReturnsEmpty()
        {
            var dbItem = new DbItem("Item", ID.NewID, Templates.NewsArticle.ID);
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var contentTypesComputedField = new ContentTypesComputedField();

                var result = contentTypesComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(item));

                Assert.Empty((List<ID>)result);
            }
        }

        [Fact]
        public void ContentTypesComputedField_Default_ReturnsValue()
        {
            var dbItem = new DbItem("Item", ID.NewID, Templates.NewsArticle.ID)
            {
                new DbField("Content Type", Templates.NewsArticle.Fields.ContentType)
                {
                    Value = ID.NewID.ToString()
                }
            };
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var contentTypesComputedField = new ContentTypesComputedField();

                var result = contentTypesComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(item));

                Assert.NotEmpty((List<ID>)result);
                Assert.Single((List<ID>)result);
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
