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
    public class DateComputedFieldTests : IDisposable
    {
        private readonly Db _db;

        public DateComputedFieldTests()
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
        public void DateComputedField_DefaultDate_ReturnsValue()
        {
            var dbItem = new DbItem("Item", ID.NewID)
            {
                new DbField("Date", Templates.PageTemplate.Fields.Date)
                {
                    Value = ""
                }
            };
            _db.Add(dbItem);

            var item = _db.GetItem(dbItem.ID);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var dateComputedField = new DateComputedField();
                var result = dateComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(item));

                Assert.NotNull(result);
                Assert.Equal(DateUtil.ToServerTime(item.Statistics.Updated), (DateTime)result);
            }
        }

        [Fact]
        public void DateComputedField_ActualDate_ReturnsValue()
        {
            var dbItem = new DbItem("Item", ID.NewID)
            {
                new DbField("Date", Templates.PageTemplate.Fields.Date)
                {
                    Value = "20200324T220000Z"
                }
            };
            _db.Add(dbItem);

            var item = _db.GetItem(dbItem.ID);
            var itemDate = Sitecore.DateUtil.IsoDateToDateTime(item.Fields[Templates.PageTemplate.Fields.Date].Value);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var dateComputedField = new DateComputedField();
                var result = dateComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(item));

                Assert.NotNull(result);
                Assert.Equal(DateUtil.ToServerTime(itemDate), (DateTime)result);
            }
        }

        [Fact]
        public void DateComputedField_NoIndexableItem_ReturnsValue()
        {
            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var dateComputedField = new DateComputedField();
                var result = dateComputedField.ComputeFieldValue(null);

                Assert.Null(result);
            }
        }

        private static FakeSiteContext SetFakeContext()
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary
            {
                ["database"] = "master"
            });
        }
    }
}
