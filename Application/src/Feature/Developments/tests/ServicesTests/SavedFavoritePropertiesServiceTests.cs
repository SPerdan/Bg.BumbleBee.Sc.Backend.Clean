using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.DevelopmentsSearch;
using BG.Feature.Developments.Models.PhasesSearch;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Services;
using BG.Foundation.ADB2C.Manager;
using BG.Foundation.EntityFramework.Models;
using BG.Foundation.EntityFramework.Services;
using NSubstitute;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using Xunit;
using DevelopmentItem = BG.Feature.Developments.Models.DevelopmentsSearch.DevelopmentItem;

namespace BG.Feature.Developments.Tests.ServicesTests
{
    public class SavedFavoritePropertiesServiceTests : IDisposable
    {
        private readonly Db _db;

        private readonly IDevelopmentsRepository _developmentsRepository;

        private readonly IAdb2CClaimsManager _adb2CClaimsManager;

        private readonly ISavedFavoritesService _savedFavoritesService;

        private readonly IDevelopmentsSearchService _developmentsSearchService;

        private readonly IPropertiesSearchService _propertiesSearchService;

        private readonly IDevelopmentsService _developmentsService;

        private readonly IPropertiesService _propertiesService;

        private readonly IPhasesSearchService _phasesSearchService;

        private readonly ISavedFavoritePropertiesService _savedFavoritePropertiesService;


        public SavedFavoritePropertiesServiceTests()
        {
            _db = new Db();
            _db.Configuration.Settings[Constants.Property.ReservedStatus] = "Reserved";
            _developmentsRepository = Substitute.For<IDevelopmentsRepository>();
            _adb2CClaimsManager = Substitute.For<IAdb2CClaimsManager>();
            _savedFavoritesService = Substitute.For<ISavedFavoritesService>();
            _developmentsSearchService = Substitute.For<IDevelopmentsSearchService>();
            _propertiesSearchService = Substitute.For<IPropertiesSearchService>();
            _developmentsService = Substitute.For<IDevelopmentsService>();
            _propertiesService = Substitute.For<IPropertiesService>();
            _phasesSearchService = Substitute.For<IPhasesSearchService>();

            _savedFavoritePropertiesService = new SavedFavoritePropertiesService(_developmentsRepository,
                _adb2CClaimsManager, _savedFavoritesService,
                _developmentsSearchService, _propertiesSearchService, _developmentsService, _propertiesService, _phasesSearchService);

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

        #region SavedFavoriteDevelopments

        [Fact]
        public void DeleteFavoriteProperties_UserLoggedIn_EntityFrameworkRemoveMethodCalled()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var developmentId = ID.NewID.ToString();
            _adb2CClaimsManager.GetUserIdFromClaims(Arg.Any<IEnumerable<Claim>>()).Returns(userId.ToString());

            // Act
            _savedFavoritePropertiesService.DeleteFavoriteProperties(developmentId, "development");

            // Assert
            _savedFavoritesService.Received().Remove(userId, developmentId, "development");
        }

        [Fact]
        public void DeleteFavoriteProperties_UserNotLoggedIn_EntityFrameworkRemoveMethodNotCalled()
        {
            // Arrange
            var developmentId = ID.NewID.ToString();
            _adb2CClaimsManager.GetUserIdFromClaims(Arg.Any<IEnumerable<Claim>>()).Returns(string.Empty);

            // Act
            _savedFavoritePropertiesService.DeleteFavoriteProperties(developmentId, "development");

            // Assert
            _savedFavoritesService.DidNotReceive().Remove(Arg.Any<Guid>(), developmentId, "development");
        }

