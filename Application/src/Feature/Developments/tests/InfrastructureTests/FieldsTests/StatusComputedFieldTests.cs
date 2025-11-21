using BG.Feature.Developments.Infrastructure.Fields;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Services;
using BG.Feature.Developments.Tests.Helpers;
using NSubstitute;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Xunit;

namespace BG.Feature.Developments.Tests.InfrastructureTests.FieldsTests
{
    public class StatusComputedFieldTests : IDisposable
    {
        Db _db { get; }

        private const double MaxPrice = 60000;
        private const double MinPrice = 30000;
        private const int NoOfBedrooms = 2;
        private const string PropertyType = "Flat";
        private const string EstimatedCompletedStatus = "Completed";

        private readonly IPropertiesSearchService _propertiesSearchService;

        public StatusComputedFieldTests()
        {
            _db = new Db();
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
            if (disposing)
            {
                _db?.Dispose();
            }
        }

        [Fact]
        public void StatusComputedField_NoDevelopmentItem_ReturnsNull()
        {
            var dbItem = new DbItem("Test", ID.NewID);
            _db.Add(dbItem);

            var item = _db.GetItem(dbItem.ID);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var statusComputedField = new StatusComputedField();
                var result = statusComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(item));

                Assert.Null(result);
            }
        }

        [Fact]
        public void StatusComputedField_StatusCompleted_ReturnsValue()
        {
            const string completedStatus = "Completed";
            var completedStatusItem = new DbItem("CompletedStatus")
            {
                new DbField("Value", Templates.Status.Fields.Value)
                {
                    Value = completedStatus
                }
            };
            var dbItem = new DbItem("Development", ID.NewID, Templates.Pages.DevelopmentPage.ID)
            {
                new DbField("Completed", Templates.Pages.DevelopmentPage.Fields.Completed)
                {
                    Value = "1"
                }
            };
            _db.Add(dbItem);
            _db.Add(completedStatusItem);

            var item = _db.GetItem(dbItem.ID);

            _db.Configuration.Settings[Constants.DevelopmentStatus.Completed] = "/sitecore/content/CompletedStatus";

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var statusComputedField = new StatusComputedField();
                var result = statusComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(item));

                Assert.NotNull(result);
                Assert.Equal(completedStatus, (string)result);
            }
        }

        [Fact]
        public void StatusComputedField_StatusReadyToMove_ReturnsValue()
        {
            const string readyToMoveStatus = "Ready to Move";
            var readyToMoveStatusItem = new DbItem("ReadyToMoveStatus")
            {
                new DbField("Value", Templates.Status.Fields.Value)
                {
                    Value = readyToMoveStatus
                }
            };
            _db.Add(readyToMoveStatusItem);

            _db.Configuration.Settings[Constants.DevelopmentStatus.ReadyToMove] = "/sitecore/content/ReadyToMoveStatus";

            var relatedDevItem = ComputedIndexFieldHelper.SetRelatedDevelopmentItem(_db);
            var developmentItem = ComputedIndexFieldHelper.SetDevelopmentItem(_db, relatedDevItem.ID);

            var propertiesQuery = new PropertiesQuery
            {
                DevelopmentId = developmentItem.ID.ToShortID().ToString()
            };

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var statusComputedField = new StatusComputedField();
                var propertyItems = ComputedIndexFieldHelper.SetPropertyResults(MinPrice, MaxPrice, NoOfBedrooms, PropertyType, EstimatedCompletedStatus);
                _propertiesSearchService.SearchProperties(propertiesQuery).ReturnsForAnyArgs(propertyItems);

                var result = statusComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(developmentItem));

                Assert.NotNull(result);
                Assert.Equal(readyToMoveStatus, (string)result);
            }
        }

        [Fact]
        public void StatusComputedField_StatusAvailable_ReturnsValue()
        {
            const string availableStatus = "Available";
            var readyToMoveStatusItem = new DbItem("Available")
            {
                new DbField("Value", Templates.Status.Fields.Value)
                {
                    Value = availableStatus
                }
            };
            _db.Add(readyToMoveStatusItem);

            _db.Configuration.Settings[Constants.DevelopmentStatus.Available] = "/sitecore/content/Available";

            var relatedDevItem = ComputedIndexFieldHelper.SetRelatedDevelopmentItem(_db);
            var developmentItem = ComputedIndexFieldHelper.SetDevelopmentItem(_db, relatedDevItem.ID);

            var propertiesQuery = new PropertiesQuery
            {
                DevelopmentId = developmentItem.ID.ToShortID().ToString()
            };

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var statusComputedField = new StatusComputedField();
                var propertyItems = ComputedIndexFieldHelper.SetPropertyResults(MinPrice, MaxPrice, NoOfBedrooms, PropertyType, string.Empty);
                _propertiesSearchService.SearchProperties(propertiesQuery).ReturnsForAnyArgs(propertyItems);

                var result = statusComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(developmentItem));

                Assert.NotNull(result);
                Assert.Equal(availableStatus, (string)result);
            }
        }

        [Fact]
        public void StatusComputedField_StatusForthcoming_ReturnsValue()
        {
            const string forthcomingStatus = "Forthcoming";
            var readyToMoveStatusItem = new DbItem("Forthcoming")
            {
                new DbField("Value", Templates.Status.Fields.Value)
                {
                    Value = forthcomingStatus
                }
            };
            _db.Add(readyToMoveStatusItem);

            _db.Configuration.Settings[Constants.DevelopmentStatus.Forthcoming] = "/sitecore/content/Forthcoming";

            var relatedDevItem = ComputedIndexFieldHelper.SetRelatedDevelopmentItem(_db);
            var developmentItem = ComputedIndexFieldHelper.SetDevelopmentItem(_db, relatedDevItem.ID);

            var propertiesQuery = new PropertiesQuery
            {
                DevelopmentId = developmentItem.ID.ToShortID().ToString()
            };

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var statusComputedField = new StatusComputedField();
                _propertiesSearchService.SearchProperties(propertiesQuery).ReturnsForAnyArgs(new List<PropertyItem>());

                var result = statusComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(developmentItem));

                Assert.NotNull(result);
                Assert.Equal(forthcomingStatus, (string)result);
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
