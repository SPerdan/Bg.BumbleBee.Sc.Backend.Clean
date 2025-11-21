using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Services;
using BG.Feature.Developments.Tests.Helpers;
using BG.Foundation.AzureSearch.Models.GeoLocation;
using BG.Foundation.AzureSearch.Services.GeoLocation;
using NSubstitute;
using Sitecore.Collections;
using Sitecore.Configuration;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using Xunit;

namespace BG.Feature.Developments.Tests.ServicesTests
{
    public class RelatedDevelopmentsServiceTests : IDisposable
    {
        Db db { get; }

        private readonly IDevelopmentsRepository _developmentsRepository;
        private readonly IGeoLocationSearchService _geoLocationSearchService;
        private readonly IDevelopmentsService _developmentsService;
        private readonly IPropertiesSearchService _propertiesSearchService;
        private readonly IPropertiesService _propertiesService;

        private RelatedDevelopmentsService RelatedDevelopmentsService { get; }

        private const string Latitude = "46.765467";
        private const string Longitude = "23.557875";

        public RelatedDevelopmentsServiceTests()
        {
            db = new Db();
            db.Configuration.Settings[Constants.GeoLocation.GeoLocationRadiusInMiles] = "50";
            db.Configuration.Settings[Constants.GeoLocation.MaxRelatedDevelopments] = "4";

            _developmentsRepository = Substitute.For<IDevelopmentsRepository>();
            _geoLocationSearchService = Substitute.For<IGeoLocationSearchService>();
            _developmentsService = Substitute.For<IDevelopmentsService>();
            _propertiesSearchService = Substitute.For<IPropertiesSearchService>();
            _propertiesService = Substitute.For<IPropertiesService>();

            RelatedDevelopmentsService = new RelatedDevelopmentsService(_developmentsRepository, _geoLocationSearchService, _developmentsService, _propertiesSearchService, _propertiesService);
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
        public void GetRelatedDevelopments_Default_ReturnsModel()
        {
            DevelopmentsHelper.SetDefaultStructure(db);

            //Arrange
            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate();
            db.Add(developmentPageTemplate);
            var dbDataSourceItem = new DbItem("Item", ID.NewID, Templates.RelatedDevelopments.ID);
            db.Add(dbDataSourceItem);
            var dataSourceItem = db.GetItem(dbDataSourceItem.ID);

            var relatedDynamicsDevelopmentId = ID.NewID;

            var dbRelatedDevelopmentItem = DevelopmentsHelper.CreateDynamicsDevelopmentItem(Templates.DynamicsData.Development.ID, "Related Dev1", relatedDynamicsDevelopmentId);
            db.Add(dbRelatedDevelopmentItem);
            var developmentPageItem = DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development Page 1", relatedDynamicsDevelopmentId.ToString(), latitude: Latitude, longitude: Longitude);
            DevelopmentsHelper.InsertItemAtPath(db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), developmentPageItem);

            var currentDevelopmentProperties = new List<PropertyItem> { SetProperty(200000), SetProperty(250000) };
            var relatedDev1Prop = new List<PropertyItem> { SetProperty(200000), SetProperty(300000) };
            var relatedDev2Prop = new List<PropertyItem> { SetProperty(600000), SetProperty(700000) };
            var relatedDev3Prop = new List<PropertyItem> { SetProperty(170000), SetProperty(200000) };
            var relatedDev4Prop = new List<PropertyItem> { SetProperty(201000), SetProperty(210000) };
            var relatedDev5Prop = new List<PropertyItem> { SetProperty(210000), SetProperty(220000) };


            _propertiesSearchService.SearchProperties(Arg.Any<IPropertiesQuery>()).Returns(
                x => currentDevelopmentProperties,
                x => relatedDev1Prop,
                x => relatedDev2Prop,
                x => relatedDev3Prop,
                x => relatedDev4Prop,
                x => relatedDev5Prop);

            var relatedDynamicsDev = db.GetItem(dbRelatedDevelopmentItem.ID);
            var currentDevelopment = db.GetItem(developmentPageItem.ID);
            var dbRelatedDevelopmentsItems = SetDbItems(developmentPageTemplate.ID);
            var searchResults = SetResultItems(dbRelatedDevelopmentsItems, true);
            var fakeLocation = new LocationCoordinates(46.765467, 23.557875);

            _developmentsRepository.GetDevelopmentCoordinates().ReturnsForAnyArgs(fakeLocation);
            _developmentsRepository.GetRenderingDataSourceItem().ReturnsForAnyArgs(dataSourceItem);
            _developmentsRepository.GetDevelopmentBaseData(Arg.Any<Item>()).ReturnsForAnyArgs(new DevelopmentBaseData());
            _geoLocationSearchService.GetSpatialResultsByDistance(fakeLocation, 80.4672, currentDevelopment.ID, "en").ReturnsForAnyArgs(searchResults);
            _developmentsService.GetRelatedDynamicsItem(currentDevelopment).Returns(relatedDynamicsDev);

            var siteContext = SetFakeContext();

            //Act
            using (new SiteContextSwitcher(siteContext))
            using (new ContextItemSwitcher(currentDevelopment))
            {
                var result = RelatedDevelopmentsService.GetRelatedDevelopments();

                //Assert
                Assert.NotNull(result);
                Assert.Equal(dataSourceItem.ID, result.DataSourceItem.ID);
            }
        }

