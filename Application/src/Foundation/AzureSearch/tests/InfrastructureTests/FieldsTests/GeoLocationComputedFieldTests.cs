using BG.Foundation.AzureSearch.Infrastructure.Fields;
using BG.Foundation.AzureSearch.Models.GeoLocation;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.Globalization;
using Xunit;

namespace BG.Foundation.AzureSearch.Tests.InfrastructureTests.FieldsTests
{
    public class GeoLocationComputedFieldTests : IDisposable
    {
        private readonly Db _db;

        public GeoLocationComputedFieldTests()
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
        public void GeoLocationComputedField_NoIndexableItem_ReturnsNull()
        {
            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var geoLocationComputedField = new GeoLocationComputedField();
                var result = geoLocationComputedField.ComputeFieldValue(null);

                Assert.Null(result);
            }
        }

        [Fact]
        public void GeoLocationComputedField_NoCoordinates_ReturnsNull()
        {
            var dbDevelopmentItem = new DbItem("Development", ID.NewID, Templates.DevelopmentsPage.ID);
            _db.Add(dbDevelopmentItem);

            var developmentItem = _db.GetItem(dbDevelopmentItem.ID);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var geoLocationComputedField = new GeoLocationComputedField();
                var result = geoLocationComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(developmentItem));

                Assert.Null(result);
            }
        }

        [Fact]
        public void GeoLocationComputedField_IncorrectCoordinates_ReturnsNull()
        {
            var dbDevelopmentItem = new DbItem("Development", ID.NewID, Templates.DevelopmentsPage.ID)
            {
                new DbField("Latitude", Templates.DevelopmentsPage.Fields.Latitude)
                {
                    Value = "abc"
                },
                new DbField("Longitude", Templates.DevelopmentsPage.Fields.Longitude)
                {
                    Value = "xyz"
                }
            };
            _db.Add(dbDevelopmentItem);

            var developmentItem = _db.GetItem(dbDevelopmentItem.ID);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var geoLocationComputedField = new GeoLocationComputedField();
                var result = geoLocationComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(developmentItem));

                Assert.Null(result);
            }
        }

        [Fact]
        public void GeoLocationComputedField_Default_ReturnsValue()
        {
            const double latitude = 51.483873;
            const double longitude = -0.163676;

            var expectedResult = new List<double> { longitude, latitude };

            var dbDevelopmentItem = new DbItem("Development", ID.NewID, Templates.DevelopmentsPage.ID)
            {
                new DbField("Latitude", Templates.DevelopmentsPage.Fields.Latitude)
                {
                    Value = latitude.ToString(CultureInfo.InvariantCulture)
                },
                new DbField("Longitude", Templates.DevelopmentsPage.Fields.Longitude)
                {
                    Value = longitude.ToString(CultureInfo.InvariantCulture)
                }
            };
            _db.Add(dbDevelopmentItem);

            var developmentItem = _db.GetItem(dbDevelopmentItem.ID);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var geoLocationComputedField = new GeoLocationComputedField();
                var result = geoLocationComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(developmentItem));

                var resultModel = (GeoLocationModel)result;

                Assert.NotNull(result);
                Assert.Equal(expectedResult, resultModel.Coordinates);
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
