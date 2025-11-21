using BG.Feature.PageContent.Models;
using BG.Feature.PageContent.Services;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;
using Xunit;

namespace BG.Feature.PageContent.Tests.ServicesTests
{
    public class AccordionServiceTests : IDisposable
    {
        private readonly Db _db;

        // Will run before each test
        public AccordionServiceTests()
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
            // clean up code
            if (!disposing || _db == null)
            {
                return;
            }
            _db.Dispose();
        }

        [Fact]
        public void GetAccordionContent_Default_ReturnsItems()
        {
            // Arrange
            // Create test items

            var dbLinkedItem = new DbItem("dbItem", ID.NewID);
            var dbMultiListField = new DbField(Templates.Accordion.Fields.Tabs)
            {
                Value = dbLinkedItem.ID.ToString(),
                Type = "MultilistField"
            };

            var dbDataSourceItem = new DbItem("Item", ID.NewID)
            {
                dbMultiListField
            };

            _db.Add(dbLinkedItem);
            _db.Add(dbDataSourceItem);

            var dataSourceItem = _db.GetItem(dbDataSourceItem.ID);

            var accordionService = new AccordionService();

            using (RenderingContext.EnterContext(new Rendering() { Item = dataSourceItem }))
            {
                // Act
                var result = accordionService.GetAccordionContent();

                // Assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetAccordionContent_Default_ReturnsEmptyModel()
        {
            //arrange
            var accordionModel = new AccordionModel();
            accordionModel.IsFirstTabActive = false;
            accordionModel.Tabs = new List<Item>();

            // setup substitutes

            var dbDataSourceItem = new DbItem("Item", ID.NewID);
            _db.Add(dbDataSourceItem);

            var dataSourceItem = _db.GetItem(dbDataSourceItem.ID);

            var accordionService = new AccordionService();

            using (RenderingContext.EnterContext(new Rendering() { Item = dataSourceItem }))
            {
                // Act
                var result = accordionService.GetAccordionContent();

                // Assert
                Assert.Equal(result.Tabs, accordionModel.Tabs);
                Assert.Equal(result.IsFirstTabActive, accordionModel.IsFirstTabActive);
            }
        }
    }
}
