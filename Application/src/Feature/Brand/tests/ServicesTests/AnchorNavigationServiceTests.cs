using BG.Feature.Brand.Models;
using BG.Feature.Brand.Services;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BG.Feature.Brand.Tests.ServicesTests
{
    public class AnchorNavigationServiceTests : IDisposable
    {

        private readonly Db _db;

        // Will run before each test
        public AnchorNavigationServiceTests()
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
        public void MapSitecoreItems_Default_ReturnsModel()
        {
            // Arrange
            // setup substitutes
            var anchorNavigationService = new AnchorNavigationService();

            const string nameItem1 = "Test Item";
            const string nameItem2 = "Test Item2";

            var dbItem1 = new DbItem(nameItem1, ID.NewID);
            var dbItem2 = new DbItem(nameItem2, ID.NewID);

            _db.Add(dbItem1);
            _db.Add(dbItem2);

            var brands = $"{dbItem1.ID}|{dbItem2.ID}";

            var dbMultiListField = new DbField(Templates.AnchorNavigation.Fields.Brands)
            {
                Value = brands,
                Type = "MultilistField"
            };

            var dbDataSourceItem = new DbItem("Item", ID.NewID)
            {
                dbMultiListField
            };

            _db.Add(dbDataSourceItem);

            var dataSourceItem = _db.GetItem(dbDataSourceItem.ID);

            var item1 = _db.GetItem(dbItem1.ID);
            var item2 = _db.GetItem(dbItem2.ID);

            var sourceItems = new List<Item> { item1, item2 };

            var model = new AnchorNavigation()
            {
                Brands = sourceItems,
                AnchorNavigationBrand = dataSourceItem
            };

            using (RenderingContext.EnterContext(new Rendering() { Item = dataSourceItem }))
            {
                // Act
                var result = anchorNavigationService.MapSitecoreItems();

                //Assert
                Assert.Equal(result.Brands.FirstOrDefault()?.ID, model.Brands.FirstOrDefault()?.ID); 
                Assert.Equal(result.AnchorNavigationBrand.ID, model.AnchorNavigationBrand.ID);
            }

        }

        [Fact]
        public void MapSitecoreItems_Default_ReturnsEmpty()
        {
            // Arrange
            // setup substitutes
            var anchorNavigationService = new AnchorNavigationService();

            using (RenderingContext.EnterContext(new Rendering() {Item = null}))
            {
                // Act
                var result = anchorNavigationService.MapSitecoreItems();

                //Assert
                Assert.Empty(result.Brands);
                Assert.Null(result.AnchorNavigationBrand);
            }
        }
    }
}
