using BG.Feature.Developments.Infrastructure.Fields;
using BG.Feature.Developments.Repositories;
using NSubstitute;
using Sitecore.Collections;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.Utilities;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using Xunit;

namespace BG.Feature.Developments.Tests.InfrastructureTests.FieldsTests
{
    public class DynamicsPhaseIdComputedFieldTests : IDisposable
    {
        private readonly Db _db;

        public DynamicsPhaseIdComputedFieldTests()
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
        public void DynamicsPhaseIdComputedField_NoIndexableItem_ReturnsNull()
        {
            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var dynamicsPhaseIdComputedField = new DynamicsPhaseIdComputedField();
                var result = dynamicsPhaseIdComputedField.ComputeFieldValue(null);

                Assert.Null(result);
            }
        }

        [Fact]
        public void DynamicsPhaseIdComputedField_Default_ReturnsValue()
        {
            var dynamicsPhaseId = IdHelper.NormalizeGuid(ID.NewID);
            var relatedPhaseId = ID.NewID;
            var dbRelatedPhaseItem = new DbItem("Related Phase", relatedPhaseId, Templates.DynamicsData.Phase.ID)
            {
                new DbField(Templates.DynamicsData.Phase.Fields.PhaseID)
                {
                    Value = dynamicsPhaseId
                }
            };
            var dbPhasePage = new DbItem("Phase Page", ID.NewID, Templates.Pages.PhasePage.ID)
            {
                new DbField("Related Phase Item", Templates.Pages.PhasePage.Fields.RelatedPhase)
                {
                    Value = relatedPhaseId.ToString()
                }
            };
            _db.Add(dbRelatedPhaseItem);
            _db.Add(dbPhasePage);

            var relatedPhaseItem = _db.GetItem(relatedPhaseId);
            var phasePage = _db.GetItem(dbPhasePage.ID);

            var developmentsRepository = Substitute.For<IDevelopmentsRepository>();
            developmentsRepository.GetDropLinkItem(Arg.Any<Item>(), Arg.Any<ID>()).Returns(relatedPhaseItem);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var dynamicsPhaseIdComputedField = new DynamicsPhaseIdComputedField();
                var result = dynamicsPhaseIdComputedField.ComputeFieldValue(new SitecoreIndexableItem(phasePage));

                Assert.NotNull(result);
                Assert.Equal(dynamicsPhaseId, (string)result);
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
