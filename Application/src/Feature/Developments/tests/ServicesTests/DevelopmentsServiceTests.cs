using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.DevelopmentsSearchPage;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Services;
using BG.Feature.Developments.Tests.Helpers;
using BG.Foundation.BumbleBeeScSettings.Models;
using BG.Foundation.BumbleBeeScSettings.Models.SearchHistory;
using BG.Foundation.BumbleBeeScSettings.Services;
using BG.Foundation.CookiesManager.Services;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.SessionManager.Models;
using BG.Foundation.SessionManager.Services;
using NSubstitute;
using NSubstitute.ReturnsExtensions;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.SessionState;
using Xunit;

namespace BG.Feature.Developments.Tests.ServicesTests
{
    public class DevelopmentsServiceTests : IDisposable
    {
        private readonly Db _db;

        private readonly IDevelopmentsRepository _developmentsRepository;

        private readonly IPropertiesSearchService _propertiesSearchService;

        private readonly IPropertiesService _propertiesService;

        private readonly IDictionaryExtensions _dictionaryExtensions;

        private readonly ICookiesService _cookiesService;

        private readonly IBaseSearchHistoryService _baseSearchHistoryService;

        private readonly ISessionManagerService _operationStatusService;

        public DevelopmentsServiceTests()
        {
            _db = new Db();
            _developmentsRepository = Substitute.For<IDevelopmentsRepository>();
            _propertiesSearchService = Substitute.For<IPropertiesSearchService>();
            _propertiesService = Substitute.For<IPropertiesService>();
            _dictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            _cookiesService = Substitute.For<ICookiesService>();
            _baseSearchHistoryService = Substitute.For<IBaseSearchHistoryService>();
            _operationStatusService = Substitute.For<ISessionManagerService>();

            var properties = new Dictionary<string, string>() { { "flat", "Flats" }, { "car_parking", "Car parking" } };
            _dictionaryExtensions.DictionaryItems("/Types/Development").Returns(properties);
            _dictionaryExtensions.Dictionary("/DevelopmentsListViewPropertyButton", Arg.Any<string>()).Returns("View 1 property");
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

        #region GetDevelopmentById tests

        [Fact]
        public void GetDevelopmentById_DefaultList_ReturnsModel()
        {
            // Arrange
            var developmentId = ID.NewID;

            var developmentPageDb = new DbItem("Development Page", developmentId, Templates.Pages.DevelopmentPage.ID);
            _db.Add(developmentPageDb);

            var developmentPage = _db.GetItem(developmentId);
            var developmentItemStep1 = PopulateDevelopmentItemStep1();
            var developmentItemStep2 = PopulateDevelopmentItemStep2(developmentItemStep1);

            var propertyItem = new PropertyItem
            {
                PropertyPrice = 200,
                PropertyType = "Flat",
                ReleaseToInternet = "True",
                PropertyShowPrice = "True",
            };

            _developmentsRepository.GetItem(developmentId).Returns(developmentPage);
            _developmentsRepository.PopulateDevelopmentItemStep1(developmentPage).Returns(developmentItemStep1);
            _developmentsRepository.PopulateDevelopmentItemStep2(developmentItemStep1, developmentPage).Returns(developmentItemStep2);
            _developmentsRepository.GetDropLinkItem(Arg.Any<Item>(), Arg.Any<ID>()).Returns(developmentPage);
            _propertiesSearchService.SearchProperties(Arg.Any<IPropertiesQuery>()).Returns(new List<PropertyItem> { propertyItem });
            _propertiesSearchService.SearchProperties(Arg.Any<IPropertiesQuery>(), out Arg.Any<int>()).Returns(x =>
            {
                x[1] = 1;
                return new List<PropertyItem> { propertyItem };
            });
            _propertiesService.GetPropertiesPriceRange(Arg.Any<IEnumerable<PropertyItem>>(), Arg.Any<bool>()).Returns("200");

            // Act
            var developmentService = new DevelopmentsService(_developmentsRepository, _propertiesService, _propertiesSearchService, _dictionaryExtensions, _cookiesService, _baseSearchHistoryService, _operationStatusService);
            var result = developmentService.GetDevelopmentById(developmentId.ToString(), "Default", "Completed");

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.Brand);
            Assert.NotNull(result.ViewDevelopmentButton);
            Assert.NotNull(result.PreviewImage);
            Assert.NotNull(result.HomeIcon);
            Assert.NotNull(result.CurrencyIcon);
            Assert.NotNull(result.CallTracking);
            Assert.Equal(developmentItemStep1.Name, result.Name);
            Assert.Equal(developmentItemStep1.Address, result.Address);
            Assert.Equal(developmentItemStep1.ShortDescription, result.ShortDescription);
            Assert.NotEqual(string.Empty, result.ViewPropertiesButtonLabel);
            Assert.Equal("200", result.PriceRange);
            Assert.Equal("Flats", result.PropertyTypes);
        }

