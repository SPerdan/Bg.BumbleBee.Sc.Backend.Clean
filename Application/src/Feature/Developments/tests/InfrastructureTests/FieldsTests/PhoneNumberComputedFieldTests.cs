using BG.Feature.Developments.Infrastructure.Fields;
using Sitecore.Collections;
using Sitecore.ContentSearch;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using Xunit;

namespace BG.Feature.Developments.Tests.InfrastructureTests.FieldsTests
{
    public class PhoneNumberComputedFieldTests : IDisposable
    {
        private readonly Db _db;
        private const string ExpectedValue = "1234567";

        public PhoneNumberComputedFieldTests()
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
        public void PhoneNumberComputedField_NoIndexableItem_ReturnsNull()
        {
            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var phoneNumberComputedField = new PhoneNumberComputedField();

                var result = phoneNumberComputedField.ComputeFieldValue(null);

                Assert.Null(result);
            }
        }

        [Fact]
        public void PhoneNumberComputedField_DevelopmentItem_ReturnsValue()
        {
            var dbDevelopmentItem = new DbItem("Development Page", ID.NewID, Templates.Pages.DevelopmentPage.ID)
            {
                new DbField("PhoneNumber", Templates.CallTracking.Fields.PhoneNumber)
                {
                    Value = ExpectedValue
                }
            };
            _db.Add(dbDevelopmentItem);
            var developmentPage = _db.GetItem(dbDevelopmentItem.ID);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var phoneNumberComputedField = new PhoneNumberComputedField();

                var result = phoneNumberComputedField.ComputeFieldValue(new SitecoreIndexableItem(developmentPage));

                Assert.NotNull(result);
                Assert.Equal(ExpectedValue, (string)result);
            }
        }

        [Fact]
        public void PhoneNumberComputedField_PhaseItem_ReturnsValue()
        {
            var phasePageId = ID.NewID;
            var dbDevelopmentItem = new DbItem("Development Page", ID.NewID, Templates.Pages.DevelopmentPage.ID)
            {
                new DbField("PhoneNumber", Templates.CallTracking.Fields.PhoneNumber)
                {
                    Value = ExpectedValue
                },
                new DbItem("Phase Page", phasePageId, Templates.Pages.PhasePage.ID)
            };
            _db.Add(dbDevelopmentItem);
            var phasePage = _db.GetItem(phasePageId);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var phoneNumberComputedField = new PhoneNumberComputedField();

                var result = phoneNumberComputedField.ComputeFieldValue(new SitecoreIndexableItem(phasePage));

                Assert.NotNull(result);
                Assert.Equal(ExpectedValue, (string)result);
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