        [Fact]
        public void GetRelatedDevelopments_NoCurrentDevelopmentDynamicsItem_ReturnsModel()
        {
            DevelopmentsHelper.SetDefaultStructure(db);

            //Arrange
            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate();
            db.Add(developmentPageTemplate);
            var dbDataSourceItem = new DbItem("Item", ID.NewID, Templates.RelatedDevelopments.ID);
            db.Add(dbDataSourceItem);
            var dataSourceItem = db.GetItem(dbDataSourceItem.ID);

            var developmentPageItem = DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development Page 1", ID.NewID.ToString(), latitude: Latitude, longitude: Longitude);
            DevelopmentsHelper.InsertItemAtPath(db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), developmentPageItem);

            var currentDevelopment = db.GetItem(developmentPageItem.ID);
            var dbItems = SetDbItems(developmentPageTemplate.ID);
            var searchResults = SetResultItems(dbItems, true);
            var fakeLocation = new LocationCoordinates(46.765467, 23.557875);

            _developmentsRepository.GetDevelopmentCoordinates().ReturnsForAnyArgs(fakeLocation);
            _developmentsRepository.GetRenderingDataSourceItem().ReturnsForAnyArgs(dataSourceItem);
            _geoLocationSearchService.GetSpatialResultsByDistance(fakeLocation, 80.4672, currentDevelopment.ID, "en").ReturnsForAnyArgs(searchResults);


            var siteContext = SetFakeContext();

            //Act
            using (new SiteContextSwitcher(siteContext))
            using (new ContextItemSwitcher(currentDevelopment))
            {
                var result = RelatedDevelopmentsService.GetRelatedDevelopments();

                //Assert
                Assert.NotNull(result);
                Assert.Empty(result.Developments);
            }
        }

        [Fact]
        public void GetRelatedDevelopments_NoRelatedDevelopmentPage_ReturnsModel()
        {
            DevelopmentsHelper.SetDefaultStructure(db);

            //Arrange
            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate();
            db.Add(developmentPageTemplate);
            var dbDataSourceItem = new DbItem("Item", ID.NewID, Templates.RelatedDevelopments.ID);
            db.Add(dbDataSourceItem);
            var dataSourceItem = db.GetItem(dbDataSourceItem.ID);

            var relatedDynamicsDevelopmentId = ID.NewID;

            var dbRelatedDevelopmentItem = DevelopmentsHelper.CreateDynamicsDevelopmentItem(Templates.DynamicsData.Development.ID, "Related Dev1", relatedDynamicsDevelopmentId);
            db.Add(dbRelatedDevelopmentItem);
            var developmentPageItem = DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development Page 1", relatedDynamicsDevelopmentId.ToString(), latitude: Latitude, longitude: Longitude);
            DevelopmentsHelper.InsertItemAtPath(db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), developmentPageItem);