        [Fact]
        public void GetDevelopmentById_ForthcomingList_ReturnsModel()
        {
            // Arrange
            var developmentId = ID.NewID;

            var developmentPageDb = new DbItem("Development Page", developmentId, Templates.Pages.DevelopmentPage.ID);
            _db.Add(developmentPageDb);

            var developmentPage = _db.GetItem(developmentId);
            var developmentItemStep1 = PopulateDevelopmentItemStep1();
            var developmentItemStep2 = PopulateDevelopmentItemStep2(developmentItemStep1);

            var propertyItem = new PropertyItem
            {
                PropertyPrice = 200,
                PropertyType = "Flat",
                ReleaseToInternet = "False"
            };

            _developmentsRepository.GetItem(developmentId).Returns(developmentPage);
            _developmentsRepository.PopulateDevelopmentItemStep1(developmentPage).Returns(developmentItemStep1);
            _developmentsRepository.PopulateDevelopmentItemStep2(developmentItemStep1, developmentPage).Returns(developmentItemStep2);
            _developmentsRepository.GetDropLinkItem(Arg.Any<Item>(), Arg.Any<ID>()).Returns(developmentPage);
            _propertiesSearchService.SearchProperties(Arg.Any<IPropertiesQuery>()).Returns(new List<PropertyItem> { propertyItem });
            _propertiesService.GetPropertiesPriceRange(Arg.Any<IEnumerable<PropertyItem>>(), Arg.Any<bool>()).Returns("200");

            // Act
            var developmentService = new DevelopmentsService(_developmentsRepository, _propertiesService, _propertiesSearchService, _dictionaryExtensions, _cookiesService, _baseSearchHistoryService, _operationStatusService);
            var result = developmentService.GetDevelopmentById(developmentId.ToString(), "Forthcoming", "Forthcoming");

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.Brand);
            Assert.NotNull(result.ViewDevelopmentButton);
            Assert.NotNull(result.PreviewImage);
            Assert.NotNull(result.HomeIcon);
            Assert.NotNull(result.CurrencyIcon);
            Assert.NotNull(result.CallTracking);
            Assert.Null(result.ContactUsButton);
            Assert.Null(result.ViewPropertiesButtonLabel);
            Assert.Equal(developmentItemStep1.Name, result.Name);
            Assert.Equal(developmentItemStep1.Address, result.Address);
            Assert.Equal(developmentItemStep1.ShortDescription, result.ShortDescription);
            Assert.Equal("200", result.PriceRange);
            Assert.Equal("Flats", result.PropertyTypes);
        }

