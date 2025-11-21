using BG.Feature.Developments.Models.DevelopmentsSearch;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Services;
using BG.Feature.Developments.Tests.Helpers;
using BG.Foundation.BumbleBeeScSettings.Services;
using BG.Foundation.CookiesManager.Services;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.EntityFramework.Models;
using BG.Foundation.EntityFramework.Services;
using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.ExternalWebAPI.Services;
using BG.Foundation.Maps.Utils;
using BG.Foundation.SessionManager.Services;
using NSubstitute;
using Sitecore.Data;
using Sitecore.FakeDb;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BG.Feature.Developments.Tests.ServicesTests
{
    public class DevelopmentsNotificationServiceTests : IDisposable
    {
        private readonly Db _db;
        private readonly IDevelopmentsRepository _developmentsRepository;
        private readonly IPropertiesSearchService _propertiesSearchService;
        private readonly IPropertiesService _propertiesService;
        private readonly ISavedSearchesService _savedSearchesService;
        private readonly IDevelopmentsSearchService _developmentsSearchService;
        private readonly IBingGeodataManager _bingGeodataManager;
        private readonly IODataServices<ContactInformation> _odataService;
        private readonly IDictionaryExtensions _dictionaryExtension;
        private readonly ICookiesService _cookiesService;
        private readonly IBaseSearchHistoryService _baseSearchHistoryService;
        private readonly ISessionManagerService _sessionManagerService;

        private readonly IDevelopmentsNotificationsService _developmentNotificationService;
        private readonly IDevelopmentsService _developmentService;

        private readonly List<SavedSearches> _savedSearches;

        public DevelopmentsNotificationServiceTests()
        {
            _db = new Db();
            _db.Configuration.Settings[Constants.DynamicsData.DevelopmentsFolder] = "path";

            _developmentsRepository = Substitute.For<IDevelopmentsRepository>();
            _propertiesSearchService = Substitute.For<IPropertiesSearchService>();
            _propertiesService = Substitute.For<IPropertiesService>();
            _savedSearchesService = Substitute.For<ISavedSearchesService>();
            _developmentsSearchService = Substitute.For<IDevelopmentsSearchService>();
            _bingGeodataManager = Substitute.For<IBingGeodataManager>();
            _odataService = Substitute.For<IODataServices<ContactInformation>>();
            _dictionaryExtension = Substitute.For<IDictionaryExtensions>();
            _cookiesService = Substitute.For<ICookiesService>();
            _baseSearchHistoryService = Substitute.For<IBaseSearchHistoryService>();
            _sessionManagerService = Substitute.For<ISessionManagerService>();

            _developmentNotificationService = new DevelopmentsNotificationsService(
                                                    _savedSearchesService,
                                                    _propertiesSearchService,
                                                    _developmentsSearchService,
                                                    _developmentsRepository,
                                                    _bingGeodataManager,
                                                    _odataService
                                                );
            _developmentService = new DevelopmentsService(
                                        _developmentsRepository,
                                        _propertiesService,
                                        _propertiesSearchService,
                                        _dictionaryExtension,
                                        _cookiesService,
                                        _baseSearchHistoryService,
                                        _sessionManagerService
                                    );

            _savedSearches = new List<SavedSearches> {new SavedSearches
            {
                Id = Guid.NewGuid(),
                Alerts = true,
                Bedrooms = null,
                BoundaryEntityType = "AdminDivision2",
                ContactId = Guid.NewGuid(),
                DateCreated = new DateTime(),
                DateSentEmail = new DateTime(2020, 1, 9),
                Latitude = 51.474M,
                Longitude = -0.212M,
                Price = "500000",
                UserId = Guid.NewGuid(),
                SearchText = "London, England",
                PropertyType = string.Empty
            }};
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposing || _db == null)
            {
                return;
            }
            _db.Dispose();
        }

        [Theory]
        [InlineData(2020, 1, 10)]
        [InlineData(2020, 1, 8)]
        public void GetMailNotificationModels_NewDevelopmentsInBoundary_ReturnsData(int year, int month, int day)
        {
            //Arrange
            const string contactEmail = "testt@endava.com";

            _savedSearchesService.GetSavedSearchesWithAlerts().Returns(_savedSearches);
            _odataService.Load(Arg.Any<string>()).Returns(new ContactInformation()
            {
                Email = contactEmail
            });

            var developmentItem = new DevelopmentItem()
            {
                DevelopmentId = new ID(Guid.NewGuid()),
                UpdateDate = new DateTime(year, month, day)
            };
            _propertiesSearchService.SearchProperties(Arg.Any<IPropertiesQuery>()).Returns(new List<PropertyItem>());
            _developmentsSearchService.SearchDevelopments(Arg.Any<IDevelopmentsQuery>()).Returns(new List<DevelopmentItem>() { developmentItem });
            _bingGeodataManager.SetBoundaries().Returns(true);

            var currentItemDb = new DbItem("Development", ID.NewID, Templates.Pages.DevelopmentPage.ID)
            {
                new DbField("Latitude", Templates.Pages.DevelopmentPage.Fields.Latitude)
                {
                    Value = "51.474"
                },
                new DbField("Longitude", Templates.Pages.DevelopmentPage.Fields.Longitude)
                {
                    Value = "-0.212"
                },
            };
            _db.Add(currentItemDb);
            var developmentPage = _db.GetItem(currentItemDb.ID);

            _developmentsRepository.GetItem(developmentItem.DevelopmentId).ReturnsForAnyArgs(developmentPage);
            _bingGeodataManager.IsInBoundary(Arg.Any<double>(), Arg.Any<double>()).Returns(true);

            //Act
            var notificationModels = _developmentNotificationService.GetMailNotificationModels().ToList();

            //Assert
            Assert.Single(notificationModels);
            Assert.Equal(notificationModels.First().Email, contactEmail);

            if (day == 10)
            {
                Assert.Single(notificationModels.First().Items);
            }
            else
            {
                Assert.Empty(notificationModels.First().Items);
            }
        }

        [Fact]
        public void GetMailNotificationModels_NewDevelopmentsOutsideBoundary_ReturnsData()
        {
            //Arrange
            _savedSearchesService.GetSavedSearchesWithAlerts().Returns(_savedSearches);
            _odataService.Load(Arg.Any<string>()).Returns(new ContactInformation());

            var developmentItem1 = new DevelopmentItem()
            {
                DevelopmentId = new ID(Guid.NewGuid()),
                UpdateDate = new DateTime(2020, 1, 10)
            };
            var developmentItem2 = new DevelopmentItem()
            {
                DevelopmentId = new ID(Guid.NewGuid()),
                UpdateDate = new DateTime(2020, 1, 10)
            };

            _propertiesSearchService.SearchProperties(Arg.Any<IPropertiesQuery>()).Returns(new List<PropertyItem>());
            _developmentsSearchService.SearchDevelopments(Arg.Any<IDevelopmentsQuery>()).Returns(new List<DevelopmentItem>() { developmentItem1, developmentItem2 });
            _bingGeodataManager.SetBoundaries().Returns(true);

            var currentItemDb1 = new DbItem("Development", ID.NewID, Templates.Pages.DevelopmentPage.ID)
            {
                new DbField("Latitude", Templates.Pages.DevelopmentPage.Fields.Latitude)
                {
                    Value = "51.474"
                },
                new DbField("Longitude", Templates.Pages.DevelopmentPage.Fields.Longitude)
                {
                    Value = "-0.212"
                }
            };
            var currentItemDb2 = new DbItem("Development", ID.NewID, Templates.Pages.DevelopmentPage.ID)
            {
                new DbField("Latitude", Templates.Pages.DevelopmentPage.Fields.Latitude)
                {
                    Value = "0"
                },
                new DbField("Longitude", Templates.Pages.DevelopmentPage.Fields.Longitude)
                {
                    Value = "0"
                }
            };
            _db.Add(currentItemDb1);
            _db.Add(currentItemDb2);
            var developmentPage1 = _db.GetItem(currentItemDb1.ID);
            var developmentPage2 = _db.GetItem(currentItemDb2.ID);

            _developmentsRepository.GetItem(developmentItem1.DevelopmentId).Returns(developmentPage1);
            _developmentsRepository.GetItem(developmentItem2.DevelopmentId).Returns(developmentPage2);
            _bingGeodataManager.IsInBoundary(51.474, -0.212).Returns(true);
            _bingGeodataManager.IsInBoundary(0, 0).Returns(false);

            //Act
            var notificationModels = _developmentNotificationService.GetMailNotificationModels().ToList();

            Assert.Single(notificationModels.First().Items);
            Assert.Equal(notificationModels.First().Items.First().DevelopmentPage, developmentPage1);
        }

        [Theory]
        [InlineData(2020, 1, 10)]
        [InlineData(2020, 1, 8)]
        public void GetMailNotificationModels_NewPropertiesInBoundary_ReturnsData(int year, int month, int day)
        {
            //Arrange
            _savedSearchesService.GetSavedSearchesWithAlerts().Returns(_savedSearches);
            _odataService.Load(Arg.Any<string>()).Returns(new ContactInformation());

            var developmentItem1 = new DevelopmentItem()
            {
                DevelopmentId = new ID(Guid.NewGuid())
            };
            var propertyItem = DevelopmentsHelper.CreatePropertyItem(new ID(), developmentItem1.DevelopmentId.ToString(), string.Empty,
                "True", "Completed", string.Empty, string.Empty, string.Empty,
                40000, "Flat", "True");
            propertyItem.ReleaseToInternetDate = new DateTime(year, month, day);

            _propertiesSearchService.SearchProperties(Arg.Any<IPropertiesQuery>()).Returns(new List<PropertyItem> { propertyItem });
            _developmentsSearchService.SearchDevelopments(Arg.Any<IDevelopmentsQuery>()).Returns(new List<DevelopmentItem>());
            _bingGeodataManager.SetBoundaries().Returns(true);

            // development page
            var currentItemDb = new DbItem("Development", ID.NewID, Templates.Pages.DevelopmentPage.ID)
            {
                new DbField("Latitude", Templates.Pages.DevelopmentPage.Fields.Latitude)
                {
                    Value = "51.474"
                },
                new DbField("Longitude", Templates.Pages.DevelopmentPage.Fields.Longitude)
                {
                    Value = "-0.212"
                },
            };
            _db.Add(currentItemDb);
            var developmentPage = _db.GetItem(currentItemDb.ID);

            // development dynamics item
            var devDynamicsItemDb = new DbItem("DynamicsDevelopment", ID.NewID, Templates.DynamicsData.Development.ID);
            _db.Add(devDynamicsItemDb);
            var developmentDynamicsItem = _db.GetItem(devDynamicsItemDb.ID);

            _developmentsRepository.GetItemByField(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>()).ReturnsForAnyArgs(developmentDynamicsItem);
            _bingGeodataManager.IsInBoundary(Arg.Any<double>(), Arg.Any<double>()).Returns(true);

            var linkDatabase = Substitute.For<Sitecore.Links.LinkDatabase>();
            linkDatabase.GetReferrers(developmentDynamicsItem).Returns(new[]
            {
                new Sitecore.Links.ItemLink(developmentPage, Sitecore.FieldIDs.Source, developmentDynamicsItem,
                    developmentDynamicsItem.Paths.FullPath)
            });

            using (new Sitecore.FakeDb.Links.LinkDatabaseSwitcher(linkDatabase))
            {
                //Act
                var notificationModels = _developmentNotificationService.GetMailNotificationModels().ToList();

                if (day == 10)
                {
                    //Assert
                    Assert.Single(notificationModels.First().Items);
                    Assert.Equal(notificationModels.First().Items.First().DevelopmentPage, developmentPage);
                    Assert.Single(notificationModels.First().Items.First().Properties);
                }
                else
                {
                    Assert.Empty(notificationModels.First().Items);
                }
            }
        }

        [Fact]
        public void UpdateDateSendNotification_ExistingSavedSearch()
        {
            //Arrange
            var savedSearchId = Guid.NewGuid();
            var savedSearch = new SavedSearches()
            {
                Id = savedSearchId
            };

            _savedSearchesService.GetSavedEntryItem(Arg.Any<Guid>()).Returns(savedSearch);

            //Act
            _developmentNotificationService.UpdateDateSendNotification(savedSearchId, DateTime.Now);

            //Assert
            _savedSearchesService.Received().Update(savedSearch);
        }

        [Fact]
        public void UpdateDateSendNotification_MissingSavedSearch()
        {
            //Arrange
            var savedSearchId = Guid.NewGuid();

            _savedSearchesService.GetSavedEntryItem(Arg.Any<Guid>()).Returns((SavedSearches)null);

            //Act
            _developmentNotificationService.UpdateDateSendNotification(savedSearchId, DateTime.Now);

            //Assert
            _savedSearchesService.DidNotReceive().Update(Arg.Any<SavedSearches>());
        }

        [Theory]
        [InlineData("dashed location name", "BoundaryType01", "dashed-location-name")]
        [InlineData("Dashed Location Name, Country", "boundarytype01", "dashed-location-name")]
        [InlineData("area", "BOUNDARYTYPE02", "area")]
        [InlineData("AREA, Country", "boundarytype02", "area")]
        [InlineData("location name", "BOUNDARYTYPE03", "location name")]
        [InlineData("Location Name, Country", "boundarytype03", "location name")]
        public void IsSearchControlledCounty_Default_SearchFound(string searchTextName, string searchBoundaryData, string boundayFileName)
        {
            //Arrange
            var savedSearch = new SavedSearches()
            {
                SearchText = searchTextName,
                BoundaryEntityType = searchBoundaryData
            };

            DevelopmentsHelper.SetCustomBoundaries(_db);

            //Act
            var customBoundaries = _developmentNotificationService.GetCustomBoundaries();
            var result = _developmentNotificationService.IsSearchControlledLocation(customBoundaries, savedSearch, out string boundaryName);

            //Assert
            Assert.True(result);
            Assert.Equal(boundayFileName, boundaryName);
        }
    }
}