            var relatedDynamicsDev = db.GetItem(dbRelatedDevelopmentItem.ID);
            var currentDevelopment = db.GetItem(developmentPageItem.ID);
            var dbItems = SetDbItems(developmentPageTemplate.ID);
            var searchResults = SetResultItems(dbItems, false);
            var fakeLocation = new LocationCoordinates(46.765467, 23.557875);

            _developmentsRepository.GetDevelopmentCoordinates().ReturnsForAnyArgs(fakeLocation);
            _developmentsRepository.GetRenderingDataSourceItem().ReturnsForAnyArgs(dataSourceItem);
            _geoLocationSearchService.GetSpatialResultsByDistance(fakeLocation, 80.4672, currentDevelopment.ID, "en").ReturnsForAnyArgs(searchResults);
            _developmentsService.GetRelatedDynamicsItem(currentDevelopment).Returns(relatedDynamicsDev);

            var siteContext = SetFakeContext();

            //Act
            using (new SiteContextSwitcher(siteContext))
            using (new ContextItemSwitcher(currentDevelopment))
            {
                var result = RelatedDevelopmentsService.GetRelatedDevelopments();

                //Assert
                Assert.NotNull(result);
                Assert.Equal(dataSourceItem.ID, result.DataSourceItem.ID);
                Assert.Empty(result.Developments);
            }
        }

        [Fact]
        public void GetRelatedDevelopments_NullLocation_ReturnsModel()
        {
            var dbDataSourceItem = new DbItem("Item", ID.NewID);
            db.Add(dbDataSourceItem);
            var dataSourceItem = db.GetItem(dbDataSourceItem.ID);

            _developmentsRepository.GetRenderingDataSourceItem().ReturnsForAnyArgs(dataSourceItem);
            _developmentsRepository.GetDevelopmentCoordinates().Returns((LocationCoordinates)null);

            var siteContext = SetFakeContext();

            using (new SiteContextSwitcher(siteContext))
            {
                var result = RelatedDevelopmentsService.GetRelatedDevelopments();

                Assert.NotNull(result);
                Assert.Null(result.Developments);
                Assert.Null(result.DataSourceItem);
            }
        }

        [Fact]
        public void GetRelatedDevelopments_NoResults_ReturnsValue()
        {
            //Arrange
            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate();
            db.Add(developmentPageTemplate);
            var dbDataSourceItem = new DbItem("Item", ID.NewID, Templates.RelatedDevelopments.ID);
            db.Add(dbDataSourceItem);
            var dataSourceItem = db.GetItem(dbDataSourceItem.ID);

            var developmentPageItem =
                DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development Page 1", latitude: Latitude, longitude: Longitude);
            db.Add(developmentPageItem);

            var currentDevelopment = db.Database.GetItem(developmentPageItem.ID);
            var fakeLocation = new LocationCoordinates(46.765467, 23.557875);

            _developmentsRepository.GetDevelopmentCoordinates().ReturnsForAnyArgs(fakeLocation);
            _developmentsRepository.GetRenderingDataSourceItem().ReturnsForAnyArgs(dataSourceItem);
            _geoLocationSearchService.GetSpatialResultsByDistance(fakeLocation, 80.4672, ID.NewID, "en").ReturnsForAnyArgs(new List<GeoLocationSearchResultItem>());

            var siteContext = SetFakeContext();

            //Act
            using (new SiteContextSwitcher(siteContext))
            using (new ContextItemSwitcher(currentDevelopment))
            {
                var result = RelatedDevelopmentsService.GetRelatedDevelopments();

                //Assert
                Assert.NotNull(result);
                Assert.Equal(dataSourceItem.ID, result.DataSourceItem.ID);
                Assert.Null(result.Developments);
            }
        }

        [Fact]
        public void GetRadiusInKm_Default_ReturnsValue()
        {
            var valueToTestSetting = Settings.GetSetting(Constants.GeoLocation.GeoLocationRadiusInMiles);

            double.TryParse(valueToTestSetting, out var valueToTest);
            var expectedValue = valueToTest * Constants.GeoLocation.MileValue;

            var result = RelatedDevelopmentsService.GetRadiusInKm();

            Assert.Equal(expectedValue, result);
        }

        private static FakeSiteContext SetFakeContext()
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary()
            {
                ["rootPath"] = "/sitecore/content",
                ["database"] = "master"
            });
        }

        private List<GeoLocationSearchResultItem> SetResultItems(IEnumerable<DbItem> dbItems, bool setGetItem)
        {
            var resultItems = new List<GeoLocationSearchResultItem>();

            foreach (var item in dbItems)
            {
                if (setGetItem)
                {
                    _developmentsRepository.GetItem(item.ID).Returns(db.GetItem(item.ID));
                }

                resultItems.Add(new GeoLocationSearchResultItem
                {
                    DevelopmentId = item.ID,
                    GeoLocation = new GeoLocationModel
                    {
                        Coordinates = new List<double>
                        {
                            46.774168,
                            23.569506
                        }
                    },
                    DynamicsRelatedDevelopmentId = item.Fields[Templates.Pages.DevelopmentPage.Fields.RelatedDevelopment].Value
                });
            }

            return resultItems;
        }

        private IEnumerable<DbItem> SetDbItems(ID devTemplateId)
        {
            var relatedDev1Id = ID.NewID;
            var relatedDev2Id = ID.NewID;
            var relatedDev3Id = ID.NewID;
            var relatedDev4Id = ID.NewID;
            var dbRelatedDev1Item = DevelopmentsHelper.CreateDynamicsDevelopmentItem(Templates.DynamicsData.Development.ID, "DynamicsDev1", relatedDev1Id);
            var dbRelatedDev2Item = DevelopmentsHelper.CreateDynamicsDevelopmentItem(Templates.DynamicsData.Development.ID, "DynamicsDev2", relatedDev2Id);
            var dbRelatedDev3Item = DevelopmentsHelper.CreateDynamicsDevelopmentItem(Templates.DynamicsData.Development.ID, "DynamicsDev3", relatedDev3Id);
            var dbRelatedDev4Item = DevelopmentsHelper.CreateDynamicsDevelopmentItem(Templates.DynamicsData.Development.ID, "DynamicsDev4", relatedDev4Id);

            db.Add(dbRelatedDev1Item);
            db.Add(dbRelatedDev2Item);
            db.Add(dbRelatedDev3Item);
            db.Add(dbRelatedDev4Item);

            var dbDevelopment1 = DevelopmentsHelper.CreateDevelopmentPage(devTemplateId, "Development1",
                relatedDev1Id.ToString(), latitude: "46.774168", longitude: "23.569506");
            var dbDevelopment2 = DevelopmentsHelper.CreateDevelopmentPage(devTemplateId, "Development2",
                relatedDev2Id.ToString(), latitude: "46.761292", longitude: "23.576458");
            var dbDevelopment3 = DevelopmentsHelper.CreateDevelopmentPage(devTemplateId, "Development3",
                relatedDev3Id.ToString(), latitude: "46.761293", longitude: "23.576457");
            var dbDevelopment4 = DevelopmentsHelper.CreateDevelopmentPage(devTemplateId, "Development4",
                relatedDev4Id.ToString(), latitude: "46.761291", longitude: "23.576456");
            var dbDevelopment5 = DevelopmentsHelper.CreateDevelopmentPage(devTemplateId, "Development5", latitude: "46.761291", longitude: "23.576456");

            DevelopmentsHelper.InsertItemAtPath(db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), dbDevelopment1);
            DevelopmentsHelper.InsertItemAtPath(db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), dbDevelopment2);
            DevelopmentsHelper.InsertItemAtPath(db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), dbDevelopment3);
            DevelopmentsHelper.InsertItemAtPath(db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), dbDevelopment4);
            DevelopmentsHelper.InsertItemAtPath(db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), dbDevelopment5);

            return new List<DbItem> { dbDevelopment1, dbDevelopment2, dbDevelopment3, dbDevelopment4, dbDevelopment5 };
        }

        private static PropertyItem SetProperty(double price)
        {
            return new PropertyItem
            {
                PropertyShowPrice = "True",
                PropertyStatus = "Available",
                PropertyEstimatedCompletion = "Completed",
                ReleaseToInternet = "True",
                PropertyPrice = price
            };
        }
    }
}
