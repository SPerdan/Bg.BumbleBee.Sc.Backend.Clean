using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.DynamicsPhasesSearch;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Services;
using BG.Feature.Developments.Tests.Helpers;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Common.Services;
using BG.Foundation.Dictionary.Helpers;
using NSubstitute;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Layouts;
using Sitecore.Sites;
using Sitecore.Web.UI.HtmlControls;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BG.Feature.Developments.Tests.ServicesTests
{
    public class PropertiesServiceTests : IDisposable
    {
        private readonly Db _db;

        private readonly FakeSiteContext _siteContext;

        private readonly IDevelopmentsRepository _developmentsRepository;

        private readonly IDictionaryExtensions _dictionaryExtensions;

        private readonly IDynamicsPhasesSearchService _dynamicsPhasesSearchService;

        private readonly IPropertiesSearchService _propertiesSearchService;

        private readonly IPropertiesCommonService _propertiesCommonService;

        private readonly PropertiesService _propertiesService;

        public PropertiesServiceTests()
        {
            _db = new Db();
            _db.Configuration.Settings[Constants.Property.ReservedStatus] = "Reserved";
            _db.Configuration.Settings[Constants.DevelopmentStatus.ReadyToMove] = "ReadyToMove";
            _dictionaryExtensions = new DictionaryExtensions();
            _siteContext = SetFakeContext("en-GB");

            var substituteDictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            substituteDictionaryExtensions.Dictionary(Arg.Any<string>(), Arg.Any<string>()).Returns("Prices not released");

            var substituteMediaItemExtensions = Substitute.For<IMediaItemExtensions>();
            substituteMediaItemExtensions.GetImageUrl(Arg.Any<Item>(), Arg.Any<ID>()).Returns("Test");

            _developmentsRepository = Substitute.For<IDevelopmentsRepository>();

            _dynamicsPhasesSearchService = Substitute.For<IDynamicsPhasesSearchService>();
            substituteDictionaryExtensions.Dictionary(Arg.Any<string>(), Arg.Any<string>()).Returns("Test");
            substituteDictionaryExtensions.Dictionary("/NoPropertiesMessage", Arg.Any<string>()).Returns("No properties available");
            substituteDictionaryExtensions.Dictionary(Arg.Any<string>(), Arg.Any<string>()).Returns("Prices not released");

            var heading = new Dictionary<string, string>() { { "propertynumber", "no." },
                { "propertynoofbedrooms", "bedroom(s)" },
                { "propertyprice", "price" },
                { "propertystyle", "design type" },
                { "propertytype", "type" },
                { "phaseid", "phase" },
                { "propertyestimatedcompletion", "est. completion" },
                { "Propertysquarefootage", "square footage" },
                { "propertyfloor", "floor" },
                { "propertystatus", "status" }
            };

            var properties = new Dictionary<string, string>() { { "apartment", "Apartments" }, { "car_parking", "Car parking" } };

            substituteDictionaryExtensions.DictionaryItems("/Types/Development").Returns(properties);

            _developmentsRepository.GetHeadings("/TableColumnsName/Properties").Returns(heading);
            _propertiesSearchService = Substitute.For<IPropertiesSearchService>();
            _propertiesCommonService = Substitute.For<IPropertiesCommonService>();
            _propertiesCommonService.GetPropertyHeader(Arg.Any<Item>()).ReturnsForAnyArgs(new List<Item>());
            _propertiesService = new PropertiesService(_developmentsRepository, substituteDictionaryExtensions, _dynamicsPhasesSearchService, _propertiesSearchService, _propertiesCommonService);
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

        #region GetTradingStandardsInformation tests

        [Fact]
        public void GetTradingStandardsInformation_Freehold_Default_ReturnsData()
        {
            // Arrange
            var propertyId = new DbItem("Item", ID.NewID);
            _db.Add(propertyId);

            var propertyDbItem = new DbItem("Property Item", ID.NewID, Templates.DynamicsData.Property.ID);
            _db.Add(propertyDbItem);

            var propertyItem = _db.GetItem(propertyDbItem.ID);
            var propertyEnergyEfficiencyRating = GetPropertyEnergyEfficiencyRatingData();

            var propertyTradingStandardsInformation = new List<PropertyTradingStandardsInformation>() {
                GetFreeholdPropertyData()
            }.AsEnumerable();

            var item = _db.GetItem(propertyId.ID);

            // Substitute methods from repository
            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();
            substituteDevelopmentsRepository.GetItem(propertyId.ID).Returns(x => propertyItem);
            substituteDevelopmentsRepository.GetPropertyEnergyEfficiencyRatingData(Arg.Any<string>(), Arg.Any<Item>())
                .Returns(propertyEnergyEfficiencyRating);

            var substitutePropertiesSearchService = Substitute.For<IPropertiesSearchService>();
            substitutePropertiesSearchService.GetPropertyTradingStandardsInformation(Arg.Any<PropertyTradingStandardsQuery>())
                .Returns(propertyTradingStandardsInformation);

            var propertiesService = new PropertiesService(substituteDevelopmentsRepository, _dictionaryExtensions, _dynamicsPhasesSearchService, substitutePropertiesSearchService, _propertiesCommonService);

            var siteContext = SetFakeContext("en-GB");
            DevelopmentsHelper.SetDefaultStructure(_db);
            SetDictionaryStructure();
            using (new SiteContextSwitcher(siteContext))
            {
                Sitecore.Context.Item = item;

                // Act
                var result = propertiesService.GetTradingStandardsInformation(propertyId.ID, Sitecore.Context.Item);

                // Assert
                Assert.NotNull(result);

                Assert.Single(result.TSPresentationSections.TenureData);
                Assert.Equal(2, result.TSPresentationSections.CouncilData.Count);
                Assert.Equal(4, result.TSPresentationSections.ServiceChargeData.Count);

                Assert.Equal("A", result.TSPropertyEERPresentation.BandName);
                Assert.Equal("red", result.TSPropertyEERPresentation.BandColor);
                Assert.Equal("1-10", result.TSPropertyEERPresentation.BandRange);
                Assert.Equal("20", result.TSPropertyEERPresentation.CurrentEnergyEfficiencyRate);
                Assert.Equal("Test description", result.TSPropertyEERPresentation.Description);
            }
        }

        [Fact]
        public void GetTradingStandardsInformation_Leasehold_Default_ReturnsData()
        {
            // Arrange
            var propertyId = new DbItem("Item", ID.NewID);
            _db.Add(propertyId);

            var propertyDbItem = new DbItem("Property Item", ID.NewID, Templates.DynamicsData.Property.ID);
            _db.Add(propertyDbItem);

            var propertyItem = _db.GetItem(propertyDbItem.ID);
            var propertyEnergyEfficiencyRating = GetPropertyEnergyEfficiencyRatingData();

            var propertyTradingStandardsInformation = new List<PropertyTradingStandardsInformation>() {
                GetLeaseholdPropertyData()
            }.AsEnumerable();

            var item = _db.GetItem(propertyId.ID);

            // Substitute methods from repository
            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();
            substituteDevelopmentsRepository.GetItem(propertyId.ID).Returns(x => propertyItem);
            substituteDevelopmentsRepository.GetPropertyEnergyEfficiencyRatingData(Arg.Any<string>(), Arg.Any<Item>())
                .Returns(propertyEnergyEfficiencyRating);

            var substitutePropertiesSearchService = Substitute.For<IPropertiesSearchService>();
            substitutePropertiesSearchService.GetPropertyTradingStandardsInformation(Arg.Any<PropertyTradingStandardsQuery>())
                .Returns(propertyTradingStandardsInformation);

            var propertiesService = new PropertiesService(substituteDevelopmentsRepository, _dictionaryExtensions, _dynamicsPhasesSearchService, substitutePropertiesSearchService, _propertiesCommonService);

            var siteContext = SetFakeContext("en-GB");
            DevelopmentsHelper.SetDefaultStructure(_db);
            SetDictionaryStructure();
            using (new SiteContextSwitcher(siteContext))
            {
                Sitecore.Context.Item = item;

                // Act
                var result = propertiesService.GetTradingStandardsInformation(propertyId.ID, Sitecore.Context.Item);

                // Assert
                Assert.NotNull(result);

                Assert.Equal(5, result.TSPresentationSections.TenureData.Count);
                Assert.Equal(2, result.TSPresentationSections.CouncilData.Count);
                Assert.Equal(4, result.TSPresentationSections.ServiceChargeData.Count);

                Assert.Equal("A", result.TSPropertyEERPresentation.BandName);
                Assert.Equal("red", result.TSPropertyEERPresentation.BandColor);
                Assert.Equal("1-10", result.TSPropertyEERPresentation.BandRange);
                Assert.Equal("20", result.TSPropertyEERPresentation.CurrentEnergyEfficiencyRate);
                Assert.Equal("Test description", result.TSPropertyEERPresentation.Description);
            }
        }

        [Fact]
        public void GetTradingStandardsInformation_EER_Only_ReturnsData()
        {
            // Arrange
            var propertyId = new DbItem("Item", ID.NewID);
            _db.Add(propertyId);

            var propertyDbItem = new DbItem("Property Item", ID.NewID, Templates.DynamicsData.Property.ID);
            _db.Add(propertyDbItem);

            var propertyItem = _db.GetItem(propertyDbItem.ID);
            var propertyEnergyEfficiencyRating = GetPropertyEnergyEfficiencyRatingData();

            var propertyTradingStandardsInformation = new List<PropertyTradingStandardsInformation>() {
                GetEEROnlyPropertyData()
            }.AsEnumerable();

            var item = _db.GetItem(propertyId.ID);

            // Substitute methods from repository
            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();
            substituteDevelopmentsRepository.GetItem(propertyId.ID).Returns(x => propertyItem);
            substituteDevelopmentsRepository.GetPropertyEnergyEfficiencyRatingData(Arg.Any<string>(), Arg.Any<Item>())
                .Returns(propertyEnergyEfficiencyRating);

            var substitutePropertiesSearchService = Substitute.For<IPropertiesSearchService>();
            substitutePropertiesSearchService.GetPropertyTradingStandardsInformation(Arg.Any<PropertyTradingStandardsQuery>())
                .Returns(propertyTradingStandardsInformation);

            var propertiesService = new PropertiesService(substituteDevelopmentsRepository, _dictionaryExtensions, _dynamicsPhasesSearchService, substitutePropertiesSearchService, _propertiesCommonService);

            var siteContext = SetFakeContext("en-GB");
            DevelopmentsHelper.SetDefaultStructure(_db);
            SetDictionaryStructure();
            using (new SiteContextSwitcher(siteContext))
            {
                Sitecore.Context.Item = item;

                // Act
                var result = propertiesService.GetTradingStandardsInformation(propertyId.ID, Sitecore.Context.Item);

                // Assert
                Assert.NotNull(result);

                Assert.Empty(result.TSPresentationSections.TenureData);
                Assert.Empty(result.TSPresentationSections.CouncilData);
                Assert.Empty(result.TSPresentationSections.ServiceChargeData);

                Assert.Equal("A", result.TSPropertyEERPresentation.BandName);
                Assert.Equal("red", result.TSPropertyEERPresentation.BandColor);
                Assert.Equal("1-10", result.TSPropertyEERPresentation.BandRange);
                Assert.Equal("20", result.TSPropertyEERPresentation.CurrentEnergyEfficiencyRate);
                Assert.Equal("Test description", result.TSPropertyEERPresentation.Description);
            }
        }

        [Fact]
        public void GetTradingStandardsInformation_NoData_ReturnsData()
        {
            // Arrange
            var propertyId = new DbItem("Item", ID.NewID);
            _db.Add(propertyId);

            var propertyDbItem = new DbItem("Property Item", ID.NewID, Templates.DynamicsData.Property.ID);
            _db.Add(propertyDbItem);

            var propertyTradingStandardsInformation = new List<PropertyTradingStandardsInformation>() {
                GetEEROnlyPropertyData()
            }.AsEnumerable();

            var item = _db.GetItem(propertyId.ID);

            var substitutePropertiesSearchService = Substitute.For<IPropertiesSearchService>();
            substitutePropertiesSearchService.GetPropertyTradingStandardsInformation(Arg.Any<PropertyTradingStandardsQuery>())
                .Returns(propertyTradingStandardsInformation);

            var propertiesService = new PropertiesService(_developmentsRepository, _dictionaryExtensions, _dynamicsPhasesSearchService, substitutePropertiesSearchService, _propertiesCommonService);

            var siteContext = SetFakeContext("en-GB");
            DevelopmentsHelper.SetDefaultStructure(_db);
            SetDictionaryStructure();
            using (new SiteContextSwitcher(siteContext))
            {
                Sitecore.Context.Item = item;

                // Act
                var result = propertiesService.GetTradingStandardsInformation(propertyId.ID, Sitecore.Context.Item);

                // Assert
                Assert.NotNull(result);

                Assert.Empty(result.TSPresentationSections.TenureData);
                Assert.Empty(result.TSPresentationSections.CouncilData);
                Assert.Empty(result.TSPresentationSections.ServiceChargeData);
                Assert.Null(result.TSPropertyEERPresentation);
            }
        }

        [Fact]
        public void GetTradingStandardsInformation_Peppercorn_On_ReturnsData()
        {
            // Arrange
            var propertyId = new DbItem("Item", ID.NewID);
            _db.Add(propertyId);

            var propertyDbItem = new DbItem("Property Item", ID.NewID, Templates.DynamicsData.Property.ID);
            _db.Add(propertyDbItem);

            var propertyItem = _db.GetItem(propertyDbItem.ID);
            var propertyEnergyEfficiencyRating = GetPropertyEnergyEfficiencyRatingData();

            var propertyTradingStandardsInformation = new List<PropertyTradingStandardsInformation>() {
               GetLeaseholdPeppercornPropertyData()
            }.AsEnumerable();

            var item = _db.GetItem(propertyId.ID);

            // Substitute methods from repository
            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();
            substituteDevelopmentsRepository.GetItem(propertyId.ID).Returns(x => propertyItem);
            substituteDevelopmentsRepository.GetPropertyEnergyEfficiencyRatingData(Arg.Any<string>(), Arg.Any<Item>())
                .Returns(propertyEnergyEfficiencyRating);

            var substitutePropertiesSearchService = Substitute.For<IPropertiesSearchService>();
            substitutePropertiesSearchService.GetPropertyTradingStandardsInformation(Arg.Any<PropertyTradingStandardsQuery>())
                .Returns(propertyTradingStandardsInformation);

            var propertiesService = new PropertiesService(substituteDevelopmentsRepository, _dictionaryExtensions, _dynamicsPhasesSearchService, substitutePropertiesSearchService, _propertiesCommonService);

            var siteContext = SetFakeContext("en-GB");
            DevelopmentsHelper.SetDefaultStructure(_db);
            SetDictionaryStructure();
            using (new SiteContextSwitcher(siteContext))
            {
                Sitecore.Context.Item = item;

                // Act
                var result = propertiesService.GetTradingStandardsInformation(propertyId.ID, Sitecore.Context.Item);

                // Assert
                Assert.NotNull(result);

                Assert.Equal(3, result.TSPresentationSections.TenureData.Count);
                Assert.Equal("Peppercorn", result.TSPresentationSections.TenureData[2][1].ToString());

                Assert.Equal(2, result.TSPresentationSections.CouncilData.Count);
                Assert.Equal(4, result.TSPresentationSections.ServiceChargeData.Count);

                Assert.Equal("A", result.TSPropertyEERPresentation.BandName);
                Assert.Equal("red", result.TSPropertyEERPresentation.BandColor);
                Assert.Equal("1-10", result.TSPropertyEERPresentation.BandRange);
                Assert.Equal("20", result.TSPropertyEERPresentation.CurrentEnergyEfficiencyRate);
                Assert.Equal("Test description", result.TSPropertyEERPresentation.Description);
            }
        }

        [Fact]
        public void GetTradingStandardsInformation_SharedOwnership_Default_ReturnsData()
        {
            // Arrange
            var propertyId = new DbItem("Item", ID.NewID);
            _db.Add(propertyId);

            var propertyDbItem = new DbItem("Property Item", ID.NewID, Templates.DynamicsData.Property.ID);
            _db.Add(propertyDbItem);

            var propertyItem = _db.GetItem(propertyDbItem.ID);
            var propertyEnergyEfficiencyRating = GetPropertyEnergyEfficiencyRatingData();

            var propertyTradingStandardsInformation = new List<PropertyTradingStandardsInformation>() {
               GetSharedOwnershipPropertyData()
            }.AsEnumerable();

            var item = _db.GetItem(propertyId.ID);

            // Substitute methods from repository
            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();
            substituteDevelopmentsRepository.GetItem(propertyId.ID).Returns(x => propertyItem);
            substituteDevelopmentsRepository.GetPropertyEnergyEfficiencyRatingData(Arg.Any<string>(), Arg.Any<Item>())
                .Returns(propertyEnergyEfficiencyRating);

            var substitutePropertiesSearchService = Substitute.For<IPropertiesSearchService>();
            substitutePropertiesSearchService.GetPropertyTradingStandardsInformation(Arg.Any<PropertyTradingStandardsQuery>())
                .Returns(propertyTradingStandardsInformation);

            var propertiesService = new PropertiesService(substituteDevelopmentsRepository, _dictionaryExtensions, _dynamicsPhasesSearchService, substitutePropertiesSearchService, _propertiesCommonService);

            var siteContext = SetFakeContext("en-GB");
            DevelopmentsHelper.SetDefaultStructure(_db);
            SetDictionaryStructure();
            using (new SiteContextSwitcher(siteContext))
            {
                Sitecore.Context.Item = item;

                // Act
                var result = propertiesService.GetTradingStandardsInformation(propertyId.ID, Sitecore.Context.Item);

                // Assert
                Assert.NotNull(result);

                Assert.Equal(7, result.TSPresentationSections.TenureData.Count);
                Assert.Equal(2, result.TSPresentationSections.CouncilData.Count);
                Assert.Equal(4, result.TSPresentationSections.ServiceChargeData.Count);

                Assert.Equal("A", result.TSPropertyEERPresentation.BandName);
                Assert.Equal("red", result.TSPropertyEERPresentation.BandColor);
                Assert.Equal("1-10", result.TSPropertyEERPresentation.BandRange);
                Assert.Equal("20", result.TSPropertyEERPresentation.CurrentEnergyEfficiencyRate);
                Assert.Equal("Test description", result.TSPropertyEERPresentation.Description);
            }
        }

        [Fact]
        public void GetTradingStandardsInformation_Commonhold_Default_ReturnsData()
        {
            // Arrange
            var propertyId = new DbItem("Item", ID.NewID);
            _db.Add(propertyId);

            var propertyDbItem = new DbItem("Property Item", ID.NewID, Templates.DynamicsData.Property.ID);
            _db.Add(propertyDbItem);

            var propertyItem = _db.GetItem(propertyDbItem.ID);
            var propertyEnergyEfficiencyRating = GetPropertyEnergyEfficiencyRatingData();

            var propertyTradingStandardsInformation = new List<PropertyTradingStandardsInformation>() {
                GetCommonholdPropertyData()
            }.AsEnumerable();

            var item = _db.GetItem(propertyId.ID);

            // Substitute methods from repository
            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();
            substituteDevelopmentsRepository.GetItem(propertyId.ID).Returns(x => propertyItem);
            substituteDevelopmentsRepository.GetPropertyEnergyEfficiencyRatingData(Arg.Any<string>(), Arg.Any<Item>())
                .Returns(propertyEnergyEfficiencyRating);

            var substitutePropertiesSearchService = Substitute.For<IPropertiesSearchService>();
            substitutePropertiesSearchService.GetPropertyTradingStandardsInformation(Arg.Any<PropertyTradingStandardsQuery>())
                .Returns(propertyTradingStandardsInformation);

            var propertiesService = new PropertiesService(substituteDevelopmentsRepository, _dictionaryExtensions, _dynamicsPhasesSearchService, substitutePropertiesSearchService, _propertiesCommonService);

            var siteContext = SetFakeContext("en-GB");
            DevelopmentsHelper.SetDefaultStructure(_db);
            SetDictionaryStructure();
            using (new SiteContextSwitcher(siteContext))
            {
                Sitecore.Context.Item = item;

                // Act
                var result = propertiesService.GetTradingStandardsInformation(propertyId.ID, Sitecore.Context.Item);

                // Assert
                Assert.NotNull(result);

                Assert.Equal(7, result.TSPresentationSections.TenureData.Count);
                Assert.Equal(2, result.TSPresentationSections.CouncilData.Count);
                Assert.Equal(4, result.TSPresentationSections.ServiceChargeData.Count);

                Assert.Equal("A", result.TSPropertyEERPresentation.BandName);
                Assert.Equal("red", result.TSPropertyEERPresentation.BandColor);
                Assert.Equal("1-10", result.TSPropertyEERPresentation.BandRange);
                Assert.Equal("20", result.TSPropertyEERPresentation.CurrentEnergyEfficiencyRate);
                Assert.Equal("Test description", result.TSPropertyEERPresentation.Description);
            }
        }

        #endregion GetTradingStandardsInformation tests

        #region GetProperties tests

        [Fact]
        public void GetProperties_DefaultStatus_ReturnsProperties()
        {
            // Arrange
            var siteContext = SetFakeContext("en-GB");
            DevelopmentsHelper.SetDefaultStructure(_db);
            SetDictionaryStructure();
            using (new SiteContextSwitcher(siteContext))
            {
                // Create items
                const int price = 500000;
                const string type = "House";

                var propertyDbItem2 = DevelopmentsHelper.CreatePropertyItem(new ID(), string.Empty, new ID().ToString(),
                    "True", string.Empty, string.Empty, string.Empty, string.Empty, price, type,
                    "True");

                var propertyDbItem3 = DevelopmentsHelper.CreatePropertyItem(new ID(), string.Empty, string.Empty,
                    "True", string.Empty, string.Empty, "Reserved", string.Empty, 900000, "Flat",
                    "True");

                IEnumerable<PropertyItem> relatedProperties = new List<PropertyItem> { /*propertyDbItem1,*/ propertyDbItem2, propertyDbItem3 };

                // Act
                var result = _propertiesService.PropertiesTableData(relatedProperties, new ID().ToString(), 4);

                // Assert
                Assert.NotNull(result);
                Assert.Equal(type, result.Items.First().Fields.Where(x => x.Key.Contains("propertytype")).Select(x => x.Value).ToList()[0]);
                Assert.Equal(FormatPrice(price, siteContext), result.Items.First().Fields.Where(x => x.Key.Contains("propertyprice")).Select(x => x.Value).ToList()[0]);
            }
        }

        [Fact]
        public void GetProperties_DataSourceIdNull_ReturnsNull()
        {
            // Arrange
            var siteContext = SetFakeContext(null);
            SetDictionaryStructure();
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _propertiesService.PropertiesTableData(new List<PropertyItem>(), null, 10);

                // Assert
                Assert.Null(result);
            }
        }

        [Fact]
        public void GetProperties_PropertyListEmpty_ReturnsEmptyData()
        {
            // Arrange
            var siteContext = SetFakeContext(null);
            SetDictionaryStructure();
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _propertiesService.PropertiesTableData(new List<PropertyItem>(), new ID().ToString(), 10);

                // Assert
                Assert.Empty(result.Items);
            }
        }

        [Fact]
        public void GetProperties_PropertyListNull_ReturnsNull()
        {
            // Arrange
            var siteContext = SetFakeContext(null);
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _propertiesService.PropertiesTableData(null, new ID().ToString(), 10);

                // Assert
                Assert.Null(result);
            }
        }

        #endregion GetProperties tests

        #region GetPriceRange tests

        [Fact]
        public void GetPriceRange_ReturnsNull()
        {
            // Arrange
            var siteContext = SetFakeContext("en-GB");
            DevelopmentsHelper.SetDefaultStructure(_db);

            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _propertiesService.GetPropertiesPriceRange(new List<PropertyItem>());

                // Assert
                Assert.NotNull(result);
                Assert.Equal("Prices not released", result);
            }
        }

        [Fact]
        public void GetPriceRange_DefaultShowPrice_ReturnsPriceRange()
        {
            // Arrange
            var siteContext = SetFakeContext("en-GB");
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create items
            var minPrice = 5006;
            var maxPrice = 900000000;

            var propertyDbItem1 = DevelopmentsHelper.CreatePropertyItem(new ID(), "AAf6be5e-bcf4-e911-a813-000d3a7edAAA", "b9c010c8-30a9-e911-a829-000d3a0b4380",
                "True", "Completed", string.Empty, "7/16/2020 9:00:00 PM", "7/16/2020 9:00:00 PM", 50005500, "Flat",
                "True");

            var propertyDbItem2 = DevelopmentsHelper.CreatePropertyItem(new ID(), "ttt6be5e-bcf4-e911-a813-000d3a7edrrr", "37f6be5e-bcf4-e911-a813-000d3a7ed330",
                "True", "Completed", string.Empty, string.Empty, "", minPrice, "Flat",
                "True");

            var propertyDbItem3 = DevelopmentsHelper.CreatePropertyItem(new ID(), "fff6be5e-bcf4-e911-a813-000d3a7ed222", string.Empty,
                "True", string.Empty, string.Empty, "Reserved", string.Empty, maxPrice, "Flat",
                "True");

            var propertyDbItem4 = DevelopmentsHelper.CreatePropertyItem(new ID(), "ggg6be5e-bcf4-e911-a813-000d3a7ed111", string.Empty,
                "True", string.Empty, string.Empty, "Reserved", string.Empty, maxPrice, "Flat",
                "False");
            var properties = new List<PropertyItem> { propertyDbItem1, propertyDbItem2, propertyDbItem3, propertyDbItem4 };

            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _propertiesService.GetPropertiesPriceRange(properties);

                // Assert
                Assert.NotNull(result);
                Assert.Contains(FormatPrice(minPrice, siteContext), result);
                Assert.Contains(FormatPrice(maxPrice, siteContext), result);
            }
        }

        #endregion GetPriceRange tests

        #region GetImageCarouselData tests

        [Fact]
        public void GetImageCarouselData_NotExistingPropertyPage_ReturnsEmptyModel()
        {
            // Arrange
            var propertiesService = new PropertiesService(_developmentsRepository, _dictionaryExtensions, _dynamicsPhasesSearchService, _propertiesSearchService, _propertiesCommonService);

            // Act
            var result = propertiesService.GetImageCarouselData(ID.NewID, ID.NewID);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.DevelopmentLogo);
            Assert.NotNull(result.ImageSlides);
            Assert.Empty(result.ImageSlides);
            Assert.Equal(string.Empty, result.Strapline);
        }

        [Fact]
        public void GetImageCarouselData_IncorrectPropertyId_ReturnsEmptyModel()
        {
            // Arrange
            var developmentId = ID.NewID;
            var propertyId = ID.NewID;

            // Create items
            var propertyDbItem = new DbItem("Property Item", ID.NewID, Templates.DynamicsData.Phase.ID);
            _db.Add(propertyDbItem);

            var propertyItem = _db.GetItem(propertyDbItem.ID);

            // Substitute methods from repository
            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();
            substituteDevelopmentsRepository.GetItem(propertyId).Returns(x => propertyItem);

            var propertiesService = new PropertiesService(substituteDevelopmentsRepository, _dictionaryExtensions, _dynamicsPhasesSearchService, _propertiesSearchService, _propertiesCommonService);

            // Act
            var result = propertiesService.GetImageCarouselData(developmentId, propertyId);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.DevelopmentLogo);
            Assert.NotNull(result.ImageSlides);
            Assert.Empty(result.ImageSlides);
            Assert.Equal(string.Empty, result.Strapline);
        }

        [Fact]
        public void GetImageCarouselData_NotExistingDevelopmentPage_ReturnsEmptyModel()
        {
            // Arrange
            var developmentId = ID.NewID;
            var propertyId = ID.NewID;

            // Create items
            var propertyDbItem = new DbItem("Property Item", ID.NewID, Templates.DynamicsData.Property.ID);
            _db.Add(propertyDbItem);

            var propertyItem = _db.GetItem(propertyDbItem.ID);

            // Substitute methods from repository
            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();
            substituteDevelopmentsRepository.GetItem(propertyId).Returns(x => propertyItem);

            var propertiesService = new PropertiesService(substituteDevelopmentsRepository, _dictionaryExtensions, _dynamicsPhasesSearchService, _propertiesSearchService, _propertiesCommonService);

            // Act
            var result = propertiesService.GetImageCarouselData(developmentId, propertyId);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.DevelopmentLogo);
            Assert.NotNull(result.ImageSlides);
            Assert.Empty(result.ImageSlides);
            Assert.Equal(string.Empty, result.Strapline);
        }

        [Fact]
        public void GetImageCarouselData_IncorrectDevelopmentId_ReturnsEmptyModel()
        {
            // Arrange
            var developmentId = ID.NewID;
            var propertyId = ID.NewID;

            var propertyDbItem = new DbItem("Property Item", ID.NewID, Templates.DynamicsData.Property.ID);
            _db.Add(propertyDbItem);
            var developmentDbItem = new DbItem("Development Item", ID.NewID, Templates.DynamicsData.Property.ID);
            _db.Add(developmentDbItem);

            var propertyItem = _db.GetItem(propertyDbItem.ID);
            var developmentItem = _db.GetItem(developmentDbItem.ID);

            // Substitute methods from repository
            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();
            substituteDevelopmentsRepository.GetItem(propertyId).Returns(x => propertyItem);
            substituteDevelopmentsRepository.GetItem(developmentId).Returns(x => developmentItem);

            var propertiesService = new PropertiesService(substituteDevelopmentsRepository, _dictionaryExtensions, _dynamicsPhasesSearchService, _propertiesSearchService, _propertiesCommonService);

            // Act
            var result = propertiesService.GetImageCarouselData(developmentId, propertyId);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.DevelopmentLogo);
            Assert.NotNull(result.ImageSlides);
            Assert.Empty(result.ImageSlides);
            Assert.Equal(string.Empty, result.Strapline);
        }

        [Fact]
        public void GetImageCarouselData_PropertyWithoutPhaseAndDevelopmentHasStrapline_ReturnsDevelopmentStrapline()
        {
            // Arrange
            var developmentId = ID.NewID;
            var propertyId = ID.NewID;

            var developmentStrapline = "Development strapline";

            // Create templates
            var baseStraplineTemplate = DevelopmentsHelper.CreateBaseStraplineTemplate();
            _db.Add(baseStraplineTemplate);
            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate(baseStraplineTemplateId: baseStraplineTemplate.ID);
            _db.Add(developmentPageTemplate);

            // Create items
            var propertyDbItem = new DbItem("Property Item", ID.NewID, Templates.DynamicsData.Property.ID);
            _db.Add(propertyDbItem);
            var developmentDbItem = DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development 1");
            _db.Add(developmentDbItem);

            var propertyItem = _db.GetItem(propertyDbItem.ID);
            var developmentItem = _db.GetItem(developmentDbItem.ID);

            // Substitute methods from repository
            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();
            substituteDevelopmentsRepository.GetItem(propertyId).Returns(x => propertyItem);
            substituteDevelopmentsRepository.GetItem(developmentId).Returns(x => developmentItem);
            substituteDevelopmentsRepository.GetFieldValue(developmentItem, Foundation.BaseTemplates.Templates.Strapline.Fields.Title)
                .Returns(developmentStrapline);

            var propertiesService = new PropertiesService(substituteDevelopmentsRepository, _dictionaryExtensions, _dynamicsPhasesSearchService, _propertiesSearchService, _propertiesCommonService);

            // Act
            var result = propertiesService.GetImageCarouselData(developmentId, propertyId);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.DevelopmentLogo);
            Assert.NotNull(result.ImageSlides);
            Assert.Empty(result.ImageSlides);
            Assert.Equal(developmentStrapline, result.Strapline);
        }

        [Fact]
        public void GetImageCarouselData_PropertyWithoutPhaseAndDevelopmentWithoutStrapline_ReturnsEmptyStrapline()
        {
            // Arrange
            var developmentId = ID.NewID;
            var propertyId = ID.NewID;

            // Create templates
            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate();
            _db.Add(developmentPageTemplate);

            // Create items
            var propertyDbItem = new DbItem("Property Item", ID.NewID, Templates.DynamicsData.Property.ID);
            _db.Add(propertyDbItem);
            var developmentDbItem = DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development 1");
            _db.Add(developmentDbItem);

            var propertyItem = _db.GetItem(propertyDbItem.ID);
            var developmentItem = _db.GetItem(developmentDbItem.ID);

            // Substitute methods from repository
            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();
            substituteDevelopmentsRepository.GetItem(propertyId).Returns(x => propertyItem);
            substituteDevelopmentsRepository.GetItem(developmentId).Returns(x => developmentItem);

            var propertiesService = new PropertiesService(substituteDevelopmentsRepository, _dictionaryExtensions, _dynamicsPhasesSearchService, _propertiesSearchService, _propertiesCommonService);

            // Act
            var result = propertiesService.GetImageCarouselData(developmentId, propertyId);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.DevelopmentLogo);
            Assert.NotNull(result.ImageSlides);
            Assert.Empty(result.ImageSlides);
            Assert.Equal(String.Empty, result.Strapline);
        }

        [Fact]
        public void GetImageCarouselData_PropertyWithPhaseWithoutStraplineAndDevelopmentWithStrapline_ReturnsDevelopmentStrapline()
        {
            // Arrange
            var developmentId = ID.NewID;
            var propertyId = ID.NewID;
            var dynamicsPhaseId = ID.NewID;

            var developmentStrapline = "Development strapline";

            // Create templates
            var basePropertiesTemplate = DevelopmentsHelper.CreateBasePropertiesTemplate();
            _db.Add(basePropertiesTemplate);
            var baseStraplineTemplate = DevelopmentsHelper.CreateBaseStraplineTemplate();
            _db.Add(baseStraplineTemplate);
            var developmentPageTemplate =
                DevelopmentsHelper.CreateDevelopmentPageTemplate(baseStraplineTemplateId: baseStraplineTemplate.ID);
            _db.Add(developmentPageTemplate);
            var phasePageTemplate =
                DevelopmentsHelper.CreatePhasePageTemplate(basePropertiesTemplate.ID, baseStraplineTemplate.ID);
            _db.Add(phasePageTemplate);
            var baseDevelopmentTemplateId = DevelopmentsHelper.CreateBaseDynamicsDevelopmentTemplate();
            _db.Add(baseDevelopmentTemplateId);
            var basePhaseTemplateId = DevelopmentsHelper.CreateBaseDynamicsPhaseTemplate();
            _db.Add(basePhaseTemplateId);
            var dynamicsPropertyTemplate =
                DevelopmentsHelper.CreateDynamicsPropertyTemplate(baseDevelopmentTemplateId.ID, basePhaseTemplateId.ID);
            _db.Add(dynamicsPropertyTemplate);

            // Create items
            var dynamicsPhaseDbItem = new DbItem("Phase Item", dynamicsPhaseId, Templates.DynamicsData.Phase.ID);
            _db.Add(dynamicsPhaseDbItem);
            var propertyDbItem = DevelopmentsHelper.CreateDynamicsPropertyItem(dynamicsPropertyTemplate.ID, "Property Item", ID.NewID, dynamicsPhaseId);
            _db.Add(propertyDbItem);
            var developmentDbItem = DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID,
                "Development 1");
            _db.Add(developmentDbItem);
            var phaseDbItem = DevelopmentsHelper.CreatePhasePage(phasePageTemplate.ID, "Phase 1", relatedPhase: dynamicsPhaseId.ToString());
            _db.Add(phaseDbItem);

            var propertyItem = _db.GetItem(propertyDbItem.ID);
            var developmentItem = _db.GetItem(developmentDbItem.ID);
            var phaseItem = _db.GetItem(phaseDbItem.ID);
            var dynamicsPhaseItem = _db.GetItem(dynamicsPhaseDbItem.ID);

            // Substitute methods from repository
            var behavior = Substitute.For<Sitecore.Links.LinkDatabase>();
            behavior.GetReferrers(dynamicsPhaseItem).Returns(new[]
            {
                new Sitecore.Links.ItemLink(phaseItem, Sitecore.FieldIDs.Source, dynamicsPhaseItem,
                    dynamicsPhaseItem.Paths.FullPath)
            });
            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();
            substituteDevelopmentsRepository.GetItem(propertyId).Returns(x => propertyItem);
            substituteDevelopmentsRepository.GetItem(developmentId).Returns(x => developmentItem);
            substituteDevelopmentsRepository.GetItem(dynamicsPhaseId).Returns(x => dynamicsPhaseItem);
            substituteDevelopmentsRepository.GetFieldValue(developmentItem, Foundation.BaseTemplates.Templates.Strapline.Fields.Title)
                .Returns(developmentStrapline);

            _dynamicsPhasesSearchService.SearchDynamicsPhase(Arg.Any<IDynamicsPhasesQuery>()).Returns(new DynamicsPhaseItem()
            {
                Id = dynamicsPhaseId
            });

            var propertiesService = new PropertiesService(substituteDevelopmentsRepository, _dictionaryExtensions, _dynamicsPhasesSearchService, _propertiesSearchService, _propertiesCommonService);

            // Act
            using (new Sitecore.FakeDb.Links.LinkDatabaseSwitcher(behavior))
            {
                var result = propertiesService.GetImageCarouselData(developmentId, propertyId);

                // Assert
                Assert.NotNull(result);
                Assert.NotNull(result.DevelopmentLogo);
                Assert.NotNull(result.ImageSlides);
                Assert.Empty(result.ImageSlides);
                Assert.Equal(developmentStrapline, result.Strapline);
            }
        }

        [Fact]
        public void GetImageCarouselData_PropertyWithPhaseWithStraplineAndDevelopmentWithStrapline_ReturnsPhaseStrapline()
        {
            // Arrange
            var developmentId = ID.NewID;
            var propertyId = ID.NewID;
            var dynamicsPhaseId = ID.NewID;

            var phaseStrapline = "Phase strapline";

            // Create templates
            var basePropertiesTemplate = DevelopmentsHelper.CreateBasePropertiesTemplate();
            _db.Add(basePropertiesTemplate);
            var baseStraplineTemplate = DevelopmentsHelper.CreateBaseStraplineTemplate();
            _db.Add(baseStraplineTemplate);
            var developmentPageTemplate =
                DevelopmentsHelper.CreateDevelopmentPageTemplate(baseStraplineTemplateId: baseStraplineTemplate.ID);
            _db.Add(developmentPageTemplate);
            var phasePageTemplate =
                DevelopmentsHelper.CreatePhasePageTemplate(basePropertiesTemplate.ID, baseStraplineTemplate.ID);
            _db.Add(phasePageTemplate);
            var baseDevelopmentTemplateId = DevelopmentsHelper.CreateBaseDynamicsDevelopmentTemplate();
            _db.Add(baseDevelopmentTemplateId);
            var basePhaseTemplateId = DevelopmentsHelper.CreateBaseDynamicsPhaseTemplate();
            _db.Add(basePhaseTemplateId);
            var dynamicsPropertyTemplate =
                DevelopmentsHelper.CreateDynamicsPropertyTemplate(baseDevelopmentTemplateId.ID, basePhaseTemplateId.ID);
            _db.Add(dynamicsPropertyTemplate);

            // Create items
            var dynamicsPhaseDbItem = new DbItem("Phase Item", dynamicsPhaseId, Templates.DynamicsData.Phase.ID);
            _db.Add(dynamicsPhaseDbItem);
            var propertyDbItem = DevelopmentsHelper.CreateDynamicsPropertyItem(dynamicsPropertyTemplate.ID, "Property Item", ID.NewID, dynamicsPhaseId);
            _db.Add(propertyDbItem);
            var developmentDbItem = DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID,
                "Development 1", strapline: "Development strapline");
            _db.Add(developmentDbItem);
            var phaseDbItem = DevelopmentsHelper.CreatePhasePage(phasePageTemplate.ID, "Phase 1", relatedPhase: dynamicsPhaseId.ToString());
            _db.Add(phaseDbItem);

            var propertyItem = _db.GetItem(propertyDbItem.ID);
            var developmentItem = _db.GetItem(developmentDbItem.ID);
            var phaseItem = _db.GetItem(phaseDbItem.ID);
            var dynamicsPhaseItem = _db.GetItem(dynamicsPhaseDbItem.ID);

            // Substitute methods from repository
            var behavior = Substitute.For<Sitecore.Links.LinkDatabase>();
            behavior.GetReferrers(dynamicsPhaseItem).Returns(new[]
            {
                new Sitecore.Links.ItemLink(phaseItem, Sitecore.FieldIDs.Source, dynamicsPhaseItem,
                    dynamicsPhaseItem.Paths.FullPath)
            });
            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();
            substituteDevelopmentsRepository.GetItem(propertyId).Returns(x => propertyItem);
            substituteDevelopmentsRepository.GetItem(developmentId).Returns(x => developmentItem);
            substituteDevelopmentsRepository.GetItem(dynamicsPhaseId).Returns(x => dynamicsPhaseItem);
            substituteDevelopmentsRepository.GetFieldValue(Arg.Any<Item>(), Arg.Any<ID>())
                .Returns(phaseStrapline);

            _dynamicsPhasesSearchService.SearchDynamicsPhase(Arg.Any<IDynamicsPhasesQuery>()).Returns(new DynamicsPhaseItem()
            {
                Id = dynamicsPhaseId
            });

            var propertiesService = new PropertiesService(substituteDevelopmentsRepository, _dictionaryExtensions, _dynamicsPhasesSearchService, _propertiesSearchService, _propertiesCommonService);

            // Act
            using (new Sitecore.FakeDb.Links.LinkDatabaseSwitcher(behavior))
            {
                var result = propertiesService.GetImageCarouselData(developmentId, propertyId);

                // Assert
                Assert.NotNull(result);
                Assert.NotNull(result.DevelopmentLogo);
                Assert.NotNull(result.ImageSlides);
                Assert.Empty(result.ImageSlides);
                Assert.Equal(phaseStrapline, result.Strapline);
            }
        }

        [Fact]
        public void GetImageCarouselData_PropertyWithPhaseAndDevelopmentWithLogo_ReturnsDevelopmentLogo()
        {
            // Arrange
            var developmentId = ID.NewID;
            var propertyId = ID.NewID;
            var dynamicsPhaseId = ID.NewID;

            // Create templates
            var basePropertiesTemplate = DevelopmentsHelper.CreateBasePropertiesTemplate();
            _db.Add(basePropertiesTemplate);
            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate();
            _db.Add(developmentPageTemplate);
            var phasePageTemplate = DevelopmentsHelper.CreatePhasePageTemplate(basePropertiesTemplate.ID);
            _db.Add(phasePageTemplate);
            var baseDevelopmentTemplateId = DevelopmentsHelper.CreateBaseDynamicsDevelopmentTemplate();
            _db.Add(baseDevelopmentTemplateId);
            var basePhaseTemplateId = DevelopmentsHelper.CreateBaseDynamicsPhaseTemplate();
            _db.Add(basePhaseTemplateId);
            var dynamicsPropertyTemplate =
                DevelopmentsHelper.CreateDynamicsPropertyTemplate(baseDevelopmentTemplateId.ID, basePhaseTemplateId.ID);
            _db.Add(dynamicsPropertyTemplate);

            // Create items
            var dynamicsPhaseDbItem = new DbItem("Phase Item", dynamicsPhaseId, Templates.DynamicsData.Phase.ID);
            _db.Add(dynamicsPhaseDbItem);
            var propertyDbItem = DevelopmentsHelper.CreateDynamicsPropertyItem(dynamicsPropertyTemplate.ID, "Property Item", ID.NewID, dynamicsPhaseId);
            _db.Add(propertyDbItem);
            var developmentDbItem = DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development 1");
            _db.Add(developmentDbItem);
            var phaseDbItem = DevelopmentsHelper.CreatePhasePage(phasePageTemplate.ID, "Phase 1", relatedPhase: dynamicsPhaseId.ToString());
            _db.Add(phaseDbItem);

            var propertyItem = _db.GetItem(propertyDbItem.ID);
            var developmentItem = _db.GetItem(developmentDbItem.ID);
            var phaseItem = _db.GetItem(phaseDbItem.ID);
            var dynamicsPhaseItem = _db.GetItem(dynamicsPhaseDbItem.ID);

            var developmentLogo = new DevelopmentLogo()
            {
                CurrentItem = developmentItem,
                IsEditable = false,
                Link = developmentItem.Url()
            };

            // Substitute methods from repository
            var behavior = Substitute.For<Sitecore.Links.LinkDatabase>();
            behavior.GetReferrers(dynamicsPhaseItem).Returns(new[]
            {
                new Sitecore.Links.ItemLink(phaseItem, Sitecore.FieldIDs.Source, dynamicsPhaseItem, dynamicsPhaseItem.Paths.FullPath)
            });
            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();
            substituteDevelopmentsRepository.GetItem(propertyId).Returns(x => propertyItem);
            substituteDevelopmentsRepository.GetItem(developmentId).Returns(x => developmentItem);
            substituteDevelopmentsRepository.GetItem(dynamicsPhaseId).Returns(x => dynamicsPhaseItem);

            substituteDevelopmentsRepository
                .GetItemRendering(Arg.Any<Item>(), SitecoreItems.Renderings.DevelopmentLogoID).Returns(x => new RenderingReference(new Control()));
            substituteDevelopmentsRepository
                .GetDevelopmentLogo(Arg.Any<Item>()).Returns(developmentLogo);

            _dynamicsPhasesSearchService.SearchDynamicsPhase(Arg.Any<IDynamicsPhasesQuery>()).Returns(new DynamicsPhaseItem()
            {
                Id = dynamicsPhaseId
            });

            var propertiesService = new PropertiesService(substituteDevelopmentsRepository, _dictionaryExtensions, _dynamicsPhasesSearchService, _propertiesSearchService, _propertiesCommonService);

            // Act
            using (new Sitecore.FakeDb.Links.LinkDatabaseSwitcher(behavior))
            {
                var result = propertiesService.GetImageCarouselData(developmentId, propertyId);

                // Assert
                Assert.NotNull(result);
                Assert.NotNull(result.DevelopmentLogo);
                Assert.Equal(developmentItem, result.DevelopmentLogo.CurrentItem);
                Assert.False(result.DevelopmentLogo.IsEditable);
                Assert.Equal(developmentItem.Url(), result.DevelopmentLogo.Link);
            }
        }

        [Fact]
        public void GetImageCarouselData_PropertyWithPhaseAndDevelopmentWithoutLogo_ReturnsNullLogo()
        {
            // Arrange
            var developmentId = ID.NewID;
            var propertyId = ID.NewID;
            var dynamicsPhaseId = ID.NewID;

            // Create templates
            var basePropertiesTemplate = DevelopmentsHelper.CreateBasePropertiesTemplate();
            _db.Add(basePropertiesTemplate);
            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate();
            _db.Add(developmentPageTemplate);
            var phasePageTemplate = DevelopmentsHelper.CreatePhasePageTemplate(basePropertiesTemplate.ID);
            _db.Add(phasePageTemplate);
            var baseDevelopmentTemplateId = DevelopmentsHelper.CreateBaseDynamicsDevelopmentTemplate();
            _db.Add(baseDevelopmentTemplateId);
            var basePhaseTemplateId = DevelopmentsHelper.CreateBaseDynamicsPhaseTemplate();
            _db.Add(basePhaseTemplateId);
            var dynamicsPropertyTemplate =
                DevelopmentsHelper.CreateDynamicsPropertyTemplate(baseDevelopmentTemplateId.ID, basePhaseTemplateId.ID);
            _db.Add(dynamicsPropertyTemplate);

            // Create items
            var dynamicsPhaseDbItem = new DbItem("Phase Item", dynamicsPhaseId, Templates.DynamicsData.Phase.ID);
            _db.Add(dynamicsPhaseDbItem);
            var propertyDbItem = DevelopmentsHelper.CreateDynamicsPropertyItem(dynamicsPropertyTemplate.ID, "Property Item", ID.NewID, dynamicsPhaseId);
            _db.Add(propertyDbItem);
            var developmentDbItem = DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development 1");
            _db.Add(developmentDbItem);
            var phaseDbItem = DevelopmentsHelper.CreatePhasePage(phasePageTemplate.ID, "Phase 1", relatedPhase: dynamicsPhaseId.ToString());
            _db.Add(phaseDbItem);

            var propertyItem = _db.GetItem(propertyDbItem.ID);
            var developmentItem = _db.GetItem(developmentDbItem.ID);
            var phaseItem = _db.GetItem(phaseDbItem.ID);
            var dynamicsPhaseItem = _db.GetItem(dynamicsPhaseDbItem.ID);

            // Substitute methods from repository
            var behavior = Substitute.For<Sitecore.Links.LinkDatabase>();
            behavior.GetReferrers(dynamicsPhaseItem).Returns(new[]
            {
                new Sitecore.Links.ItemLink(phaseItem, Sitecore.FieldIDs.Source, dynamicsPhaseItem,
                    dynamicsPhaseItem.Paths.FullPath)
            });
            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();
            substituteDevelopmentsRepository.GetItem(propertyId).Returns(x => propertyItem);
            substituteDevelopmentsRepository.GetItem(developmentId).Returns(x => developmentItem);
            substituteDevelopmentsRepository.GetItem(dynamicsPhaseId).Returns(x => dynamicsPhaseItem);
            substituteDevelopmentsRepository
                .GetItemRendering(Arg.Any<Item>(), SitecoreItems.Renderings.DevelopmentLogoID).Returns(x => null);

            _dynamicsPhasesSearchService.SearchDynamicsPhase(Arg.Any<IDynamicsPhasesQuery>()).Returns(new DynamicsPhaseItem()
            {
                Id = dynamicsPhaseId
            });

            var propertiesService = new PropertiesService(substituteDevelopmentsRepository, _dictionaryExtensions, _dynamicsPhasesSearchService, _propertiesSearchService, _propertiesCommonService);

            // Act
            using (new Sitecore.FakeDb.Links.LinkDatabaseSwitcher(behavior))
            {
                var result = propertiesService.GetImageCarouselData(developmentId, propertyId);

                // Assert
                Assert.NotNull(result);
                Assert.NotNull(result.DevelopmentLogo);
                Assert.Null(result.DevelopmentLogo.CurrentItem);
                Assert.False(result.DevelopmentLogo.IsEditable);
                Assert.Null(result.DevelopmentLogo.Link);
            }
        }

        [Fact]
        public void GetImageCarouselData_PropertyWithPhaseWithoutCarouselAndDevelopmentWithoutCarousel_ReturnsEmptyImageCarousel()
        {
            // Arrange
            var developmentId = ID.NewID;
            var propertyId = ID.NewID;
            var dynamicsPhaseId = ID.NewID;

            // Create templates
            var basePropertiesTemplate = DevelopmentsHelper.CreateBasePropertiesTemplate();
            _db.Add(basePropertiesTemplate);
            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate();
            _db.Add(developmentPageTemplate);
            var phasePageTemplate = DevelopmentsHelper.CreatePhasePageTemplate(basePropertiesTemplate.ID);
            _db.Add(phasePageTemplate);
            var baseDevelopmentTemplateId = DevelopmentsHelper.CreateBaseDynamicsDevelopmentTemplate();
            _db.Add(baseDevelopmentTemplateId);
            var basePhaseTemplateId = DevelopmentsHelper.CreateBaseDynamicsPhaseTemplate();
            _db.Add(basePhaseTemplateId);
            var dynamicsPropertyTemplate =
                DevelopmentsHelper.CreateDynamicsPropertyTemplate(baseDevelopmentTemplateId.ID, basePhaseTemplateId.ID);
            _db.Add(dynamicsPropertyTemplate);

            // Create items
            var dynamicsPhaseDbItem = new DbItem("Phase Item", dynamicsPhaseId, Templates.DynamicsData.Phase.ID);
            _db.Add(dynamicsPhaseDbItem);
            var propertyDbItem = DevelopmentsHelper.CreateDynamicsPropertyItem(dynamicsPropertyTemplate.ID, "Property Item", ID.NewID, dynamicsPhaseId);
            _db.Add(propertyDbItem);
            var developmentDbItem = DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development 1");
            _db.Add(developmentDbItem);
            var phaseDbItem = DevelopmentsHelper.CreatePhasePage(phasePageTemplate.ID, "Phase 1", relatedPhase: dynamicsPhaseId.ToString());
            _db.Add(phaseDbItem);

            var propertyItem = _db.GetItem(propertyDbItem.ID);
            var developmentItem = _db.GetItem(developmentDbItem.ID);
            var phaseItem = _db.GetItem(phaseDbItem.ID);
            var dynamicsPhaseItem = _db.GetItem(dynamicsPhaseDbItem.ID);

            // Substitute methods from repository
            var behavior = Substitute.For<Sitecore.Links.LinkDatabase>();
            behavior.GetReferrers(dynamicsPhaseItem).Returns(new[]
            {
                new Sitecore.Links.ItemLink(phaseItem, Sitecore.FieldIDs.Source, dynamicsPhaseItem, dynamicsPhaseItem.Paths.FullPath)
            });
            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();
            substituteDevelopmentsRepository.GetItem(propertyId).Returns(x => propertyItem);
            substituteDevelopmentsRepository.GetItem(developmentId).Returns(x => developmentItem);
            substituteDevelopmentsRepository.GetItem(dynamicsPhaseId).Returns(x => dynamicsPhaseItem);
            substituteDevelopmentsRepository
                .GetItemRendering(Arg.Any<Item>(), SitecoreItems.Renderings.ImageCarouselID).Returns(x => null);

            _dynamicsPhasesSearchService.SearchDynamicsPhase(Arg.Any<IDynamicsPhasesQuery>()).Returns(new DynamicsPhaseItem()
            {
                Id = dynamicsPhaseId
            });

            var propertiesService = new PropertiesService(substituteDevelopmentsRepository, _dictionaryExtensions, _dynamicsPhasesSearchService, _propertiesSearchService, _propertiesCommonService);

            // Act
            using (new Sitecore.FakeDb.Links.LinkDatabaseSwitcher(behavior))
            {
                var result = propertiesService.GetImageCarouselData(developmentId, propertyId);

                // Assert
                Assert.NotNull(result);
                Assert.Empty(result.ImageSlides);
            }
        }

        [Fact]
        public void
            GetImageCarouselData_PropertyWithPhaseWithCarouselAndDevelopmentWithCarousel_ReturnsPhaseImageCarousel()
        {
            // Arrange
            var developmentId = ID.NewID;
            var propertyId = ID.NewID;
            var dynamicsPhaseId = ID.NewID;

            // Create templates
            var basePropertiesTemplate = DevelopmentsHelper.CreateBasePropertiesTemplate();
            _db.Add(basePropertiesTemplate);
            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate();
            _db.Add(developmentPageTemplate);
            var phasePageTemplate = DevelopmentsHelper.CreatePhasePageTemplate(basePropertiesTemplate.ID);
            _db.Add(phasePageTemplate);
            var baseDevelopmentTemplateId = DevelopmentsHelper.CreateBaseDynamicsDevelopmentTemplate();
            _db.Add(baseDevelopmentTemplateId);
            var basePhaseTemplateId = DevelopmentsHelper.CreateBaseDynamicsPhaseTemplate();
            _db.Add(basePhaseTemplateId);
            var dynamicsPropertyTemplate =
                DevelopmentsHelper.CreateDynamicsPropertyTemplate(baseDevelopmentTemplateId.ID, basePhaseTemplateId.ID);
            _db.Add(dynamicsPropertyTemplate);

            // Create items
            var dynamicsPhaseDbItem = new DbItem("Phase Item", dynamicsPhaseId, Templates.DynamicsData.Phase.ID);
            _db.Add(dynamicsPhaseDbItem);
            var propertyDbItem = DevelopmentsHelper.CreateDynamicsPropertyItem(dynamicsPropertyTemplate.ID, "Property Item", ID.NewID, dynamicsPhaseId);
            _db.Add(propertyDbItem);
            var developmentDbItem =
                DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development 1");
            _db.Add(developmentDbItem);
            var phaseDbItem = DevelopmentsHelper.CreatePhasePage(phasePageTemplate.ID, "Phase 1", relatedPhase: dynamicsPhaseId.ToString());
            _db.Add(phaseDbItem);

            var developmentImageRendering = new RenderingReference(new Control());
            var phaseImageRendering = new RenderingReference(new Control());
            var propertyItem = _db.GetItem(propertyDbItem.ID);
            var developmentItem = _db.GetItem(developmentDbItem.ID);
            var phaseItem = _db.GetItem(phaseDbItem.ID);
            var dynamicsPhaseItem = _db.GetItem(dynamicsPhaseDbItem.ID);

            // Substitute methods from repository
            var behavior = Substitute.For<Sitecore.Links.LinkDatabase>();
            behavior.GetReferrers(dynamicsPhaseItem).Returns(new[]
            {
                new Sitecore.Links.ItemLink(phaseItem, Sitecore.FieldIDs.Source, dynamicsPhaseItem,
                    dynamicsPhaseItem.Paths.FullPath)
            });
            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();
            substituteDevelopmentsRepository.GetItem(propertyId).Returns(x => propertyItem);
            substituteDevelopmentsRepository.GetItem(developmentId).Returns(x => developmentItem);
            substituteDevelopmentsRepository.GetItem(dynamicsPhaseId).Returns(x => dynamicsPhaseItem);
            substituteDevelopmentsRepository
                .GetItemRendering(developmentItem, SitecoreItems.Renderings.ImageCarouselID)
                .Returns(x => developmentImageRendering);
            substituteDevelopmentsRepository
                .GetItemRendering(phaseItem, SitecoreItems.Renderings.ImageCarouselID)
                .Returns(x => phaseImageRendering);
            substituteDevelopmentsRepository.GetImageCarouselRenderingSlides(developmentImageRendering)
                .Returns(x => new List<Item>() { developmentItem });
            substituteDevelopmentsRepository.GetImageCarouselRenderingSlides(phaseImageRendering)
                .Returns(x => new List<Item>() { phaseItem });
            substituteDevelopmentsRepository.GetFieldValue(propertyItem, Templates.DynamicsData.Property.Fields.PhaseID)
                .Returns(phaseItem.ID.ToString());

            _dynamicsPhasesSearchService.SearchDynamicsPhase(Arg.Any<IDynamicsPhasesQuery>()).Returns(new DynamicsPhaseItem()
            {
                Id = dynamicsPhaseId
            });

            var propertiesService = new PropertiesService(substituteDevelopmentsRepository, _dictionaryExtensions, _dynamicsPhasesSearchService, _propertiesSearchService, _propertiesCommonService);

            // Act
            using (new Sitecore.FakeDb.Links.LinkDatabaseSwitcher(behavior))
            {
                var result = propertiesService.GetImageCarouselData(developmentId, propertyId);

                // Assert
                Assert.NotNull(result);
                Assert.Single(result.ImageSlides);
                Assert.True(result.ImageSlides.All(x => x.Name == "Phase 1"));
            }
        }

        [Fact]
        public void
            GetImageCarouselData_PropertyWithPhaseWithCarouselAndDevelopmentWithoutCarousel_ReturnsPhaseImageCarousel()
        {
            // Arrange
            var developmentId = ID.NewID;
            var propertyId = ID.NewID;
            var dynamicsPhaseId = ID.NewID;

            // Create templates
            var basePropertiesTemplate = DevelopmentsHelper.CreateBasePropertiesTemplate();
            _db.Add(basePropertiesTemplate);
            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate();
            _db.Add(developmentPageTemplate);
            var phasePageTemplate = DevelopmentsHelper.CreatePhasePageTemplate(basePropertiesTemplate.ID);
            _db.Add(phasePageTemplate);
            var baseDevelopmentTemplateId = DevelopmentsHelper.CreateBaseDynamicsDevelopmentTemplate();
            _db.Add(baseDevelopmentTemplateId);
            var basePhaseTemplateId = DevelopmentsHelper.CreateBaseDynamicsPhaseTemplate();
            _db.Add(basePhaseTemplateId);
            var dynamicsPropertyTemplate =
                DevelopmentsHelper.CreateDynamicsPropertyTemplate(baseDevelopmentTemplateId.ID, basePhaseTemplateId.ID);
            _db.Add(dynamicsPropertyTemplate);

            // Create items
            var dynamicsPhaseDbItem = new DbItem("Phase Item", dynamicsPhaseId, Templates.DynamicsData.Phase.ID);
            _db.Add(dynamicsPhaseDbItem);
            var propertyDbItem = DevelopmentsHelper.CreateDynamicsPropertyItem(dynamicsPropertyTemplate.ID, "Property Item", ID.NewID, dynamicsPhaseId);
            _db.Add(propertyDbItem);
            var developmentDbItem =
                DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development 1");
            _db.Add(developmentDbItem);
            var phaseDbItem = DevelopmentsHelper.CreatePhasePage(phasePageTemplate.ID, "Phase 1", relatedPhase: dynamicsPhaseId.ToString());
            _db.Add(phaseDbItem);

            var phaseImageRendering = new RenderingReference(new Control());
            var propertyItem = _db.GetItem(propertyDbItem.ID);
            var developmentItem = _db.GetItem(developmentDbItem.ID);
            var phaseItem = _db.GetItem(phaseDbItem.ID);
            var dynamicsPhaseItem = _db.GetItem(dynamicsPhaseDbItem.ID);

            // Substitute methods from repository
            var behavior = Substitute.For<Sitecore.Links.LinkDatabase>();
            behavior.GetReferrers(dynamicsPhaseItem).Returns(new[]
            {
                new Sitecore.Links.ItemLink(phaseItem, Sitecore.FieldIDs.Source, dynamicsPhaseItem,
                    dynamicsPhaseItem.Paths.FullPath)
            });
            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();
            substituteDevelopmentsRepository.GetItem(propertyId).Returns(x => propertyItem);
            substituteDevelopmentsRepository.GetItem(developmentId).Returns(x => developmentItem);
            substituteDevelopmentsRepository.GetItem(dynamicsPhaseId).Returns(x => dynamicsPhaseItem);
            substituteDevelopmentsRepository
                .GetItemRendering(phaseItem, SitecoreItems.Renderings.ImageCarouselID)
                .Returns(x => phaseImageRendering);
            substituteDevelopmentsRepository.GetImageCarouselRenderingSlides(phaseImageRendering)
                .Returns(x => new List<Item>());
            substituteDevelopmentsRepository.GetFieldValue(propertyItem, Templates.DynamicsData.Phase.ID)
                .Returns(phaseItem.ID.ToString());
            substituteDevelopmentsRepository.GetFieldValue(propertyItem, Templates.DynamicsData.Property.Fields.PhaseID)
                .Returns(dynamicsPhaseId.ToString());

            _dynamicsPhasesSearchService.SearchDynamicsPhase(Arg.Any<IDynamicsPhasesQuery>()).Returns(new DynamicsPhaseItem()
            {
                Id = dynamicsPhaseId
            });

            var propertiesService = new PropertiesService(substituteDevelopmentsRepository, _dictionaryExtensions, _dynamicsPhasesSearchService, _propertiesSearchService, _propertiesCommonService);

            // Act
            using (new Sitecore.FakeDb.Links.LinkDatabaseSwitcher(behavior))
            {
                var result = propertiesService.GetImageCarouselData(developmentId, propertyId);

                // Assert
                Assert.NotNull(result);
                Assert.Empty(result.ImageSlides);
            }
        }

        [Fact]
        public void
            GetImageCarouselData_PropertyWithPhaseWithoutCarouselAndDevelopmentWithCarousel_ReturnsDevelopmentImageCarousel()
        {
            // Arrange
            var developmentId = ID.NewID;
            var propertyId = ID.NewID;
            var dynamicsPhaseId = ID.NewID;

            // Create templates
            var basePropertiesTemplate = DevelopmentsHelper.CreateBasePropertiesTemplate();
            _db.Add(basePropertiesTemplate);
            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate();
            _db.Add(developmentPageTemplate);
            var phasePageTemplate = DevelopmentsHelper.CreatePhasePageTemplate(basePropertiesTemplate.ID);
            _db.Add(phasePageTemplate);
            var baseDevelopmentTemplateId = DevelopmentsHelper.CreateBaseDynamicsDevelopmentTemplate();
            _db.Add(baseDevelopmentTemplateId);
            var basePhaseTemplateId = DevelopmentsHelper.CreateBaseDynamicsPhaseTemplate();
            _db.Add(basePhaseTemplateId);
            var dynamicsPropertyTemplate =
                DevelopmentsHelper.CreateDynamicsPropertyTemplate(baseDevelopmentTemplateId.ID, basePhaseTemplateId.ID);
            _db.Add(dynamicsPropertyTemplate);

            // Create items
            var dynamicsPhaseDbItem = new DbItem("Phase Item", dynamicsPhaseId, Templates.DynamicsData.Phase.ID);
            _db.Add(dynamicsPhaseDbItem);
            var propertyDbItem = DevelopmentsHelper.CreateDynamicsPropertyItem(dynamicsPropertyTemplate.ID, "Property Item", ID.NewID, dynamicsPhaseId);
            _db.Add(propertyDbItem);
            var developmentDbItem =
                DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development 1");
            _db.Add(developmentDbItem);
            var phaseDbItem = DevelopmentsHelper.CreatePhasePage(phasePageTemplate.ID, "Phase 1", relatedPhase: dynamicsPhaseId.ToString());
            _db.Add(phaseDbItem);

            var developmentImageRendering = new RenderingReference(new Control());
            var propertyItem = _db.GetItem(propertyDbItem.ID);
            var developmentItem = _db.GetItem(developmentDbItem.ID);
            var phaseItem = _db.GetItem(phaseDbItem.ID);
            var dynamicsPhaseItem = _db.GetItem(dynamicsPhaseDbItem.ID);

            // Substitute methods from repository
            var behavior = Substitute.For<Sitecore.Links.LinkDatabase>();
            behavior.GetReferrers(dynamicsPhaseItem).Returns(new[]
            {
                new Sitecore.Links.ItemLink(phaseItem, Sitecore.FieldIDs.Source, dynamicsPhaseItem,
                    dynamicsPhaseItem.Paths.FullPath)
            });
            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();
            substituteDevelopmentsRepository.GetItem(propertyId).Returns(x => propertyItem);
            substituteDevelopmentsRepository.GetItem(developmentId).Returns(x => developmentItem);
            substituteDevelopmentsRepository.GetItem(dynamicsPhaseId).Returns(x => dynamicsPhaseItem);
            substituteDevelopmentsRepository
                .GetItemRendering(developmentItem, SitecoreItems.Renderings.ImageCarouselID)
                .Returns(x => developmentImageRendering);
            substituteDevelopmentsRepository.GetImageCarouselRenderingSlides(developmentImageRendering)
                .Returns(x => new List<Item>() { developmentItem });

            _dynamicsPhasesSearchService.SearchDynamicsPhase(Arg.Any<IDynamicsPhasesQuery>()).Returns(new DynamicsPhaseItem()
            {
                Id = dynamicsPhaseId
            });

            var propertiesService = new PropertiesService(substituteDevelopmentsRepository, _dictionaryExtensions, _dynamicsPhasesSearchService, _propertiesSearchService, _propertiesCommonService);

            // Act
            using (new Sitecore.FakeDb.Links.LinkDatabaseSwitcher(behavior))
            {
                var result = propertiesService.GetImageCarouselData(developmentId, propertyId);

                // Assert
                Assert.NotNull(result);
                Assert.Single(result.ImageSlides);
                Assert.True(result.ImageSlides.All(x => x.Name == "Development 1"));
            }
        }

        #endregion GetImageCarouselData tests

        #region PropertyFeatureArticle tests

        [Fact]
        public void GetPropertyFeatureArticle_DevelopmentItemNotFound_ReturnsEmptyModel()
        {
            // Arrange
            var developmentId = ID.NewID;
            var propertyId = ID.NewID;

            // Create items
            var developmentDbItem = new DbItem("Development Item", ID.NewID, Templates.Pages.DevelopmentPage.ID);
            _db.Add(developmentDbItem);

            var propertyDbItem = new DbItem("Property Item", ID.NewID, Templates.DynamicsData.Property.ID);
            _db.Add(propertyDbItem);

            var developmentItem = _db.GetItem(developmentDbItem.ID);
            var propertyItem = _db.GetItem(propertyDbItem.ID);

            // Substitute methods from repository
            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();

            Queue values = new Queue();
            values.Enqueue(null);
            values.Enqueue(propertyItem);
            substituteDevelopmentsRepository.GetItem(Arg.Any<ID>()).Returns(x => values.Dequeue());

            var substitutePropertiesSearchService = Substitute.For<IPropertiesSearchService>();
            var sequence = Enumerable.Repeat(new PropertyItem(), 1);
            substitutePropertiesSearchService.SearchProperties(new PropertiesQuery()).Returns(x => sequence);

            // Act
            var propertiesService = new PropertiesService(substituteDevelopmentsRepository, _dictionaryExtensions, _dynamicsPhasesSearchService, substitutePropertiesSearchService, _propertiesCommonService);
            var result = propertiesService.GetPropertyFeatureArticle(developmentId, propertyId);

            // Assert
            Assert.Null(result.FeatureArticle);
        }

        [Fact]
        public void GetPropertyFeatureArticle_PropertyItemNotFound_ReturnsEmptyModel()
        {
            var developmentId = ID.NewID;
            var propertyId = ID.NewID;

            // Create items
            var developmentDbItem = new DbItem("Development Item", ID.NewID, Templates.Pages.DevelopmentPage.ID);
            _db.Add(developmentDbItem);

            var propertyDbItem = new DbItem("Property Item", ID.NewID, Templates.DynamicsData.Property.ID);
            _db.Add(propertyDbItem);

            var developmentItem = _db.GetItem(developmentDbItem.ID);
            var propertyItem = _db.GetItem(propertyDbItem.ID);

            // Substitute methods from repository
            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();

            Queue values = new Queue();
            values.Enqueue(developmentItem);
            values.Enqueue(null);
            substituteDevelopmentsRepository.GetItem(Arg.Any<ID>()).Returns(x => values.Dequeue());

            var substitutePropertiesSearchService = Substitute.For<IPropertiesSearchService>();
            var sequence = Enumerable.Repeat(new PropertyItem(), 1);
            substitutePropertiesSearchService.SearchProperties(new PropertiesQuery()).Returns(x => sequence);

            // Act
            var propertiesService = new PropertiesService(substituteDevelopmentsRepository, _dictionaryExtensions, _dynamicsPhasesSearchService, substitutePropertiesSearchService, _propertiesCommonService);
            var result = propertiesService.GetPropertyFeatureArticle(developmentId, propertyId);

            // Assert
            Assert.Null(result.FeatureArticle);
        }

        [Fact]
        public void GetPropertyFeatureArticle_IndexedPropertyNotFound_ReturnsEmptyModel()
        {
            var developmentId = ID.NewID;
            var propertyId = ID.NewID;

            // Create items
            var developmentDbItem = new DbItem("Development Item", ID.NewID, Templates.Pages.DevelopmentPage.ID);
            _db.Add(developmentDbItem);

            var propertyDbItem = new DbItem("Property Item", ID.NewID, Templates.DynamicsData.Property.ID);
            _db.Add(propertyDbItem);

            var developmentItem = _db.GetItem(developmentDbItem.ID);
            var propertyItem = _db.GetItem(propertyDbItem.ID);

            // Substitute methods from repository
            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();

            Queue values = new Queue();
            values.Enqueue(developmentItem);
            values.Enqueue(propertyItem);
            substituteDevelopmentsRepository.GetItem(Arg.Any<ID>()).Returns(x => values.Dequeue());

            var substitutePropertiesSearchService = Substitute.For<IPropertiesSearchService>();
            substitutePropertiesSearchService.SearchProperties(new PropertiesQuery()).Returns(x => null);

            // Act
            var propertiesService = new PropertiesService(substituteDevelopmentsRepository, _dictionaryExtensions, _dynamicsPhasesSearchService, substitutePropertiesSearchService, _propertiesCommonService);
            var result = propertiesService.GetPropertyFeatureArticle(developmentId, propertyId);

            // Assert
            Assert.Null(result.FeatureArticle);
        }

        [Fact]
        public void GetPropertyFeatureArticle__ReturnsFeatureArticle()
        {
            var developmentId = ID.NewID;
            var propertyId = ID.NewID;

            // Create items
            var developmentDbItem = new DbItem("Development Item", ID.NewID, Templates.Pages.DevelopmentPage.ID);
            _db.Add(developmentDbItem);

            var propertyDbItem = new DbItem("Property Item", ID.NewID, Templates.DynamicsData.Property.ID);
            _db.Add(propertyDbItem);

            var featureArticleDbItem = new DbItem("Feature Article Item", ID.NewID, Templates.PlotcodeFeatureArticle.ID);
            _db.Add(featureArticleDbItem);

            var developmentItem = _db.GetItem(developmentDbItem.ID);
            var propertyItem = _db.GetItem(propertyDbItem.ID);
            var featureArticleItem = _db.GetItem(featureArticleDbItem.ID);

            // Substitute methods from repository
            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();

            Queue values = new Queue();
            values.Enqueue(developmentItem);
            values.Enqueue(propertyItem);
            substituteDevelopmentsRepository.GetItem(Arg.Any<ID>()).Returns(x => values.Dequeue());

            var substitutePropertiesSearchService = Substitute.For<IPropertiesSearchService>();
            var sequence = Enumerable.Repeat(new PropertyItem(), 1);
            substitutePropertiesSearchService.SearchProperties(Arg.Any<PropertiesQuery>()).Returns(sequence);

            var expected = new PropertyFeatureArticle();
            expected.FeatureArticle = featureArticleItem;

            substituteDevelopmentsRepository.GetPropertyFeatureArticle(Arg.Any<string>(), Arg.Any<string>()).Returns(expected);

            // Act
            var propertiesService = new PropertiesService(substituteDevelopmentsRepository, _dictionaryExtensions, _dynamicsPhasesSearchService, substitutePropertiesSearchService, _propertiesCommonService);
            var result = propertiesService.GetPropertyFeatureArticle(developmentId, propertyId);

            // Assert
            Assert.Equal(expected, result);
        }

        #endregion PropertyFeatureArticle tests

        private FakeSiteContext SetFakeContext(string culture)
        {
            return new FakeSiteContext(new StringDictionary()
            {
                ["rootPath"] = "/sitecore/content",
                ["culture"] = culture,
                ["database"] = "master",
                ["dictionaryPath"] = "/sitecore/content/BGTenant/GroupWebsite/Home/Data/Dictionary"
            });
        }

        private string FormatPrice(decimal price, FakeSiteContext siteContext)
        {
            var siteCulture = siteContext.Properties["culture"];

            return string.Format(new System.Globalization.CultureInfo(siteCulture), "{0:C0}", price);
        }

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

        #region TradingStandards Support Methods

        private PropertyTradingStandardsInformation GetFreeholdPropertyData()
        {
            return new PropertyTradingStandardsInformation
            {
                TSPropertyECT = 15,
                TSPropertyPotentialECT = 37,
                TSTenure = "Freehold",
                TSServiceChargePaidFrequency = "Monthly",
                TSServiceChargeReviewPeriod = "7 years",
                TSCouncil = "Woking Borough Council",
                TSCouncilTaxBand = "A",
                TSServiceChargeRate = 1.2,
                TSServiceChargeTotalAmount = 1080
            };
        }

        private PropertyTradingStandardsInformation GetLeaseholdPropertyData()
        {
            return new PropertyTradingStandardsInformation
            {
                TSTenure = "Leasehold",
                TSPeppercorn = "No",
                TSGroundRentPaidFrequency = "Quarterly",
                TSGroundRentReviewPeriod = "10 years",
                TSServiceChargePaidFrequency = "Monthly",
                TSServiceChargeReviewPeriod = "5 years",
                TSGroundRent = 400,
                TSServiceChargeRate = 1,
                TSServiceChargeTotalAmount = 1200,
                TSLeaseLength = 990,
                TSCouncil = "Runnymede Borough Council",
                TSCouncilTaxBand = "D",
                TSPropertyECT = 8,
                TSPropertyPotentialECT = 20,
            };
        }

        private PropertyTradingStandardsInformation GetLeaseholdPeppercornPropertyData()
        {
            return new PropertyTradingStandardsInformation
            {
                TSTenure = "Leasehold",
                TSPeppercorn = "Yes",
                TSGroundRentPaidFrequency = "Quarterly",
                TSGroundRentReviewPeriod = "10 years",
                TSServiceChargePaidFrequency = "Monthly",
                TSServiceChargeReviewPeriod = "5 years",
                TSGroundRent = 400,
                TSServiceChargeRate = 1,
                TSServiceChargeTotalAmount = 1200,
                TSLeaseLength = 990,
                TSCouncil = "Runnymede Borough Council",
                TSCouncilTaxBand = "D",
                TSPropertyECT = 8,
                TSPropertyPotentialECT = 20,
            };
        }

        private PropertyTradingStandardsInformation GetSharedOwnershipPropertyData()
        {
            return new PropertyTradingStandardsInformation
            {
                TSTenure = "Shared Ownership",
                TSPeppercorn = "No",
                TSShareBeingSold = 45.5,
                TSAdditionalLiabilities = "Test Additional Liabilities",
                TSGroundRentPaidFrequency = "Quarterly",
                TSGroundRentReviewPeriod = "10 years",
                TSServiceChargePaidFrequency = "Monthly",
                TSServiceChargeReviewPeriod = "5 years",
                TSGroundRent = 400,
                TSServiceChargeRate = 1,
                TSServiceChargeTotalAmount = 1200,
                TSLeaseLength = 990,
                TSBetweenUnitHolders = "Text Between Unit Holders Description",
                TSBetweenUnitHoldersCommonholdAssociation = "Text Between Unit Holders Association Description",
                TSCouncil = "Runnymede Borough Council",
                TSCouncilTaxBand = "D",
                TSPropertyECT = 8,
                TSPropertyPotentialECT = 20,
            };
        }

        private PropertyTradingStandardsInformation GetCommonholdPropertyData()
        {
            return new PropertyTradingStandardsInformation
            {
                TSTenure = "Commonhold",
                TSPeppercorn = "No",
                TSGroundRentPaidFrequency = "Quarterly",
                TSGroundRentReviewPeriod = "10 years",
                TSServiceChargePaidFrequency = "Monthly",
                TSServiceChargeReviewPeriod = "5 years",
                TSGroundRent = 400,
                TSServiceChargeRate = 1,
                TSServiceChargeTotalAmount = 1200,
                TSLeaseLength = 990,
                TSBetweenUnitHolders = "Text Between Unit Holders Description",
                TSBetweenUnitHoldersCommonholdAssociation = "Text Between Unit Holders Association Description",
                TSCouncil = "Runnymede Borough Council",
                TSCouncilTaxBand = "D",
                TSPropertyECT = 8,
                TSPropertyPotentialECT = 20,
            };
        }

        private PropertyTradingStandardsInformation GetEEROnlyPropertyData()
        {
            return new PropertyTradingStandardsInformation
            {
                TSPropertyECT = 10,
                TSPropertyPotentialECT = 30
            };
        }

        private PropertyEnergyEfficiencyRating GetPropertyEnergyEfficiencyRatingData()
        {
            return new PropertyEnergyEfficiencyRating()
            {
                BandName = "A",
                BandColor = "red",
                BandRange = "1-10",
                CurrentEnergyEfficiencyRate = "20",
                Description = "Test description"
            };
        }

        #endregion TradingStandards Support Methods
    }
}