        [Fact]
        public void GetSavedFavoritePropertiesTableData_UserNotLoggedInAndAndPropertyTypeDevelopment_ReturnsEmptyItems()
        {
            // Arrange
            var siteContext = SetFakeContext();
            SetDictionaryStructure();
            _adb2CClaimsManager.GetUserIdFromClaims(Arg.Any<IEnumerable<Claim>>()).Returns(string.Empty);
            _developmentsRepository.GetHeadings("/SavedFavoriteProperties/Developments/TableHeadings")
                .Returns(GetSavedDevelopmentsTableHeadings());

            // Act
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _savedFavoritePropertiesService.GetSavedFavoritePropertiesTableData("development");

                // Assert
                Assert.NotNull(result);
                Assert.Equal(7, result.Headings.Count);
                Assert.Empty(result.Items);
                Assert.NotEqual(string.Empty, result.Configuration.HeaderTemplateMessage);
            }
        }

        [Fact]
        public void GetSavedFavoritePropertiesTableData_PropertyTypeDevelopmentAndDevelopmentNotCompleted_ReturnsOneDevelopment()
        {
            // Arrange
            var siteContext = SetFakeContext();
            SetDictionaryStructure();
            var userId = Guid.NewGuid();
            var dynamicsDevelopmentId = Guid.NewGuid().ToString("N");
            _adb2CClaimsManager.GetUserIdFromClaims(Arg.Any<IEnumerable<Claim>>()).Returns(userId.ToString());
            _savedFavoritesService.GetSavedDevelopmentsByUser(userId, "development").Returns(new List<SavedFavorites>
            {
                new SavedFavorites
                {
                    UserId = userId,
                    DynamicsDevelopmentId = dynamicsDevelopmentId
                }
            });
            _developmentsSearchService.SearchDevelopments(Arg.Any<DevelopmentsQuery>())
                .Returns(new List<DevelopmentItem>
            {
                new DevelopmentItem
                {
                    DevelopmentStatus = "Available"
                }
            });
            _developmentsRepository.GetHeadings("/SavedFavoriteProperties/Developments/TableHeadings")
                .Returns(GetSavedDevelopmentsTableHeadings());

            // Act
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _savedFavoritePropertiesService.GetSavedFavoritePropertiesTableData("development");

                // Assert
                Assert.NotNull(result);
                Assert.Equal(7, result.Headings.Count);
                Assert.Single(result.Items);
                Assert.Equal(string.Empty, result.Configuration.HeaderTemplateMessage);
            }
        }

        [Fact]
        public void GetSavedFavoritePropertiesTableData_PropertyTypeDevelopmentAndDevelopmentCompleted_ReturnsEmptyItems()
        {
            //  Arrange
            var siteContext = SetFakeContext();
            SetDictionaryStructure();
            var userId = Guid.NewGuid();
            var dynamicsDevelopmentId = Guid.NewGuid().ToString("N");
            _adb2CClaimsManager.GetUserIdFromClaims(Arg.Any<IEnumerable<Claim>>()).Returns(userId.ToString());
            _savedFavoritesService.GetSavedDevelopmentsByUser(userId, "development").Returns(new List<SavedFavorites>
            {
                new SavedFavorites
                {
                    UserId = userId,
                    DynamicsDevelopmentId = dynamicsDevelopmentId
                }
            });
            _developmentsSearchService.SearchDevelopments(Arg.Any<DevelopmentsQuery>())
                .Returns(new List<DevelopmentItem>());
            _developmentsRepository.GetHeadings("/SavedFavoriteProperties/Developments/TableHeadings")
                .Returns(GetSavedDevelopmentsTableHeadings());

            // Act
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _savedFavoritePropertiesService.GetSavedFavoritePropertiesTableData("development");

                // Assert
                Assert.NotNull(result);
                Assert.Equal(7, result.Headings.Count);
                Assert.Empty(result.Items);
                Assert.NotEqual(string.Empty, result.Configuration.HeaderTemplateMessage);
            }
        }

        private static IDictionary<string, string> GetSavedDevelopmentsTableHeadings()
        {
            return new Dictionary<string, string>
            {
                {"developmentname", "development name"},
                {"developmentlocation", "location"},
                {"developmentpricerange", "price range"},
                {"developmentstatus", "status"},
                {"developmentphone", "phone number"},
                {"developmenttype", "type"},

            };
        }

        #endregion

        #region SavedFavoritePhases

        [Fact]
        public void GetSavedFavoritePropertiesTableData_UserNotLoggedInAndAndPropertyTypePhase_ReturnsEmptyItems()
        {
            // Arrange
            var siteContext = SetFakeContext();
            SetDictionaryStructure();
            _adb2CClaimsManager.GetUserIdFromClaims(Arg.Any<IEnumerable<Claim>>()).Returns(string.Empty);
            _developmentsRepository.GetHeadings("/SavedFavoriteProperties/Phases/TableHeadings")
                .Returns(GetSavedPhasesTableHeadings());


            // Act
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _savedFavoritePropertiesService.GetSavedFavoritePropertiesTableData("phase");

                // Assert
                Assert.NotNull(result);
                Assert.Equal(8, result.Headings.Count);
                Assert.Empty(result.Items);
                Assert.NotEqual(string.Empty, result.Configuration.HeaderTemplateMessage);
            }
        }

        [Fact]
        public void GetSavedFavoritePropertiesTableData_PropertyTypePhase_ReturnsOnePhase()
        {
            // Arrange
            var siteContext = SetFakeContext();
            SetDictionaryStructure();
            var userId = Guid.NewGuid();
            var dynamicsDevelopmentId = Guid.NewGuid().ToString("N");
            _adb2CClaimsManager.GetUserIdFromClaims(Arg.Any<IEnumerable<Claim>>()).Returns(userId.ToString());
            _savedFavoritesService.GetSavedDevelopmentsByUser(userId, "phase").Returns(new List<SavedFavorites>
            {
                new SavedFavorites
                {
                    UserId = userId,
                    DynamicsDevelopmentId = dynamicsDevelopmentId
                }
            });

            var phaseId = ID.NewID;
            var devId = ID.NewID;
            // phase-dev db structure
            var phaseStructure =
                new DbItem("Dev", devId)
                {
                    new DbItem("Phase", phaseId)

                };
            _db.Add(phaseStructure);

            _developmentsRepository.GetDevelopmentBaseData(_db.GetItem(devId)).Returns(new DevelopmentBaseData
            {
                DevelopmentAddress = "dev address"
            });

            _phasesSearchService.SearchPhases(Arg.Any<PhasesQuery>())
                .Returns(new List<PhaseItem>
            {
                new PhaseItem
                {
                    PhaseStatus = "Available",
                    PhaseId = phaseId
                }
            });
            _developmentsRepository.GetHeadings("/SavedFavoriteProperties/Phases/TableHeadings")
                .Returns(GetSavedPhasesTableHeadings());

            // Act
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _savedFavoritePropertiesService.GetSavedFavoritePropertiesTableData("phase");

                // Assert
                Assert.NotNull(result);
                Assert.Equal(8, result.Headings.Count);
                Assert.Single(result.Items);
                Assert.Equal(string.Empty, result.Configuration.HeaderTemplateMessage);
            }
        }

        private static IDictionary<string, string> GetSavedPhasesTableHeadings()
        {
            return new Dictionary<string, string>
            {
                {"phasedevelopmentname", "developmen name"},
                {"phasename", "phase name"},
                {"phaselocation", "location"},
                {"phasepricerange", "price range"},
                {"phasetype", "type"},
                {"phasestatus", "status"},
                {"phasephoneno", "phone number"}
            };
        }

        #endregion

        #region SavedFavoriteProperties

        [Fact]
        public void GetSavedFavoritePropertiesTableData_UserNotLoggedInAndAndPropertyTypeProperty_ReturnsEmptyItems()
        {
            // Arrange
            var siteContext = SetFakeContext();
            SetDictionaryStructure();
            _adb2CClaimsManager.GetUserIdFromClaims(Arg.Any<IEnumerable<Claim>>()).Returns(string.Empty);
            _developmentsRepository.GetHeadings("/SavedFavoriteProperties/Properties/TableHeadings")
                .Returns(GetSavedPropertiesTableHeadings());


            // Act
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _savedFavoritePropertiesService.GetSavedFavoritePropertiesTableData("property");

                // Assert
                Assert.NotNull(result);
                Assert.Equal(8, result.Headings.Count);
                Assert.Empty(result.Items);
                Assert.NotEqual(string.Empty, result.Configuration.HeaderTemplateMessage);
            }
        }

        [Fact]
        public void GetSavedFavoritePropertiesTableData_PropertyTypeProperty_ReturnsOneProperty()
        {
            // Arrange
            var developmentId = Guid.NewGuid().ToString();
            var phaseId = Guid.NewGuid().ToString();
            var siteContext = SetFakeContext();
            SetDictionaryStructure();
            var userId = Guid.NewGuid();
            var dynamicsDevelopmentId = Guid.NewGuid().ToString("N");
            _adb2CClaimsManager.GetUserIdFromClaims(Arg.Any<IEnumerable<Claim>>()).Returns(userId.ToString());

            _savedFavoritesService.GetSavedDevelopmentsByUser(userId, "property").Returns(new List<SavedFavorites>
            {
                new SavedFavorites
                {
                    UserId = userId,
                    DynamicsDevelopmentId = dynamicsDevelopmentId,

                }
            });

            _propertiesSearchService.SearchProperties(Arg.Any<PropertiesQuery>())
                .Returns(new List<PropertyItem>
                {
                    new PropertyItem
                    {
                        ReleaseToInternet = "True",
                        DevelopmentId = developmentId,
                        PhaseId = phaseId,
                        DynamicsPropertyId = Guid.NewGuid().ToString(),
                        PropertyStatus = "Available"
                    }
                });

            _phasesSearchService.SearchPhases(Arg.Any<PhasesQuery>())
                .Returns(new List<PhaseItem>
                {
                    new PhaseItem
                    {
                        PhaseStatus = "Available",
                        PhaseName = "Phase 1",
                        DynamicsPhaseId = phaseId
                    }
                });

            _developmentsSearchService.SearchDevelopments(Arg.Any<DevelopmentsQuery>())
                .Returns(new List<DevelopmentItem>
                {
                    new DevelopmentItem
                    {
                        DevelopmentStatus = "Completed",
                        DevelopmentName = "Development 1",
                        DynamicsDevelopmentId = developmentId,
                    }
                });

            _developmentsRepository.GetHeadings("/SavedFavoriteProperties/Properties/TableHeadings")
                .Returns(GetSavedPropertiesTableHeadings());

            // Act
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _savedFavoritePropertiesService.GetSavedFavoritePropertiesTableData("property");

                // Assert
                Assert.NotNull(result);
                Assert.Equal(8, result.Headings.Count);
                Assert.Single(result.Items);
                Assert.Equal(string.Empty, result.Configuration.HeaderTemplateMessage);
            }
        }

        private static IDictionary<string, string> GetSavedPropertiesTableHeadings()
        {
            return new Dictionary<string, string>
            {
                {"propertydevelopmentname", "Developmen Name"},
                {"propertyno", "No"},
                {"propertypricerange", "Price range"},
                {"propertyphase", "Phase"},
                {"propertybedrooms", "Bedrooms"},
                {"propertytype", "Type"},
                {"propertystatus", "Status"}
            };
        }

        #endregion

        private void SetDictionaryStructure()
        {
            var dbStructure =
                new DbItem("BGTenant", new ID())
                {
                    new DbItem("GroupWebsite", new ID())
                    {
                        new DbItem("Home", new ID())
                        {
                           new DbItem("Data", new ID())
                           {
                               new DbItem("Dictionary", new ID())
                           }
                        }
                    }
                };

            _db.Add(dbStructure);
        }

        private FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary()
            {
                ["rootPath"] = "/sitecore/content",
                ["database"] = "master",
                ["dictionaryPath"] = "/sitecore/content/BGTenant/GroupWebsite/Home/Data/Dictionary"
            });
        }
    }
}
