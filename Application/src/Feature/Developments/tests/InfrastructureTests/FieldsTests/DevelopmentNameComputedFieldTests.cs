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
    public class DevelopmentNameComputedFieldTests : IDisposable
    {
        private readonly Db _db;

        public DevelopmentNameComputedFieldTests()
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
        public void DevelopmentNameComputedField_NoIndexableItem_ReturnsNull()
        {
            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var developmentNameComputedField = new DevelopmentNameComputedField();
                var result = developmentNameComputedField.ComputeFieldValue(null);

                Assert.Null(result);
            }
        }

        [Fact]
        public void DevelopmentNameComputedField_Default_ReturnsValue()
        {
            const string expectedValue = "my development page";
            var phasePageId = ID.NewID;
            var dbDevelopmentItem = new DbItem("Development Page", ID.NewID)
            {
                new DbField("Page Title", Templates.Pages.DevelopmentPage.Fields.PageTitle)
                {
                    Value = expectedValue
                },
                new DbItem("Phase Page", phasePageId, Templates.Pages.PhasePage.ID)
            };
            _db.Add(dbDevelopmentItem);

            var phasePageItem = _db.GetItem(phasePageId);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var developmentNameComputedField = new DevelopmentNameComputedField();
                var result = developmentNameComputedField.ComputeFieldValue(new SitecoreIndexableItem(phasePageItem));

                Assert.NotNull(result);
                Assert.Equal(expectedValue, (string)result);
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
