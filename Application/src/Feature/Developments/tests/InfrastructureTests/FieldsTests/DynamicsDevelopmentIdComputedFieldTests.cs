using BG.Feature.Developments.Infrastructure.Fields;
using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Tests.Helpers;
using NSubstitute;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using Xunit;

namespace BG.Feature.Developments.Tests.InfrastructureTests.FieldsTests
{
    public class DynamicsDevelopmentIdComputedFieldTests : IDisposable
    {
        private readonly Db _db;

        private readonly IDevelopmentsRepository _developmentsRepository;

        public DynamicsDevelopmentIdComputedFieldTests()
        {
            _db = new Db();
            _developmentsRepository = Substitute.For<IDevelopmentsRepository>();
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
        public void DynamicsDevelopmentIdComputedField_NoDevelopmentItem_ReturnsNull()
        {
            var dbFakeDevItem = new DbItem("Fake Development", ID.NewID);
            _db.Add(dbFakeDevItem);

            var fakeDevItem = _db.GetItem(dbFakeDevItem.ID);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var dynamicsDevelopmentIdComputedField = new DynamicsDevelopmentIdComputedField();

                var result = dynamicsDevelopmentIdComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(fakeDevItem));

                Assert.Null(result);
            }
        }

        [Fact]
        public void DynamicsDevelopmentIdComputedField_Default_ReturnsValue()
        {
            var relatedDevItem = ComputedIndexFieldHelper.SetRelatedDevelopmentItem(_db);
            var developmentItem = ComputedIndexFieldHelper.SetDevelopmentItem(_db, relatedDevItem.ID);

            _developmentsRepository.GetDropLinkItem(Arg.Any<Item>(), Arg.Any<ID>()).Returns(relatedDevItem);

            var expectedResult = relatedDevItem.Fields[Templates.DynamicsData.Development.Fields.DevelopmentID].Value.ToLower();

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var dynamicsDevelopmentIdComputedField = new DynamicsDevelopmentIdComputedField();

                var result = dynamicsDevelopmentIdComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(developmentItem));

                Assert.NotNull(result);
                Assert.Equal(expectedResult, result.ToString().ToLower());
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
