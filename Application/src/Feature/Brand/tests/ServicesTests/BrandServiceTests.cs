using BG.Feature.Brand.Services;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.Mvc.Presentation;
using System;
using Xunit;

namespace BG.Feature.Brand.Tests.ServicesTests
{
    public class BrandServiceTests : IDisposable
    {
        private readonly Db _db;

        // Will run before each test
        public BrandServiceTests()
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
        public void GetMultiListItems_Default_ReturnsItem()
        {
            // Arrange
            var dbLinkedItem = new DbItem("dbItem", ID.NewID);
            var dbMultiListField = new DbField(Templates.BrandsList.Fields.Brands)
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

            var brandService = new BrandService();

            using (RenderingContext.EnterContext(new Rendering() { Item = dataSourceItem }))
            {
                // Act
                var result = brandService.GetBrands();

                // Assert
                Assert.Single(result);
            }

        }

        [Fact]
        public void GetMultiListItems_Default_ReturnsEmpty()
        {
            // Arrange
            var brandService = new BrandService();

            // Act
            var result = brandService.GetBrands();

            // Assert
            Assert.Empty(result);
        }
    }
}
