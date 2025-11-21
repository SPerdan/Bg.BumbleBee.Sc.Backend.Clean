using BG.Feature.Developments.Infrastructure.Fields;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Services;
using BG.Feature.Developments.Tests.Helpers;
using NSubstitute;
using Sitecore;
using Sitecore.Collections;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Xunit;

namespace BG.Feature.Developments.Tests.InfrastructureTests.FieldsTests
{
    public class DevelopmentMaxPriceComputedFieldTests : IDisposable
    {
        Db db { get; }

        private readonly IPropertiesSearchService _propertiesSearchService;

        private const double MaxPrice = 60000;
        private const double MinPrice = 30000;
        private const int NoOfBedrooms = 2;
        private const string PropertyType = "Flat";
        private const string EstimatedCompletedStatus = "Completed";

        public DevelopmentMaxPriceComputedFieldTests()
        {
            db = new Db();
            _propertiesSearchService = Substitute.For<IPropertiesSearchService>();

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
            if (disposing && db != null)
            {
                db.Dispose();
            }
        }

        [Fact]
        public void DevelopmentMaxPriceComputedField_Default_ReturnsValue()
        {
            var relatedDevItem = ComputedIndexFieldHelper.SetRelatedDevelopmentItem(db);
            var developmentItem = ComputedIndexFieldHelper.SetDevelopmentItem(db, relatedDevItem.ID);

            var propertiesQuery = new PropertiesQuery
            {
                DevelopmentId = developmentItem.ID.ToShortID().ToString()
            };

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = developmentItem;
                var devMaxPriceComputedField = new DevelopmentMaxPriceComputedField();

                var propertyItems = ComputedIndexFieldHelper.SetPropertyResults(MinPrice, MaxPrice, NoOfBedrooms, PropertyType, EstimatedCompletedStatus);
                _propertiesSearchService.SearchProperties(propertiesQuery).ReturnsForAnyArgs(propertyItems);

                var result = devMaxPriceComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(developmentItem));

                Assert.NotNull(result);
                Assert.Equal(MaxPrice, result);
            }
        }

        [Fact]
        public void DevelopmentMaxPriceComputedField_NoProperties_ReturnsNull()
        {
            var relatedDevItem = ComputedIndexFieldHelper.SetRelatedDevelopmentItem(db);
            var developmentItem = ComputedIndexFieldHelper.SetDevelopmentItem(db, relatedDevItem.ID);

            var propertiesQuery = new PropertiesQuery
            {
                DevelopmentId = developmentItem.ID.ToShortID().ToString()
            };

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = developmentItem;
                var devMaxPriceComputedField = new DevelopmentMaxPriceComputedField();

                _propertiesSearchService.SearchProperties(propertiesQuery).ReturnsForAnyArgs(new List<PropertyItem>());

                var result = devMaxPriceComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(developmentItem));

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
