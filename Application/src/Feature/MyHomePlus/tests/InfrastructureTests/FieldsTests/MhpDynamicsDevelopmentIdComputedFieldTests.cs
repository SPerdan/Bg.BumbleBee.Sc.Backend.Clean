using BG.Feature.MyHomePlus.Infrastructure.Fields;
using BG.Feature.MyHomePlus.Repositories;
using NSubstitute;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using Xunit;

namespace BG.Feature.MyHomePlus.Tests.InfrastructureTests.FieldsTests
{
    public class MhpDynamicsDevelopmentIdComputedFieldTests : IDisposable
    {
        private readonly Db _db;
        private readonly IMhpRepository _mhpRepository;

        public MhpDynamicsDevelopmentIdComputedFieldTests()
        {
            _db = new Db();
            _mhpRepository = Substitute.For<IMhpRepository>();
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
                _db?.Dispose();
            }
        }

        [Fact]
        public void MhpDynamicsDevelopmentIdComputedField_NoDevelopmentItem_ReturnsNull()
        {
            var dbFakeDevItem = new DbItem("Fake Development", ID.NewID);
            _db.Add(dbFakeDevItem);

            var fakeDevItem = _db.GetItem(dbFakeDevItem.ID);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var mhpDynamicsDevIdComputedField = new MhpDynamicsDevelopmentIdComputedField();
                var result =
                    mhpDynamicsDevIdComputedField.ComputeFieldValue(
                        new Sitecore.ContentSearch.SitecoreIndexableItem(fakeDevItem));

                Assert.Null(result);
            }
        }

        [Fact]
        public void MhpDynamicsDevelopmentIdComputedField_Default_ReturnsValue()
        {
            var relatedDevItem = SetRelatedDevelopmentItem();
            var developmentItem = SetDevelopmentItem(relatedDevItem.ID);

            _mhpRepository.GetDropLinkItem(Arg.Any<Item>(), Arg.Any<ID>()).Returns(relatedDevItem);

            var expectedResult = relatedDevItem.Fields[Foundation.BaseTemplates.Templates.DynamicsData.Development.Fields.DevelopmentID].Value.ToLower();

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var mhpDynamicsDevIdComputedField = new MhpDynamicsDevelopmentIdComputedField();
                var result =
                    mhpDynamicsDevIdComputedField.ComputeFieldValue(
                        new Sitecore.ContentSearch.SitecoreIndexableItem(developmentItem));

                Assert.NotNull(result);
                Assert.Equal(expectedResult, result.ToString().ToLower());
            }
        }

        public Item SetRelatedDevelopmentItem()
        {
            var relatedDevId = ID.NewID;

            var dbRelatedDevItem = new DbItem("RelatedDevelopment", relatedDevId, Foundation.BaseTemplates.Templates.DynamicsData.Development.ID)
            {
                new DbField(Foundation.BaseTemplates.Templates.DynamicsData.Development.Fields.DevelopmentID)
                {
                    Value = ID.NewID.ToString().Replace("{", string.Empty).Replace("}", string.Empty)
                }
            };

            _db.Add(dbRelatedDevItem);
            return _db.GetItem(relatedDevId);
        }

        private  Item SetDevelopmentItem(ID relatedDevId)
        {
            var dbDevelopmentItem = new DbItem("Development", ID.NewID, Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentPage)
            {
                new DbField("Related Dev", Foundation.BaseTemplates.Templates.MyHomePlusDevelopmentPage.Fields.DynamicsDevelopmentFieldId)
                {
                    Value = relatedDevId.ToString()
                }
            };

            _db.Add(dbDevelopmentItem);

            return _db.GetItem(dbDevelopmentItem.ID);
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
