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
    public class BaseImageComputedFieldTests : IDisposable
    {
        private readonly Db _db;

        public BaseImageComputedFieldTests()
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
        public void BaseImageComputedField_Default_ReturnsValue()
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

            var dbItem = new DbItem("Inspiration Article", ID.NewID, Templates.InspirationArticle.ID)
            {
                new DbField("Base Image", BG.Foundation.BaseTemplates.Templates.Base.SingleImage)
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

                var baseImageComputedField = new BaseImageComputedField();

                var result = baseImageComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(item));

                Assert.NotNull(result);
            }
        }

        [Fact]
        public void BaseImageComputedField_NoRequiredImage_ReturnsNull()
        {
            var dbItem = new DbItem("News Article", ID.NewID, Templates.InspirationArticle.ID);
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            var siteContext = SetFakeContext();

            using (new SiteContextSwitcher(siteContext))
            {
                var baseImageComputedField = new BaseImageComputedField();

                var result = baseImageComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(item));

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
                ["startItem"] = "/Inspiration Article",
                ["hostName"] = "dev.berkeley.local"
            });
        }
    }
}
