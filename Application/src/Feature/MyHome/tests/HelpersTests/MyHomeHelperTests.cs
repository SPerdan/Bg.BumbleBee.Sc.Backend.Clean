using BG.Feature.MyHome.Helpers;
using Sitecore.Data;
using Sitecore.FakeDb;
using System;
using Xunit;

namespace BG.Feature.MyHome.Tests.HelpersTests
{
    public class MyHomeHelperTests : IDisposable
    {
        private readonly Db _db;

        public MyHomeHelperTests()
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
            if (!disposing || _db == null)
            {
                return;
            }
            _db.Dispose();
        }

        [Fact]
        public void GetSearchFilterPriceText_Default_NotNull()
        {
            // Arrange
            // Create test items
            const string testPriceValue = "100";
            const string testPriceText = "up to 100";
            var dbItem = new DbItem("Price", ID.NewID)
            {
                new DbItem("upto", ID.NewID)
                {
                    new DbField("Text",
                        Foundation.BaseTemplates.Templates.SettingItemMultipleValues.Fields.SettingValue)
                    {
                        Value = testPriceValue
                    },
                    new DbField("Text", Foundation.BaseTemplates.Templates.SettingItemMultipleValues.Fields.SettingText)
                    {
                        Value = testPriceText
                    }
                }
            };

            _db.Add(dbItem);

            var item = _db.GetItem(dbItem.ID);

            // Act
            var result = MyHomeHelper.GetSearchFilterPriceText(testPriceValue);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(result,testPriceText);
        }

        [Fact]
        public void GetSearchFilterPriceText_NoFilterItems_StringEmpty()
        {
            // Arrange
            // Create test items
            var dbItem = new DbItem("Price", ID.NewID);

            _db.Add(dbItem);

            var item = _db.GetItem(dbItem.ID);

            // Act
            var result = MyHomeHelper.GetSearchFilterPriceText("100");

            // Assert
            Assert.NotNull(result);
            Assert.Equal(result, string.Empty);
        }
    }
}
