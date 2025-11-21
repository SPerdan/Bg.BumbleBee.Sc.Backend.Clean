using BG.Feature.Developments.Infrastructure.Fields;
using BG.Feature.Developments.Tests.Helpers;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using Xunit;

namespace BG.Feature.Developments.Tests.InfrastructureTests.FieldsTests
{
    public class PropertyPriceComputedFieldTests : IDisposable
    {
        Db db { get; }
        private const string NoOfBedrooms = "3";
        private const string Price = "400000";

        public PropertyPriceComputedFieldTests()
        {
            db = new Db();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                db?.Dispose();
            }
        }

        [Fact]
        public void PropertyPriceComputedField_NoDevelopmentItem_ReturnsNull()
        {
            var dbFakePropertyItem = new DbItem("Fake Property", ID.NewID);
            db.Add(dbFakePropertyItem);

            var fakePropertyItem = db.GetItem(dbFakePropertyItem.ID);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var propertyPriceComputedField = new PropertyPriceComputedField();

                var result = propertyPriceComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(fakePropertyItem));

                Assert.Null(result);
            }
        }

        [Fact]
        public void PropertyPriceComputedField_Default_ReturnsValue()
        {
            var fakePropertyItem = ComputedIndexFieldHelper.SetDynamicsPropertyItem(db, NoOfBedrooms, Price);

            var expectedResult = double.Parse(Price);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var propertyPriceComputedField = new PropertyPriceComputedField();

                var result = propertyPriceComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(fakePropertyItem));

                Assert.NotNull(result);
                Assert.Equal(expectedResult, (double)result);
            }
        }

        [Fact]
        public void PropertyPriceComputedField_NoBedroomsNumber_ReturnsNull()
        {
            var fakePropertyItem = ComputedIndexFieldHelper.SetDynamicsPropertyItem(db, NoOfBedrooms, string.Empty);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var propertyPriceComputedField = new PropertyPriceComputedField();

                var result = propertyPriceComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(fakePropertyItem));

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
