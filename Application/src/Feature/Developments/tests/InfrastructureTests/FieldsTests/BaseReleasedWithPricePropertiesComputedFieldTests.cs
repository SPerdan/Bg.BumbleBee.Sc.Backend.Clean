using BG.Feature.Developments.Infrastructure.Fields;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Services;
using BG.Feature.Developments.Tests.Helpers;
using NSubstitute;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Linq;
using System.Web.Mvc;
using Xunit;

namespace BG.Feature.Developments.Tests.InfrastructureTests.FieldsTests
{
    public class BaseReleasedWithPricePropertiesComputedFieldTests : IDisposable
    {
        Db _db { get; }

        private readonly IPropertiesSearchService _propertiesSearchService;
        private readonly IDevelopmentsRepository _developmentsRepository;

        private const double MaxPrice = 60000;
        private const double MinPrice = 30000;
        private const int NoOfBedrooms = 2;
        private const string PropertyType = "Flat";
        private const string EstimatedCompletedStatus = "Completed";

        public BaseReleasedWithPricePropertiesComputedFieldTests()
        {
            _db = new Db();
            _propertiesSearchService = Substitute.For<IPropertiesSearchService>();
            _developmentsRepository = Substitute.For<IDevelopmentsRepository>();

            var dependencyResolver = Substitute.For<IDependencyResolver>();
            dependencyResolver.GetService<IPropertiesSearchService>().Returns(_propertiesSearchService);
            DependencyResolver.SetResolver(dependencyResolver);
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
        public void ComputeFieldValue_NoDevelopmentItem_ReturnsNull()
        {
            var dbFakeDevItem = new DbItem("Fake Development", ID.NewID);
            _db.Add(dbFakeDevItem);

            var fakeDevItem = _db.GetItem(dbFakeDevItem.ID);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var baseComputedField = new BaseReleasedWithPricePropertiesComputedField();

                var result = baseComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(fakeDevItem));

                Assert.Null(result);
            }
        }

        [Fact]
        public void ComputeFieldValue_NoDevelopmentTemplateItem_ReturnsNull()
        {
            var dbFakeDevItem = new DbItem("Fake Development", ID.NewID, Templates.Pages.PhasePage.ID);
            _db.Add(dbFakeDevItem);

            var fakeDevItem = _db.GetItem(dbFakeDevItem.ID);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var baseComputedField = new BaseReleasedWithPricePropertiesComputedField();

                var result = baseComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(fakeDevItem));

                Assert.Null(result);
            }
        }

        [Fact]
        public void ComputeFieldValue_NoRelatedDevId_ReturnsNull()
        {
            var dbFakeDevItem = new DbItem("Fake Development", ID.NewID, Templates.Pages.DevelopmentPage.ID);
            _db.Add(dbFakeDevItem);

            var fakeDevItem = _db.GetItem(dbFakeDevItem.ID);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var baseComputedField = new BaseReleasedWithPricePropertiesComputedField();

                var result = baseComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(fakeDevItem));

                Assert.Null(result);
            }
        }

        [Fact]
        public void ComputeFieldValue_Default_ReturnsValue()
        {
            var relatedDevItem = ComputedIndexFieldHelper.SetRelatedDevelopmentItem(_db);
            var developmentItem = ComputedIndexFieldHelper.SetDevelopmentItem(_db, relatedDevItem.ID);

            var propertiesQuery = new PropertiesQuery
            {
                DevelopmentId = developmentItem.ID.ToShortID().ToString()
            };

            _developmentsRepository.GetDropLinkItem(Arg.Any<Item>(), Arg.Any<ID>()).Returns(relatedDevItem);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var baseComputedField = new BaseReleasedWithPricePropertiesComputedField();
                Context.Item = developmentItem;
                var propertyItems = ComputedIndexFieldHelper.SetPropertyResults(MinPrice, MaxPrice, NoOfBedrooms, PropertyType, EstimatedCompletedStatus).ToList();
                _propertiesSearchService.SearchProperties(propertiesQuery).ReturnsForAnyArgs(propertyItems);

                var result = baseComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(developmentItem));

                Assert.NotNull(result);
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
