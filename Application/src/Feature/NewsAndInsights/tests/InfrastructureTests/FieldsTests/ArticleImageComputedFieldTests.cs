using BG.Feature.NewsAndInsights.Infrastructure.Fields;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using Xunit;

namespace BG.Feature.NewsAndInsights.Tests.InfrastructureTests.FieldsTests
{
    public class ArticleImageComputedFieldTests : IDisposable
    {
        private readonly Db _db;

        public ArticleImageComputedFieldTests()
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
        public void ArticleImageComputedField_Default_ReturnsValue()
        {
            var imageId = ID.NewID;
            var imageItem = new DbItem("My Image", imageId)
            {
                new DbField("Size")
                {
                    Value = "25"
                },
                new DbField("Mime Type")
                {
                    Value = "image"
                }
            };

            imageItem.ParentID = ItemIDs.MediaLibraryRoot;

            var dbItem = new DbItem("News Article", ID.NewID, Templates.NewsArticle.ID)
            {
                new DbField("Required Image", Templates.NewsArticle.Fields.ImageRequired)
                {
                    Value = $"<link linktype=\"media\" mediaid=\"{imageId}\" height=\"50\" width=\"50\" />"
                }
            };

            _db.Add(imageItem);
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            var siteContext = SetFakeContext();

            using (new SiteContextSwitcher(siteContext))
            {
                Context.Site = siteContext;
                SiteContextFactory.Sites.Add(siteContext.SiteInfo);

                var articleImageComputedField = new ArticleImageComputedField();

                var result = articleImageComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(item));

                Assert.NotNull(result);
            }
        }

        [Fact]
        public void ArticleImageComputedField_NoRequiredImage_ReturnsNull()
        {
            var dbItem = new DbItem("News Article", ID.NewID, Templates.NewsArticle.ID);
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            var siteContext = SetFakeContext();

            using (new SiteContextSwitcher(siteContext))
            {
                var articleImageComputedField = new ArticleImageComputedField();

                var result = articleImageComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(item));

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
                ["rootPath"] = "/sitecore/content",
                ["domain"] = "extranet",
                ["startItem"] = "/News Article",
                ["hostName"] = "dev.berkeley.local"
            });
        }
    }
}
