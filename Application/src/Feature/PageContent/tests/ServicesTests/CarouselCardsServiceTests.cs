using BG.Feature.PageContent.Models;
using BG.Feature.PageContent.Services;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;
using System.Linq;
using Sitecore.Data.Items;
using Xunit;

namespace BG.Feature.PageContent.Tests.ServicesTests
{
    public class CarouselCardsServiceTests : IDisposable
    {
        private readonly Db _db;

        // Will run before each test
        public CarouselCardsServiceTests()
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
        public void PopulateCarouselCards_Default_ReturnsItems()
        {
            // Arrange & Create test items
            var dbItem = new DbItem("Item", ID.NewID);
            var dbItem2 = new DbItem("Item2", ID.NewID);

            _db.Add(dbItem);
            _db.Add(dbItem2);

            var items = $"{dbItem.ID}|{dbItem2.ID}";

            var dbMultiListField = new DbField(Templates.CarouselCardsContainer.Fields.CarouselCards)
            {
                Value = items,
                Type = "MultilistField"
            };

            var dbDataSourceItem = new DbItem("Item", ID.NewID)
            {
                dbMultiListField
            };

            _db.Add(dbDataSourceItem);

            var dataSourceItem = _db.GetItem(dbDataSourceItem.ID);

            var item = _db.GetItem(dbItem.ID);
            var item2 = _db.GetItem(dbItem2.ID);

            var model = new CarouselCards
            {
                SelectedCards = new List<Item> { item, item2 }
            };

            var carouselCardsService = new CarouselCardsService();

            using (RenderingContext.EnterContext(new Rendering() { Item = dataSourceItem }))
            {
                // Act
                var result = carouselCardsService.PopulateCarouselCards();

                // Assert - Compare first items as in this case we have Lists
                Assert.Equal(model.SelectedCards.FirstOrDefault(), result.SelectedCards.FirstOrDefault());
            }
        }

        [Fact]
        public void PopulateCarouselCards_Default_ReturnsNull()
        {
            var carouselCardsService = new CarouselCardsService();

            // Act
            var result = carouselCardsService.PopulateCarouselCards();

            // Assert
            Assert.Null(result);
        }
    }
}