        [Fact]
        public void GetDevelopmentById_ReadyToMoveList_ReturnsModel()
        {
            // Arrange
            var developmentId = ID.NewID;

            var developmentPageDb = new DbItem("Development Page", developmentId, Templates.Pages.DevelopmentPage.ID);
            _db.Add(developmentPageDb);

            var developmentPage = _db.GetItem(developmentId);
            var developmentItemStep1 = PopulateDevelopmentItemStep1();
            var developmentItemStep2 = PopulateDevelopmentItemStep2(developmentItemStep1);

            var propertyItem = new List<PropertyItem>
            {
                new PropertyItem
                {
                    PropertyPrice = 200,
                    PropertyType = "Flat",
                    ReleaseToInternet = "True",
                    PropertyEstimatedCompletion = "Completed",
                },
                new PropertyItem
                {
                    PropertyPrice = 200,
                    PropertyType = "",
                    ReleaseToInternet = "True",
                    PropertyEstimatedCompletion = "Completed",
                },
            };

            _developmentsRepository.GetItem(developmentId).Returns(developmentPage);
            _developmentsRepository.PopulateDevelopmentItemStep1(developmentPage).Returns(developmentItemStep1);
            _developmentsRepository.PopulateDevelopmentItemStep2(developmentItemStep1, developmentPage).Returns(developmentItemStep2);
            _developmentsRepository.GetDropLinkItem(Arg.Any<Item>(), Arg.Any<ID>()).Returns(developmentPage);
            _propertiesSearchService.SearchProperties(Arg.Any<IPropertiesQuery>()).Returns(propertyItem);
            _propertiesService.GetPropertiesPriceRange(Arg.Any<IEnumerable<PropertyItem>>(), Arg.Any<bool>()).Returns("200");

            // Act
            var developmentService = new DevelopmentsService(_developmentsRepository, _propertiesService, _propertiesSearchService, _dictionaryExtensions, _cookiesService, _baseSearchHistoryService, _operationStatusService);
            var result = developmentService.GetDevelopmentById(developmentId.ToString(), "ReadyToMove", "Available");

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.Brand);
            Assert.NotNull(result.ViewDevelopmentButton);
            Assert.NotNull(result.PreviewImage);
            Assert.NotNull(result.HomeIcon);
            Assert.NotNull(result.CurrencyIcon);
            Assert.NotNull(result.CallTracking);
            Assert.Equal(string.Empty, result.ViewPropertiesButtonLabel);
            Assert.Equal(developmentItemStep1.Name, result.Name);
            Assert.Equal(developmentItemStep1.Address, result.Address);
            Assert.Equal(developmentItemStep1.ShortDescription, result.ShortDescription);
            Assert.Equal("200", result.PriceRange);
            Assert.Equal("Flats", result.PropertyTypes);
        }

        [Fact]
        public void GetDevelopmentById_HelpToBuyList_ReturnsModel()
        {
            // Arrange
            var developmentId = ID.NewID;

            var developmentPageDb = new DbItem("Development Page", developmentId, Templates.Pages.DevelopmentPage.ID);
            _db.Add(developmentPageDb);

            var developmentPage = _db.GetItem(developmentId);
            var developmentItemStep1 = PopulateDevelopmentItemStep1();
            var developmentItemStep2 = PopulateDevelopmentItemStep2(developmentItemStep1);

            var propertyItem = new List<PropertyItem>
            {
                new PropertyItem
                {
                    PropertyPrice = 200,
                    PropertyType = "Flat",
                    ReleaseToInternet = "True",
                    PropertyEstimatedCompletion = "Completed",
                },
                new PropertyItem
                {
                    PropertyPrice = 200,
                    PropertyType = "",
                    ReleaseToInternet = "True",
                    PropertyEstimatedCompletion = "Completed",
                },
            };

            _developmentsRepository.GetItem(developmentId).Returns(developmentPage);
            _developmentsRepository.PopulateDevelopmentItemStep1(developmentPage).Returns(developmentItemStep1);
            _developmentsRepository.PopulateDevelopmentItemStep2(developmentItemStep1, developmentPage).Returns(developmentItemStep2);
            _developmentsRepository.GetDropLinkItem(Arg.Any<Item>(), Arg.Any<ID>()).Returns(developmentPage);
            _propertiesSearchService.SearchProperties(Arg.Any<IPropertiesQuery>()).Returns(propertyItem);
            _propertiesService.GetPropertiesPriceRange(Arg.Any<IEnumerable<PropertyItem>>(), Arg.Any<bool>()).Returns("200");

            // Act
            var developmentService = new DevelopmentsService(_developmentsRepository, _propertiesService, _propertiesSearchService, _dictionaryExtensions, _cookiesService, _baseSearchHistoryService, _operationStatusService);
            var result = developmentService.GetDevelopmentById(developmentId.ToString(), "HelpToBuy", "Available");

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.Brand);
            Assert.NotNull(result.ViewDevelopmentButton);
            Assert.NotNull(result.PreviewImage);
            Assert.NotNull(result.HomeIcon);
            Assert.NotNull(result.CurrencyIcon);
            Assert.NotNull(result.CallTracking);
            Assert.Equal(string.Empty, result.ViewPropertiesButtonLabel);
            Assert.Equal(developmentItemStep1.Name, result.Name);
            Assert.Equal(developmentItemStep1.Address, result.Address);
            Assert.Equal(developmentItemStep1.ShortDescription, result.ShortDescription);
            Assert.Equal("200", result.PriceRange);
            Assert.Equal("Flats", result.PropertyTypes);
        }

        [Fact]
        public void GetDevelopmentById_SearchPropertiesNull_ReturnsModel()
        {
            // Arrange
            var developmentId = ID.NewID;

            var developmentPageDb = new DbItem("Development Page", developmentId, Templates.Pages.DevelopmentPage.ID);
            _db.Add(developmentPageDb);

            var developmentPage = _db.GetItem(developmentId);
            var developmentItemStep1 = PopulateDevelopmentItemStep1();
            var developmentItemStep2 = PopulateDevelopmentItemStep2(developmentItemStep1);

            _developmentsRepository.GetItem(developmentId).Returns(developmentPage);
            _developmentsRepository.PopulateDevelopmentItemStep1(developmentPage).Returns(developmentItemStep1);
            _developmentsRepository.PopulateDevelopmentItemStep2(developmentItemStep1, developmentPage).Returns(developmentItemStep2);
            _developmentsRepository.GetDropLinkItem(Arg.Any<Item>(), Arg.Any<ID>()).Returns(developmentPage);
            _propertiesSearchService.SearchProperties(Arg.Any<IPropertiesQuery>()).ReturnsNull();
            _propertiesService.GetPropertiesPriceRange(Arg.Any<IEnumerable<PropertyItem>>(), Arg.Any<bool>()).Returns("200");

            // Act
            var developmentService = new DevelopmentsService(_developmentsRepository, _propertiesService, _propertiesSearchService, _dictionaryExtensions, _cookiesService, _baseSearchHistoryService, _operationStatusService);
            var result = developmentService.GetDevelopmentById(developmentId.ToString(), "Default", "Forthcoming");

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.Brand);
            Assert.NotNull(result.ViewDevelopmentButton);
            Assert.NotNull(result.PreviewImage);
            Assert.NotNull(result.HomeIcon);
            Assert.NotNull(result.CurrencyIcon);
            Assert.NotNull(result.CallTracking);
            Assert.Equal(string.Empty, result.ViewPropertiesButtonLabel);
            Assert.Equal(developmentItemStep1.Name, result.Name);
            Assert.Equal(developmentItemStep1.Address, result.Address);
            Assert.Equal(developmentItemStep1.ShortDescription, result.ShortDescription);
            Assert.Equal("200", result.PriceRange);
            Assert.Empty(result.PropertyTypes);
        }

        [Fact]
        public void GetDevelopmentById_NullDevelopmentId_ReturnsNull()
        {
            // Act
            var developmentService = new DevelopmentsService(_developmentsRepository, _propertiesService, _propertiesSearchService, _dictionaryExtensions, _cookiesService, _baseSearchHistoryService, _operationStatusService);
            var result = developmentService.GetDevelopmentById(null, "Default", "Completed");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetDevelopmentById_NotExistingDevelopment_ReturnsNull()
        {
            // Arrange
            var developmentId = ID.NewID;

            // Act
            var developmentService = new DevelopmentsService(_developmentsRepository, _propertiesService, _propertiesSearchService, _dictionaryExtensions, _cookiesService, _baseSearchHistoryService, _operationStatusService);
            var result = developmentService.GetDevelopmentById(developmentId.ToString(), "Default", "Completed");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetDevelopmentById_IncorrectDevelopmentId_ReturnsNull()
        {
            // Arrange
            var developmentId = ID.NewID;

            var developmentPageDb = new DbItem("Development Page", developmentId, Templates.Pages.PhasePage.ID);
            _db.Add(developmentPageDb);

            var developmentPage = _db.GetItem(developmentId);
            _developmentsRepository.GetItem(developmentId).Returns(developmentPage);

            // Act
            var developmentService = new DevelopmentsService(_developmentsRepository, _propertiesService, _propertiesSearchService, _dictionaryExtensions, _cookiesService, _baseSearchHistoryService, _operationStatusService);
            var result = developmentService.GetDevelopmentById(developmentId.ToString(), "Default", "Completed");

            // Assert
            Assert.Null(result);
        }

        private DevelopmentItem PopulateDevelopmentItemStep1()
        {
            return new DevelopmentItem
            {
                Name = "Development Page",
                Address = "Address",
                ShortDescription = "Short description",
                Brand = new DevelopmentBrand(),
                ViewDevelopmentButton = new Button(),
                PreviewImage = new Image()
            };
        }

        private DevelopmentItem PopulateDevelopmentItemStep2(DevelopmentItem developmentItem)
        {
            developmentItem.HomeIcon = new Image();
            developmentItem.CurrencyIcon = new Image();
            developmentItem.CallTracking = new CallTracking();

            return developmentItem;
        }

        #endregion GetDevelopmentById tests

        #region GetCommercialUnitById Tests

        [Fact]
        public void GetCommercialUnitById_Default_ReturnsModel()
        {
            // Arrange
            var commercialUnitId = ID.NewID;

            var commercialUnitPageDb = new DbItem("CommercialUnit Page", commercialUnitId, Templates.Pages.CommercialUnitPage.ID);
            _db.Add(commercialUnitPageDb);

            var commercialUnitItem = new CommercialUnitItem
            {
                Name = "CommercialUnit Page",
                Address = "Address",
                HomeIcon = new Image(),
                CommercialUnitsTypes = "Retail",
                ShortDescription = "Short description",
                ViewCommercialUnitsButton = new Button(),
                ContactUsButton = new Button(),
                PreviewImage = new Image(),
                Brand = new DevelopmentBrand()
            };

            var commercialUnitPage = _db.GetItem(commercialUnitId);
            _developmentsRepository.GetItem(commercialUnitId).Returns(commercialUnitPage);
            _developmentsRepository.PopulateCommercialUnitItemDetails(commercialUnitPage).Returns(commercialUnitItem);

            // Act
            var developmentService = new DevelopmentsService(_developmentsRepository, _propertiesService, _propertiesSearchService, _dictionaryExtensions, _cookiesService, _baseSearchHistoryService, _operationStatusService);
            var result = developmentService.GetCommercialUnitById(commercialUnitId.ToString());

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.HomeIcon);
            Assert.NotNull(result.ViewCommercialUnitsButton);
            Assert.NotNull(result.ContactUsButton);
            Assert.NotNull(result.PreviewImage);
            Assert.NotNull(result.Brand);
            Assert.Equal(commercialUnitItem.Name, result.Name);
            Assert.Equal(commercialUnitItem.Address, result.Address);
            Assert.Equal(commercialUnitItem.CommercialUnitsTypes, result.CommercialUnitsTypes);
            Assert.Equal(commercialUnitItem.ShortDescription, result.ShortDescription);
        }

        [Fact]
        public void GetCommercialUnitById_NullCommercialUnitId_ReturnsNull()
        {
            // Act
            var developmentService = new DevelopmentsService(_developmentsRepository, _propertiesService, _propertiesSearchService, _dictionaryExtensions, _cookiesService, _baseSearchHistoryService, _operationStatusService);
            var result = developmentService.GetCommercialUnitById(null);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetCommercialUnitById_NotExistingCommercialUnit_ReturnsNull()
        {
            // Arrange
            var commercialUnitId = ID.NewID;

            // Act
            var developmentService = new DevelopmentsService(_developmentsRepository, _propertiesService, _propertiesSearchService, _dictionaryExtensions, _cookiesService, _baseSearchHistoryService, _operationStatusService);
            var result = developmentService.GetCommercialUnitById(commercialUnitId.ToString());

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetCommercialUnitById_IncorrectCommercialUnit_ReturnsNull()
        {
            // Arrange
            var commercialUnitId = ID.NewID;

            var commercialUnitPageDb = new DbItem("CommercialUnit Page", commercialUnitId, Templates.Pages.CommercialUnitPage.ID);
            _db.Add(commercialUnitPageDb);

            var commercialUnitPage = _db.GetItem(commercialUnitId);
            _developmentsRepository.GetItem(commercialUnitId).Returns(commercialUnitPage);

            // Act
            var developmentService = new DevelopmentsService(_developmentsRepository, _propertiesService, _propertiesSearchService, _dictionaryExtensions, _cookiesService, _baseSearchHistoryService, _operationStatusService);
            var result = developmentService.GetCommercialUnitById(commercialUnitId.ToString());

            // Assert
            Assert.Null(result);
        }

        #endregion GetCommercialUnitById Tests

        #region DevelopmentsSearchBar

        [Fact]
        public void GetDevelopmentsSearchBar_Default_ReturnsModel()
        {
            // Arrange
            var dbDataSourceItem = new DbItem("Item", ID.NewID, Templates.DevelopmentsSearchBar.ID);
            _db.Add(dbDataSourceItem);

            var dbFilterFolderItem = DevelopmentsHelper.SetSearchBarFilters();
            _db.Add(dbFilterFolderItem);

            var filterFolderItem = _db.GetItem(dbFilterFolderItem.ID);
            var dataSourceItem = _db.GetItem(dbDataSourceItem.ID);

            _developmentsRepository.GetRenderingDataSourceItem().Returns(dataSourceItem);
            _developmentsRepository.GetSearchBarFilters("/sitecore/content/Bedrooms").ReturnsForAnyArgs(filterFolderItem.GetChildren());

            var propertiesSearchService = Substitute.For<IPropertiesSearchService>();
            var dictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            var propertiesService = Substitute.For<IPropertiesService>();

            var filterItemsCount = filterFolderItem.GetChildren().Count;

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var developmentsSearchBarService = new DevelopmentsService(_developmentsRepository, propertiesService, propertiesSearchService, dictionaryExtensions, _cookiesService, _baseSearchHistoryService, _operationStatusService);

                // Act
                var result = developmentsSearchBarService.GetDevelopmentsSearchBar();

                // Assert
                Assert.Equal(dataSourceItem.ID, result.SearchBarItem.ID);
                Assert.Equal(filterItemsCount, result.Bedrooms.Count());
                Assert.Equal(filterItemsCount, result.Prices.Count());
            }
        }

        [Fact]
        public void GetDevelopmentsSearchResultItems_Default_ReturnsModel()
        {
            // Arrange
            var dbDataSourceItem = new DbItem("Item", ID.NewID, Templates.SearchResultsPage.ID);
            _db.Add(dbDataSourceItem);

            var dbFilterFolderItem = DevelopmentsHelper.SetSearchBarFilters();
            _db.Add(dbFilterFolderItem);

            var filterFolderItem = _db.GetItem(dbFilterFolderItem.ID);
            var dataSourceItem = _db.GetItem(dbDataSourceItem.ID);

            _developmentsRepository.GetRenderingDataSourceItem().Returns(dataSourceItem);
            _developmentsRepository.GetSearchBarFilters("/sitecore/content/Bedrooms").ReturnsForAnyArgs(filterFolderItem.GetChildren());

            var propertiesSearchService = Substitute.For<IPropertiesSearchService>();
            var dictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            var propertiesService = Substitute.For<IPropertiesService>();

            var filterItemsCount = filterFolderItem.GetChildren().Count;

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var developmentsSearchBarService = new DevelopmentsService(_developmentsRepository, propertiesService, propertiesSearchService, dictionaryExtensions, _cookiesService, _baseSearchHistoryService, _operationStatusService);

                // Act
                var result = developmentsSearchBarService.GetDevelopmentsSearchResultItems();

                // Assert
                Assert.Equal(dataSourceItem.ID, result.SearchResultsItem.ID);
                Assert.Equal(filterItemsCount, result.Bedrooms.Count());
                Assert.Equal(filterItemsCount, result.Prices.Count());
            }
        }

        [Fact]
        public void GetDevelopmentsMapPinIcons_Default_ReturnsValue()
        {
            _db.Configuration.Settings[Constants.SearchResultsPins.DevelopmentsSearchResultsPins] = "/sitecore/content/Item";
            _developmentsRepository.GetMapPinIcons("/sitecore/content/Item").Returns(new DevelopmentsConfiguration());

            var developmentService = new DevelopmentsService(_developmentsRepository, _propertiesService, _propertiesSearchService, _dictionaryExtensions, _cookiesService, _baseSearchHistoryService, _operationStatusService);
            var result = developmentService.GetDevelopmentsMapPinIcons();

            Assert.NotNull(result);
        }

        [Fact]
        public void SetFeedbackMessageSession_IsPositive_NoValue()
        {
            //Arrange
            SetFakeHttpContext();

            var model = new OperationStatus
            {
                Message = "Your operation was successful",
                Status = Foundation.SessionManager.Constants.StatusMessages.Success
            };

            _operationStatusService.GetPositiveMessage().Returns("Your operation was successful");

            _operationStatusService.WhenForAnyArgs(x => x.SetFeedbackMessageSession())
                .Do(x => HttpContext.Current.Session.Add(Foundation.SessionManager.Constants.SessionKeys.OperationStatusKey, model));
            //Act
            var developmentService = new DevelopmentsService(_developmentsRepository, _propertiesService, _propertiesSearchService, _dictionaryExtensions, _cookiesService, _baseSearchHistoryService, _operationStatusService);
            developmentService.SetFeedbackMessageSession();

            var sessionValue = (OperationStatus)HttpContext.Current.Session[Foundation.SessionManager.Constants.SessionKeys.OperationStatusKey];

            //Assert
            Assert.NotNull(sessionValue);
            Assert.Equal(Foundation.SessionManager.Constants.StatusMessages.Success, sessionValue.Status);
        }

        [Fact]
        public void SetFeedbackMessageSession_IsNotPositive_NoValue()
        {
            //Arrange
            SetFakeHttpContext();

            var model = new OperationStatus
            {
                Message = "Your operation was not successful",
                Status = Foundation.SessionManager.Constants.StatusMessages.Failure
            };

            _operationStatusService.GetPositiveMessage().Returns("Your operation was not successful");
            _operationStatusService.WhenForAnyArgs(x => x.SetFeedbackMessageSession(false))
                .Do(x => HttpContext.Current.Session.Add(Foundation.SessionManager.Constants.SessionKeys.OperationStatusKey, model));
            //Act
            var developmentService = new DevelopmentsService(_developmentsRepository, _propertiesService, _propertiesSearchService, _dictionaryExtensions, _cookiesService, _baseSearchHistoryService, _operationStatusService);
            developmentService.SetFeedbackMessageSession(false);

            var sessionValue = (OperationStatus)HttpContext.Current.Session[Foundation.SessionManager.Constants.SessionKeys.OperationStatusKey];

            //Assert
            Assert.NotNull(sessionValue);
            Assert.Equal(Foundation.SessionManager.Constants.StatusMessages.Failure, sessionValue.Status);
        }

        #endregion DevelopmentsSearchBar

        #region SearchHistory

        [Theory]
        [InlineData("i65W8kxRsjLUUQpOTSxKznBJLElVslIysFRwSU1OzU1KLVIwMjAyUILJBxRlJoMUIAnkF6QWlVSGVBaAxN1yEkvgck6pKUX5+bnFyOp98pMTSzLz84BiPvl5Kfl5Ogqueek5iXkpSrWxAA==")]
        [InlineData("")]
        public void AddToSearchHistory_Default_ReturnsNotNull(string cookieValue)
        {
            //arrange
            const string newCookieValue = "i65W8kxRsjLUUQpOTSxKznBJLElVslIysFRwSU1OzU1KLVIwMjAyUILJBxRlJoMUIAnkF6QWlVSGVBaAxN1yEkvgck6pKUX5+bnFyOp98pMTSzLz84BiPvl5Kfl5Ogqueek5iXkpSrWxAA==";
            var developmentService = new DevelopmentsService(_developmentsRepository, _propertiesService, _propertiesSearchService, _dictionaryExtensions, _cookiesService, _baseSearchHistoryService, _operationStatusService);

            const string location = "London, England";
            const string price = "All";
            const string type = "Flat";
            const string bedrooms = "All";

            var cookieParams = new SearchHistoryParams
            {
                SearchLocation = location,
                SearchPrice = price,
                SearchPropertyType = type,
                SearchBedrooms = bedrooms,
                SearchDate = DateTime.Now.ToString(Constants.SearchHistory.SearchHistoryFormatDate)
            };
            var searchHistoryModel = new SearchHistory { cookieParams };

            var bgCookie = new HttpCookie(Foundation.CookiesManager.Constants.CookieSettings.SearchHistoryCookieName, cookieValue)
            {
                Domain = "/",
                Expires = DateTime.Now.AddDays(2),
                Name = Foundation.CookiesManager.Constants.CookieSettings.SearchHistoryCookieName,
                HttpOnly = true,
                Secure = true
            };

            _baseSearchHistoryService.GetEncoded(searchHistoryModel)
                .Returns(string.IsNullOrWhiteSpace(cookieValue) ? newCookieValue : cookieValue);

            _cookiesService.GetCookieValue(bgCookie.Name)
                .Returns(string.IsNullOrWhiteSpace(cookieValue) ? newCookieValue : cookieValue);

            developmentService.AddToSearchHistory(location, price, type, bedrooms);

            //act

            var result = _cookiesService.GetCookieValue(bgCookie.Name);
            //assert
            Assert.NotNull(result);
        }

        #endregion SearchHistory

        #region IsDevelopmentCompleted tests

        [Fact]
        public void IsDevelopmentCompleted_DevelopmentNotCompleted_ReturnsFalse()
        {
            //Arrange
            var siteContext = SetFakeContext();

            var dbDevItem = new DbItem("Development Page", ID.NewID, Templates.Pages.DevelopmentPage.ID)
            {
                new DbField("Completed", Templates.Pages.DevelopmentPage.Fields.Completed)
                {
                    Value = "0"
                }
            };

            _db.Add(dbDevItem);
            var devItem = _db.GetItem(dbDevItem.ID);

            using (new SiteContextSwitcher(siteContext))
            {
                //Act
                Context.Item = devItem;

                var developmentService = new DevelopmentsService(_developmentsRepository, _propertiesService, _propertiesSearchService, _dictionaryExtensions, _cookiesService, _baseSearchHistoryService, _operationStatusService);
                var isCompleted = developmentService.IsDevelopmentCompleted();

                //Assert
                Assert.False(isCompleted);
            }
        }

        [Fact]
        public void IsDevelopmentCompleted_DevelopmentCompleted_ReturnsTrue()
        {
            //Arrange
            var siteContext = SetFakeContext();

            var dbDevItem = new DbItem("Development Page", ID.NewID, Templates.Pages.DevelopmentPage.ID)
            {
                new DbField("Completed", Templates.Pages.DevelopmentPage.Fields.Completed)
                {
                    Value = "1"
                }
            };

            _db.Add(dbDevItem);
            var devItem = _db.GetItem(dbDevItem.ID);

            using (new SiteContextSwitcher(siteContext))
            {
                //Act
                Context.Item = devItem;

                var developmentService = new DevelopmentsService(_developmentsRepository, _propertiesService, _propertiesSearchService, _dictionaryExtensions, _cookiesService, _baseSearchHistoryService, _operationStatusService);
                var isCompleted = developmentService.IsDevelopmentCompleted();

                //Assert
                Assert.True(isCompleted);
            }
        }

        [Fact]
        public void IsDevelopmentCompleted_PhaseWithDevelopmentNotCompleted_ReturnsFalse()
        {
            //Arrange
            var siteContext = SetFakeContext();

            var phasePageId = ID.NewID;
            var dbDevItem = new DbItem("Development Page", ID.NewID, Templates.Pages.DevelopmentPage.ID)
            {
                new DbField("Completed", Templates.Pages.DevelopmentPage.Fields.Completed)
                {
                    Value = "0"
                },
                new DbItem("Phase Page", phasePageId, Templates.Pages.PhasePage.ID)
            };

            _db.Add(dbDevItem);
            var phasePage = _db.GetItem(phasePageId);

            using (new SiteContextSwitcher(siteContext))
            {
                //Act
                Context.Item = phasePage;

                var developmentService = new DevelopmentsService(_developmentsRepository, _propertiesService, _propertiesSearchService, _dictionaryExtensions, _cookiesService, _baseSearchHistoryService, _operationStatusService);
                var isCompleted = developmentService.IsDevelopmentCompleted();

                //Assert
                Assert.False(isCompleted);
            }
        }

        [Fact]
        public void IsDevelopmentCompleted_PhaseWithDevelopmentCompleted_ReturnsTrue()
        {
            //Arrange
            var siteContext = SetFakeContext();

            var phasePageId = ID.NewID;
            var dbDevItem = new DbItem("Development Page", ID.NewID, Templates.Pages.DevelopmentPage.ID)
            {
                new DbField("Completed", Templates.Pages.DevelopmentPage.Fields.Completed)
                {
                    Value = "1"
                },
                new DbItem("Phase Page", phasePageId, Templates.Pages.PhasePage.ID)
            };

            _db.Add(dbDevItem);
            var phasePage = _db.GetItem(phasePageId);

            using (new SiteContextSwitcher(siteContext))
            {
                //Act
                Context.Item = phasePage;

                var developmentService = new DevelopmentsService(_developmentsRepository, _propertiesService, _propertiesSearchService, _dictionaryExtensions, _cookiesService, _baseSearchHistoryService, _operationStatusService);
                var isCompleted = developmentService.IsDevelopmentCompleted();

                //Assert
                Assert.True(isCompleted);
            }
        }

        [Fact]
        public void IsDevelopmentCompleted_MissingCompletedField_ReturnsFalse()
        {
            //Arrange
            var siteContext = SetFakeContext();

            var dbDevItem = new DbItem("Development Page", ID.NewID, Templates.Pages.DevelopmentPage.ID);
            _db.Add(dbDevItem);
            var devItem = _db.GetItem(dbDevItem.ID);

            using (new SiteContextSwitcher(siteContext))
            {
                //Act
                Context.Item = devItem;

                var developmentService = new DevelopmentsService(_developmentsRepository, _propertiesService, _propertiesSearchService, _dictionaryExtensions, _cookiesService, _baseSearchHistoryService, _operationStatusService);
                var isCompleted = developmentService.IsDevelopmentCompleted();

                //Assert
                Assert.False(isCompleted);
            }
        }

        #endregion IsDevelopmentCompleted tests

        #region GetMarketingTrackingData

        [Theory]
        [InlineData(Constants.SiteSettings.MarketingSiteSettings.PortfolioRequestConfirmationEmail)]
        [InlineData(Constants.SiteSettings.MarketingSiteSettings.RegisterInterestConfirmationEmail)]
        [InlineData(Constants.SiteSettings.MarketingSiteSettings.SavedSearchResultsEmail)]
        [InlineData(Constants.SiteSettings.MarketingSiteSettings.StGeorgeLandingPageConfirmationEmail)]
        public void GetMarketingTrackingData_ReturnsValues_Positive(string marketingTrackingId)
        {
            //Arrange
            DevelopmentsHelper.SetMarketingUTMValues(_db);

            var marketingTrackingItem = _db.GetItem(new ID(marketingTrackingId));
            _developmentsRepository.GetMarketingTrackingItem(new ID(marketingTrackingId)).Returns(marketingTrackingItem);

            var marketingTrackingItemData = _db.GetItem(new ID(marketingTrackingId)).Fields[Templates.MarketingSiteSettings.SettingItemEmailTracking.Fields.Value].Value;
            _developmentsRepository.GetMarketingTrackingValues(marketingTrackingItem).Returns(marketingTrackingItemData);

            //Act
            var expected = marketingTrackingItemData.Replace('|', '&');
            if (marketingTrackingId == Constants.SiteSettings.MarketingSiteSettings.SavedSearchResultsEmail)
            {
                expected = expected + Constants.EmailNotification.Tokens.MarketingEmailSubjectLine;
            }

            var developmentService = new DevelopmentsService(
                                                            _developmentsRepository,
                                                            _propertiesService,
                                                            _propertiesSearchService,
                                                            _dictionaryExtensions,
                                                            _cookiesService,
                                                            _baseSearchHistoryService,
                                                            _operationStatusService
                                                    );
            var actual = developmentService.GetMarketingTrackingData(new ID(marketingTrackingId));

            //Assert
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData(Constants.SiteSettings.MarketingSiteSettings.PortfolioRequestConfirmationForm)]
        [InlineData(Constants.SiteSettings.MarketingSiteSettings.RegisterInterestConfirmationForm)]
        [InlineData(Constants.SiteSettings.MarketingSiteSettings.StGeorgeLandingPageConfirmationForm)]
        public void GetMarketingTrackingItem_ReturnsValues_Positive(string formContextControl)
        {
            //Arrange
            DevelopmentsHelper.SetMarketingUTMValues(_db);

            var developmentService = new DevelopmentsService(
                                                _developmentsRepository,
                                                _propertiesService,
                                                _propertiesSearchService,
                                                _dictionaryExtensions,
                                                _cookiesService,
                                                _baseSearchHistoryService,
                                                _operationStatusService
                                        );

            //Act
            var actual = developmentService.GetMarketingTrackingItem(DevelopmentsHelper.SetFormContext(formContextControl));

            Item expected = null;
            switch (formContextControl)
            {
                case Constants.SiteSettings.MarketingSiteSettings.PortfolioRequestConfirmationForm:
                    expected = _db.GetItem(Templates.MarketingSiteSettings.EmailTrackingFolder.EmailTrackingValues.PortfolioRequestConfirmationEmail);
                    break;

                case Constants.SiteSettings.MarketingSiteSettings.RegisterInterestConfirmationForm:
                    expected = _db.GetItem(Templates.MarketingSiteSettings.EmailTrackingFolder.EmailTrackingValues.RegisterInterestConfirmationEmail);
                    break;

                case Constants.SiteSettings.MarketingSiteSettings.StGeorgeLandingPageConfirmationForm:
                    expected = _db.GetItem(Templates.MarketingSiteSettings.EmailTrackingFolder.EmailTrackingValues.StGeorgeLandingPageConfirmationEmail);
                    break;
            }

            //Assert
            Assert.Equal(expected.ID, actual.ID);
        }

        [Fact]
        public void GetMarketingTrackingData_ReturnsEmpty_Negative()
        {
            //Arrange
            DevelopmentsHelper.SetMarketingUTMValues(_db);

            //Act
            var expected = string.Empty;
            var developmentService = new DevelopmentsService(
                                                            _developmentsRepository,
                                                            _propertiesService,
                                                            _propertiesSearchService,
                                                            _dictionaryExtensions,
                                                            _cookiesService,
                                                            _baseSearchHistoryService,
                                                            _operationStatusService
                                                        );
            var actual = developmentService.GetMarketingTrackingData(new ID());

            //Assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void GetMarketingTrackingItem_ReturnsNull_Negative()
        {
            // Arrange
            DevelopmentsHelper.SetMarketingUTMValues(_db);

            var developmentService = new DevelopmentsService(
                                    _developmentsRepository,
                                    _propertiesService,
                                    _propertiesSearchService,
                                    _dictionaryExtensions,
                                    _cookiesService,
                                    _baseSearchHistoryService,
                                    _operationStatusService
                            );

            //Act
            var actual = developmentService.GetMarketingTrackingItem(DevelopmentsHelper.SetFormContext(Guid.NewGuid().ToString()));

            // Assert
            Assert.Null(actual);
        }

        #endregion GetMarketingTrackingData

        private static FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary
            {
                ["rootPath"] = "/sitecore/content",
                ["database"] = "master"
            });
        }

        private static void SetFakeHttpContext()
        {
            var httpRequest = new HttpRequest("", "http://localhost/", "");
            var httpResponse = new HttpResponse(new StringWriter());

            var fakeContext = new HttpContext(httpRequest, httpResponse);
            var sessionContainer =
                new HttpSessionStateContainer("id",
                    new SessionStateItemCollection(),
                    new HttpStaticObjectsCollection(),
                    10,
                    true,
                    HttpCookieMode.AutoDetect,
                    SessionStateMode.InProc,
                    false);
            fakeContext.Items["AspSession"] =
                typeof(HttpSessionState)
                    .GetConstructor(
                        BindingFlags.NonPublic | BindingFlags.Instance,
                        null,
                        CallingConventions.Standard,
                        new[] { typeof(HttpSessionStateContainer) },
                        null)
                    ?.Invoke(new object[] { sessionContainer });

            HttpContext.Current = fakeContext;
        }
    }
}