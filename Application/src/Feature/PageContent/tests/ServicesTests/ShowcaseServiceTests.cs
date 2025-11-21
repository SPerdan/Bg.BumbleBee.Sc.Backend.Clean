using BG.Feature.PageContent.Services;
using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.FakeDb;
using Sitecore.Mvc.Presentation;
using System;
using Xunit;

namespace BG.Feature.PageContent.Tests.ServicesTests
{
    public class ShowcaseServiceTests : IDisposable
    {
        private readonly Db _db;

        // Will run before each test
        public ShowcaseServiceTests()
        {
            _db = new Db();
        }

        // Will run after each test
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
            _db.Dispose();
        }

        [Fact]
        public void GetShowcaseCard_Default_ReturnsItems()
        {
            // Arrange
            // Create test items
            var referencedId = ID.NewID;
            var renderingId = ID.NewID;

            var dbContentTypeFieldValue = new DbField("ContentType", Templates.Showcase.Fields.ContentType)
            {
                Value = "news tag"
            };
            var dbContentTypeItem = new DbItem("ContentTypeItem", ID.NewID) { dbContentTypeFieldValue };

            _db.Add(dbContentTypeItem);
            var tagTypeItem = _db.GetItem(dbContentTypeItem.ID);

            var dbContentTypeRefField = new DbField("Icon", Templates.Showcase.Fields.ReferencedType)
            {
                Value = tagTypeItem.ID.ToString()
            };

            var dbPageTitleField = new DbField("Page Title", Templates.Showcase.Fields.PageTitle)
            {
                Name = "Page Title",
                Value = "Page title"
            };
            var dbDateField = new DbField("Page Date", Templates.Showcase.Fields.Date)
            {
                Name = "Date",
                Value = "20200512T210000Z"
            };

            var dbReferencedItem = new DbItem("NewsArticle", referencedId, ID.NewID)
            {
                { FieldIDs.LayoutField, SetLayout() },
                dbPageTitleField, dbDateField, dbContentTypeRefField
            };

            _db.Add(dbReferencedItem);
            var referencedItem = _db.GetItem(dbReferencedItem.ID); // news article item


            var dbReferencedFieldValue = new DbField("ReferenceField", Templates.Showcase.Fields.SourceItem)
            {
                Value = referencedItem.ID.ToString(),
            };

            var dbSourceItem = new DbItem("Showcase", renderingId) { dbReferencedFieldValue };
            _db.Add(dbSourceItem);
            var renderingSourceItem = _db.GetItem(dbSourceItem.ID); // showcaseItem

            // setup substitutes
            var showCaseService = new ShowcaseService();

            using (RenderingContext.EnterContext(new Rendering() {Item = renderingSourceItem}))
            {
                // Act
                var result = showCaseService.GetShowcaseCard();

                // Assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetShowcaseCard_Default_ReturnsNull()
        {
            //Arrange
            var showcaseService = new ShowcaseService();

            // Act
            var result = showcaseService.GetShowcaseCard();

            // Assert
            Assert.Null(result.RenderingItem);

        }

        [Fact]
        public void GetShowcaseCard_Default_ReturnsEmptyModel()
        {
            // Arrange
            // Create test items
            var renderingId = ID.NewID;

            var dbReferencedFieldValue = new DbField("ReferenceField", Templates.Showcase.Fields.SourceItem)
            {
                Value = ID.NewID.ToString(),
            };

            var dbSourceItem = new DbItem("Showcase", renderingId) { dbReferencedFieldValue };
            _db.Add(dbSourceItem);
            var renderingSourceItem = _db.GetItem(dbSourceItem.ID); // showcaseItem

            var showCaseService = new ShowcaseService();

            using (RenderingContext.EnterContext(new Rendering() {Item = renderingSourceItem }))
            {
                // Act
                var result = showCaseService.GetShowcaseCard();

                // Assert
                Assert.NotNull(result);
                Assert.Null(result.Title);
                Assert.Null(result.Link);
            }
        }

        private string SetLayout()
        {
            // Arrange
            var deviceId = new ID();
            var layoutId = new ID();

            // set Layout
            var layoutItem = new DbItem("Layout", ItemIDs.LayoutRoot, TemplateIDs.MainSection)
            {
                ParentID = ItemIDs.RootID,
                Children =
                {
                    new DbItem("Devices", ItemIDs.DevicesRoot, TemplateIDs.Node)
                    {
                        new DbItem("Default", deviceId, TemplateIDs.Device)
                        {
                            {DeviceFieldIDs.Default, "1"}
                        }
                    },
                    new DbItem("Layouts", ItemIDs.Layouts, TemplateIDs.Node)
                    {
                        new DbItem("Default", layoutId, TemplateIDs.Layout)
                    }
                }
            };

            // add layout in db
            _db.Add(layoutItem);

            // mock layout field
            var templateLayout = $@" <r xmlns:xsd=""http://www.w3.org/2001/XMLSchema""><d id=""{deviceId}"" l=""{layoutId}"" /></r>";

            var renderingItemId = new ID();
            var renderingUniqueItemId = new ID();

            var itemDelta = $@" <r xmlns:p=""p"" xmlns:s=""s"" p:p=""1""><d id=""{deviceId}""><r uid=""{renderingUniqueItemId}"" s:id=""{renderingItemId}"" s:ph=""Main"" /></d></r>";

            var layout = XmlDeltas.ApplyDelta(templateLayout, itemDelta);

            return layout;
        }
    }
}
