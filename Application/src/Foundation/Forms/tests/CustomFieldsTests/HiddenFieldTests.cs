using BG.Foundation.Forms.CustomFields;
using Sitecore.Data;
using Sitecore.FakeDb;
using System;
using Xunit;

namespace BG.Foundation.Forms.Tests.CustomFieldsTests
{
    public class HiddenFieldTests : HiddenField, IDisposable
    {
        private readonly Db _db;

        public HiddenFieldTests()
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
        public void InitItemProperties_Default_NoValue()
        {
            const string testValue = "test value";
            var dbItem = new DbItem("Item", ID.NewID)
            {
                new DbField("Default Value")
                {
                    Value = testValue
                }
            };

            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            InitItemProperties(item);

            Assert.NotNull(base.Value);
            Assert.Equal(testValue, base.Value);
        }

        [Fact]
        public void UpdateItemFields_Default_NoValue()
        {
            const string expectedValue = "new value";
            const string testValue = "test value";
            var dbItem = new DbItem("Item", ID.NewID)
            {
                new DbField("Default Value")
                {
                    Value = testValue
                },
                new DbField("Title")
                {
                    Value = "Item title"
                },
                new DbField("Label Css Class")
                {
                    Value = "css-class"
                }
            };

            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            using (new Sitecore.SecurityModel.SecurityDisabler())
            {
                item.Editing.BeginEdit();

                InitItemProperties(item);
                base.Value = expectedValue;
                UpdateItemFields(item);

                item.Editing.EndEdit();

                var result = item.Fields["Default Value"].Value;
                Assert.NotNull(result);
                Assert.Equal(expectedValue, result);
            }
        }

        [Fact]
        public void InitializeValue_Default_NoValue()
        {
            const string expectedValue = "test value";

            InitializeValue(expectedValue);

            Assert.NotNull(base.Value);
            Assert.Equal(expectedValue, base.Value);
        }
    }
}
