using BG.Feature.PageContent.Services;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.Mvc.Presentation;
using System;
using System.Linq;
using Xunit;

namespace BG.Feature.PageContent.Tests.ServicesTests
{
    public class BoardOfDirectorsServiceTests : IDisposable
    {
        private readonly Db _db;

        // Will run before each test
        public BoardOfDirectorsServiceTests()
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
        public void GetBoardOfDirectorsItems_Default_ReturnsItemsFromMultilist()
        {
            // Arrange
            const string nameItem1 = "Test Item";
            const string nameItem2 = "Test Item2";

            var dbItem = new DbItem(nameItem1, ID.NewID);
            var dbItem2 = new DbItem(nameItem2, ID.NewID);

            _db.Add(dbItem);
            _db.Add(dbItem2);

            var items = $"{dbItem.ID}|{dbItem2.ID}";

            var dbMultiListField = new DbField(Templates.BoardOfDirectors.Fields.BoardOfDirectorsSelectItems)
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

            var boardOfDirectorsService = new BoardOfDirectorsService();

            using (RenderingContext.EnterContext(new Rendering() { Item = dataSourceItem }))
            {
                // Act
                var result = boardOfDirectorsService.GetBoardOfDirectorsItems().ToList();

                // Assert
                Assert.NotNull(result);
                Assert.Equal(result.FirstOrDefault()?.DisplayName, nameItem1);
                Assert.Equal(result.LastOrDefault()?.DisplayName, nameItem2);
            }
        }

        [Fact]
        public void GetBoardOfDirectorsItems_Default_ReturnsNullFromMultilist()
        {
            var boardOfDirectorsService = new BoardOfDirectorsService();

            // Act
            var result = boardOfDirectorsService.GetBoardOfDirectorsItems();

            // Assert
            Assert.Empty(result);
        }
    }
}
