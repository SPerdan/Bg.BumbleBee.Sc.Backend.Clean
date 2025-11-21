using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Services;
using BG.Feature.Developments.Tests.Helpers;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.CookiesManager.Services;
using BG.Foundation.Dictionary.Helpers;
using NSubstitute;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Links;
using Sitecore.Mvc.Presentation;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Xunit;

namespace BG.Feature.Developments.Tests.RepositoriesTests
{
    public class DevelopmentsRepositoryTests : IDisposable
    {
        private readonly Db _db;

        private readonly DevelopmentsRepository _developmentsRepository;

        private readonly IDictionary<string, string> _heading;

        public DevelopmentsRepositoryTests()
        {
            _db = new Db();
            _db.Configuration.Settings[Constants.Property.ReservedStatus] = "Reserved";
            _db.Configuration.Settings[Foundation.BumbleBeeScSettings.Constants.Separators.Underscore] = "_";
            _db.Configuration.Settings[Constants.PropertyFloorPlan.Folder] = "/sitecore/content/media library/Feature/Developments/PropertiesFloorPlan";
            _db.Configuration.Settings[Constants.Property.QueryString] = "?propertyid={0}&developmentid={1}";
            _db.Configuration.Settings[Constants.Property.DisplayReservedStatusPath] = "/PropertiesList/PropertyReservedStatus";

            var substituteDictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            substituteDictionaryExtensions.Dictionary(Arg.Any<string>(), Arg.Any<string>()).Returns("Prices not released");
            substituteDictionaryExtensions.Dictionary("/ViewCommercialUnits", Arg.Any<string>()).Returns("View units");
            substituteDictionaryExtensions.Dictionary("/ViewProperty", Arg.Any<string>()).Returns("View property");
            substituteDictionaryExtensions.Dictionary("/SavedFavoriteProperties/Delete", Arg.Any<string>()).Returns("Delete");
            substituteDictionaryExtensions.Dictionary("/SavedFavoriteProperties/View", Arg.Any<string>()).Returns("View");
            substituteDictionaryExtensions.Dictionary("/PropertiesList/PropertyReservedStatus", "Reserved").Returns("Reserved");

            var substituteMediaItemExtensions = Substitute.For<IMediaItemExtensions>();
            substituteMediaItemExtensions.GetImageUrl(Arg.Any<Item>(), Arg.Any<ID>()).Returns("Test");

            _heading = new Dictionary<string, string>() { { "property_number", "no." },
                { "property_no_of_bedrooms", "bedroom(s)" },
                { "property_price", "price" },
                { "property_style", "design type" },
                { "property_type", "type" },
                { "phase_id", "phase" },
                { "property_estimated_completion", "est. completion" },
                { "property_square_footage", "square footage" },
                { "property_floor", "floor" },
                { "property_status", "status" }
            };
            var substituteCookiesService = Substitute.For<ICookiesService>();

            var properties = new Dictionary<string, string>() { { "apartment", "Apartments" }, { "car_parking", "Car parking" } };
            substituteDictionaryExtensions.DictionaryItems(Arg.Any<string>()).Returns(_heading);
            substituteDictionaryExtensions.DictionaryItems("/TableColumnsName/Properties").Returns(_heading);
            substituteDictionaryExtensions.DictionaryItems("/Types/Development").Returns(properties);

            var substituteDevelopmentsSearchService = Substitute.For<IDevelopmentsSearchService>();

            _developmentsRepository = new DevelopmentsRepository(substituteMediaItemExtensions, substituteDictionaryExtensions, substituteCookiesService, substituteDevelopmentsSearchService);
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

        private FakeSiteContext SetFakeContext(string culture, string extraRootPath = "")
        {
            // Arrange

            return new FakeSiteContext(new StringDictionary
            {
                ["rootPath"] = "/sitecore/content" + extraRootPath,
                ["culture"] = culture,
                ["database"] = "master"
            });
        }

        #region GetAvailableUnitsItems tests

        [Fact]
        public void GetKeyItem_Default_ReturnsAvailableUnitsKey()
        {
            // Arrange
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var baseTitleTemplate = DevelopmentsHelper.CreateBaseTitleTemplate();
            _db.Add(baseTitleTemplate);

            var availableUnitsKeyItemTemplate = DevelopmentsHelper.CreateAvailableUnitsKeyItemTemplate(baseTitleTemplate.ID);
            _db.Add(availableUnitsKeyItemTemplate);

            const string availableUnitsKeyType = "Alternative";
            const string availableUnitsKeyColor = "#008001";

            // Create items
            var availableUnitsKeyDbItem =
                DevelopmentsHelper.CreateAvailableUnitsKeyItem(availableUnitsKeyItemTemplate.ID, "AvailableUnits Key Item", "Alternative", "#008001");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetAvailableUnitsKeyItemFolderPath()}", availableUnitsKeyDbItem);

            var availableUnitsKeyItem =
                _db.Database.GetItem($"{DevelopmentsHelper.GetAvailableUnitsKeyItemFolderPath()}/AvailableUnits Key Item");

            // Act
            var result = _developmentsRepository.GetKeyItem(availableUnitsKeyItem);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(availableUnitsKeyType, result.Type);
            Assert.Equal(availableUnitsKeyColor, result.Color);
        }

        [Fact]
        public void GetUnitItem_Default_ReturnsAvailableUnitsItem()
        {
            // Arrange
            var siteContext = SetFakeContext("en-GB");

            _db.Configuration.Settings[Constants.AvailableUnits.DefaultValueOccupiers] = "Vacant";

            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var baseTitleTemplate = DevelopmentsHelper.CreateBaseTitleTemplate();
            _db.Add(baseTitleTemplate);

            var availableUnitsItemTemplate = DevelopmentsHelper.CreateAvailableUnitsItemTemplate();
            _db.Add(availableUnitsItemTemplate);

            var availableUnitsContainerItemTemplate = DevelopmentsHelper.CreateAvailableUnitsContainerTemplate();
            _db.Add(availableUnitsContainerItemTemplate);

            var availableUnitsKeyItemTemplate = DevelopmentsHelper.CreateAvailableUnitsKeyItemTemplate(baseTitleTemplate.ID);
            _db.Add(availableUnitsKeyItemTemplate);

            var availableUnitsTypeItemTemplate = DevelopmentsHelper.CreateAvailableUnitsTypeItemTemplate(baseTitleTemplate.ID);
            _db.Add(availableUnitsTypeItemTemplate);

            var availableUnitsStatusItemTemplate = DevelopmentsHelper.CreateAvailableUnitsStatusItemTemplate();
            _db.Add(availableUnitsStatusItemTemplate);

            // Create items
            const string unitBlock = "B1";
            const string unitName = "1c";
            const string unitStatus = "Available";
            const decimal unitSquareFootage = 10;
            const string name = "A2";
            const string type = "Retail";
            const string color = "#5946b2";

            var availableUnitsKeyDbItem =
                DevelopmentsHelper.CreateAvailableUnitsKeyItem(availableUnitsKeyItemTemplate.ID, "AvailableUnits Key Item", type, color);
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetAvailableUnitsKeyItemFolderPath()}", availableUnitsKeyDbItem);

            var availableUnitsKeys = $"{availableUnitsKeyDbItem.ID}";

            var availableUnitsTypeDbItem =
                DevelopmentsHelper.CreateAvailableUnitsTypeItem(availableUnitsTypeItemTemplate.ID, "AvailableUnits Type Item", availableUnitsKeyDbItem.ID.ToString(), name);
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetAvailableUnitsTypeItemFolderPath()}", availableUnitsTypeDbItem);

            var availableUnitsTypes = $"{availableUnitsTypeDbItem.ID}";

            var availableUnitsStatusDbItem =
                DevelopmentsHelper.CreateAvailableUnitsStatusItem(availableUnitsStatusItemTemplate.ID, "AvailableUnits Status Item", unitStatus);
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetAvailableUnitsStatusItemFolderPath()}", availableUnitsStatusDbItem);

            var availableUnitsContainerDbItem =
                DevelopmentsHelper.CreateAvailableUnitsContainerItem(availableUnitsContainerItemTemplate.ID, "AvailableUnitsContainer Item", availableUnitsKeys);
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetAvailableUnitsContainerItemFolderPath()}", availableUnitsContainerDbItem);

            var availableUnitsDbItem =
                DevelopmentsHelper.CreateAvailableUnitsItem(availableUnitsItemTemplate.ID, "AvailableUnits Item", unitBlock, unitName, availableUnitsStatusDbItem.ID.ToString(),
                    availableUnitsTypes, null, unitSquareFootage.ToString());
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetAvailableUnitsContainerItemFolderPath()}/AvailableUnitsContainer Item", availableUnitsDbItem);

            var availableUnitsItem =
                _db.Database.GetItem($"{DevelopmentsHelper.GetAvailableUnitsContainerItemFolderPath()}/AvailableUnitsContainer Item/AvailableUnits Item");
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _developmentsRepository.GetUnitItem(availableUnitsItem);

                // Assert
                Assert.NotNull(result);
                Assert.Equal(unitBlock, result.UnitBlock);
                Assert.Equal(unitName, result.UnitName);
                Assert.Equal(unitStatus, result.UnitStatus);
                Assert.Equal(SiteExtensions.FormatNumber(unitSquareFootage), result.UnitSquareFootage);
                Assert.Equal(name, result.UnitTypes.First().Name);
                Assert.Equal(type, result.UnitTypes.First().Type);
                Assert.Equal(color, result.UnitTypes.First().Color);
            }
        }

        [Fact]
        public void GetUnitItem_Default_ReturnsEmptyUnitTypesList()
        {
            // Arrange
            _db.Configuration.Settings[Constants.AvailableUnits.DefaultValueOccupiers] = "Vacant";

            var siteContext = SetFakeContext("en-GB");

            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var baseTitleTemplate = DevelopmentsHelper.CreateBaseTitleTemplate();
            _db.Add(baseTitleTemplate);

            var availableUnitsItemTemplate = DevelopmentsHelper.CreateAvailableUnitsItemTemplate();
            _db.Add(availableUnitsItemTemplate);

            var availableUnitsContainerItemTemplate = DevelopmentsHelper.CreateAvailableUnitsContainerTemplate();
            _db.Add(availableUnitsContainerItemTemplate);

            // Create items
            var availableUnitsContainerDbItem =
                DevelopmentsHelper.CreateAvailableUnitsContainerItem(availableUnitsContainerItemTemplate.ID,
                    "AvailableUnitsContainer Item");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetAvailableUnitsContainerItemFolderPath()}",
                availableUnitsContainerDbItem);

            var availableUnitsDbItem =
                DevelopmentsHelper.CreateAvailableUnitsItem(availableUnitsItemTemplate.ID, "AvailableUnits Item");
            DevelopmentsHelper.InsertItemAtPath(_db,
                $"{DevelopmentsHelper.GetAvailableUnitsContainerItemFolderPath()}/AvailableUnitsContainer Item",
                availableUnitsDbItem);

            var availableUnitsItem =
                _db.Database.GetItem(
                    $"{DevelopmentsHelper.GetAvailableUnitsContainerItemFolderPath()}/AvailableUnitsContainer Item/AvailableUnits Item");

            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _developmentsRepository.GetUnitItem(availableUnitsItem);

                // Assert
                Assert.NotNull(result);
                Assert.Empty(result.UnitTypes);
            }
        }

        [Fact]
        public void GetSource_Default_ReturnsContextItem()
        {
            // Arrange
            _db.Configuration.Settings[Constants.AvailableUnits.DefaultValueOccupiers] = "Vacant";
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var baseTitleTemplate = DevelopmentsHelper.CreateBaseTitleTemplate();
            _db.Add(baseTitleTemplate);

            var availableUnitsItemTemplate = DevelopmentsHelper.CreateAvailableUnitsItemTemplate();
            _db.Add(availableUnitsItemTemplate);

            var availableUnitsContainerItemTemplate = DevelopmentsHelper.CreateAvailableUnitsContainerTemplate();
            _db.Add(availableUnitsContainerItemTemplate);

            // Create items
            var availableUnitsContainerDbItem =
                DevelopmentsHelper.CreateAvailableUnitsContainerItem(availableUnitsContainerItemTemplate.ID, "AvailableUnitsContainer Item");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetAvailableUnitsContainerItemFolderPath()}", availableUnitsContainerDbItem);

            var dataSourceComponent =
                _db.Database.GetItem($"{DevelopmentsHelper.GetAvailableUnitsContainerItemFolderPath()}/AvailableUnitsContainer Item");

            // Act
            var result = _developmentsRepository.GetSource(dataSourceComponent.ID.ToString());

            // Assert
            Assert.NotNull(result);
            Assert.Equal(dataSourceComponent.ID, result.ID);
        }

        [Fact]
        public void GetSource_DataSourceItemNull_ReturnsNull()
        {
            // Act
            var result = _developmentsRepository.GetSource(null);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetHeadings_Default_ReturnsData()
        {
            // Act
            var result = _developmentsRepository.GetHeadings("/TableColumnsName/Properties");

            // Assert
            Assert.Equal(_heading.Count, result.Count);
        }

        #endregion GetAvailableUnitsItems tests

        #region GetPhase tests

        [Fact]
        public void GetPhase_Default_ReturnsPhase()
        {
            // Arrange
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var basePropertiesTemplate = DevelopmentsHelper.CreateBasePropertiesTemplate();
            _db.Add(basePropertiesTemplate);

            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate(basePropertiesTemplate.ID);
            _db.Add(developmentPageTemplate);

            var phasePageTemplate = DevelopmentsHelper.CreatePhasePageTemplate(basePropertiesTemplate.ID);
            _db.Add(phasePageTemplate);

            var developmentPageDbItem =
                DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development Page 1", string.Empty);
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), developmentPageDbItem);

            var phaseDbItem1 = DevelopmentsHelper.CreatePhasePage(phasePageTemplate.ID, "Phase Page 1", "Affinity House", "True");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1", phaseDbItem1);

            var phasePageItem =
                _db.Database.GetItem($"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1/Phase Page 1");

            using (new ContextItemSwitcher(phasePageItem))
            {
                // Act
                var result = _developmentsRepository.GetPhase(phasePageItem);

                // Assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetPhasesList_ContextItemNull_ReturnsNull()
        {
            // Arrange
            var siteContext = SetFakeContext("en-GB");
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _developmentsRepository.GetPhase(null);

                // Assert
                Assert.Null(result);
            }
        }

        #endregion GetPhase tests

        #region GetSiblingPhases tests

        [Fact]
        public void GetSiblingPhases_DevelopmentPage_ReturnsSiblingPhases()
        {
            // Arrange
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var basePropertiesTemplate = DevelopmentsHelper.CreateBasePropertiesTemplate();
            _db.Add(basePropertiesTemplate);

            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate(basePropertiesTemplate.ID);
            _db.Add(developmentPageTemplate);

            var phasePageTemplate = DevelopmentsHelper.CreatePhasePageTemplate(basePropertiesTemplate.ID);
            _db.Add(phasePageTemplate);

            var developmentPageDbItem =
                DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development Page 1", string.Empty);
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), developmentPageDbItem);

            var phaseDbItem1 = DevelopmentsHelper.CreatePhasePage(phasePageTemplate.ID, "Phase Page 1", "Affinity House", "True");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1", phaseDbItem1);

            var phaseDbItem2 = DevelopmentsHelper.CreatePhasePage(phasePageTemplate.ID, "Phase Page 2", "Apartment House", "False");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1", phaseDbItem2);

            var developmentDbItemTest = DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development Page Test", string.Empty);
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1", developmentDbItemTest);

            var developmentPageItem =
                _db.Database.GetItem($"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1");

            using (new ContextItemSwitcher(developmentPageItem))
            {
                // Act
                var result = _developmentsRepository.GetSiblingPhases(developmentPageItem);

                // Assert
                Assert.NotNull(result);
                Assert.Equal(2, result.Count());
            }
        }

        [Fact]
        public void GetSiblingPhases_PhasePage_ReturnsSiblingPhases()
        {
            // Arrange
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var basePropertiesTemplate = DevelopmentsHelper.CreateBasePropertiesTemplate();
            _db.Add(basePropertiesTemplate);

            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate(basePropertiesTemplate.ID);
            _db.Add(developmentPageTemplate);

            var phasePageTemplate = DevelopmentsHelper.CreatePhasePageTemplate(basePropertiesTemplate.ID);
            _db.Add(phasePageTemplate);

            var developmentPageDbItem =
                DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development Page 1", string.Empty);
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), developmentPageDbItem);

            var phaseDbItem1 = DevelopmentsHelper.CreatePhasePage(phasePageTemplate.ID, "Phase Page 1", "Affinity House", "True");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1", phaseDbItem1);

            var phaseDbItem2 = DevelopmentsHelper.CreatePhasePage(phasePageTemplate.ID, "Phase Page 2", "Apartment House", "False");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1", phaseDbItem2);

            var developmentDbItemTest = DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development Page Test", string.Empty);
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1", developmentDbItemTest);

            var phasePageItem =
                _db.Database.GetItem($"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1/Phase Page 2");

            using (new ContextItemSwitcher(phasePageItem))
            {
                // Act
                var result = _developmentsRepository.GetSiblingPhases(phasePageItem);

                // Assert
                Assert.NotNull(result);
                Assert.Single(result);
            }
        }

        [Fact]
        public void GetSiblingPhases_RandomPage_ReturnsNull()
        {
            // Arrange
            DevelopmentsHelper.SetDefaultStructure(_db);

            var randomPageItem =
                _db.Database.GetItem(DevelopmentsHelper.GetDevelopmentPagesFolderPath());

            using (new ContextItemSwitcher(randomPageItem))
            {
                // Act
                var result = _developmentsRepository.GetSiblingPhases(randomPageItem);

                // Assert
                Assert.Empty(result);
            }
        }

        [Fact]
        public void GetSiblingPhases_ContextItemNull_ReturnsNull()
        {
            // Arrange
            var siteContext = SetFakeContext("en-GB");
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _developmentsRepository.GetSiblingPhases(null);

                // Assert
                Assert.Empty(result);
            }
        }

        #endregion GetSiblingPhases tests

        #region GetLocalAreaItems tests

        [Fact]
        public void GetLocalAreaItems_Default_ReturnsLocalAreaItems()
        {
            // Arrange
            var siteContext = SetFakeContext(null);
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var baseTitleTemplate = DevelopmentsHelper.CreateBaseTitleTemplate();
            _db.Add(baseTitleTemplate);

            var categoryItemTemplate = DevelopmentsHelper.CreateCategoryItemTemplate();
            _db.Add(categoryItemTemplate);

            var subCategoryItemTemplate = DevelopmentsHelper.CreateSubCategoryItemTemplate(baseTitleTemplate.ID);
            _db.Add(subCategoryItemTemplate);

            var localAreaItemTemplate = DevelopmentsHelper.CreateLocalAreaItemTemplate();
            _db.Add(localAreaItemTemplate);

            var localAreasTemplate = DevelopmentsHelper.CreateLocalAreasTemplate(baseTitleTemplate.ID);
            _db.Add(localAreasTemplate);

            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate();
            _db.Add(developmentPageTemplate);

            // Create items
            var categoryItemDbItem1 = DevelopmentsHelper.CreateCategoryItem(categoryItemTemplate.ID, "Category Item 1", "Culture");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetCategoryItemFolderPath()}", categoryItemDbItem1);

            var subcategoryItemDbItem1 = DevelopmentsHelper.CreateSubCategoryItem(subCategoryItemTemplate.ID, "SubCategory Item 1", "Airports");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetSubCategoryItemFolderPath()}", subcategoryItemDbItem1);

            var localAreaItemDbItem1 = DevelopmentsHelper.CreateLocalAreaItem(localAreaItemTemplate.ID, "Local Area Item 1", "Elmsleigh Shopping Centre", "62 South Street, Staines-Upon-Thames",
                "TW18 4QB", "51.43237", "-0.50899", categoryItemDbItem1.ID.ToString(), subcategoryItemDbItem1.ID.ToString());
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetLocalAreaItemFolderPath()}", localAreaItemDbItem1);

            var localAreasItems = $"{localAreaItemDbItem1.ID}";

            var localAreasDbItem1 = DevelopmentsHelper.CreateLocalAreas(localAreasTemplate.ID, "Local Areas Item 1", "Local Area", localAreasItems);
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetLocalAreasItemFolderPath()}", localAreasDbItem1);

            var localAreaDataSource = _db.Database.GetItem(DevelopmentsHelper.GetLocalAreasItemFolderPath() + "/Local Areas Item 1");

            var developmentPageDbItem =
                DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development Page 1", title: "Grand Union", latitude: "51.4311777926", longitude: "-0.9763324239",
                    marketingLatitude: "51.425972", marketingLongitude: "-0.994400");
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), developmentPageDbItem);

            var developmentPage = _db.Database.GetItem(DevelopmentsHelper.GetDevelopmentPagesFolderPath() + "/Development Page 1");

            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _developmentsRepository.GetLocalAreaItems(localAreaDataSource.ID.ToString(), developmentPage);

                // Assert
                Assert.NotNull(result);
                Assert.Single(result.Categories);
                Assert.Collection(result.Categories, x => Assert.Single(x.Subcategories));
                Assert.Equal("Grand Union", result.Development.Name);
                Assert.Equal(51.4311777926, result.Development.Latitude);
                Assert.Equal(-0.9763324239, result.Development.Longitude);
                Assert.Equal(51.425972, result.Development.MarketingLatitude);
                Assert.Equal(-0.994400, result.Development.MarketingLongitude);
            }
        }

        [Fact]
        public void GetLocalAreaItems_NullSubCategoryAndNullCategory_ReturnsLocalAreaItems()
        {
            // Arrange
            var siteContext = SetFakeContext(null);
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var baseTitleTemplate = DevelopmentsHelper.CreateBaseTitleTemplate();
            _db.Add(baseTitleTemplate);

            var categoryItemTemplate = DevelopmentsHelper.CreateCategoryItemTemplate();
            _db.Add(categoryItemTemplate);

            var localAreaItemTemplate = DevelopmentsHelper.CreateLocalAreaItemTemplate();
            _db.Add(localAreaItemTemplate);

            var localAreasTemplate = DevelopmentsHelper.CreateLocalAreasTemplate(baseTitleTemplate.ID);
            _db.Add(localAreasTemplate);

            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate();
            _db.Add(developmentPageTemplate);

            //Create items
            var localAreaItemDbItem1 = DevelopmentsHelper.CreateLocalAreaItem(localAreaItemTemplate.ID, "Local Area Item 1", "Elmsleigh Shopping Centre", "62 South Street, Staines-Upon-Thames",
                "TW18 4QB", "51.43237", "-0.50899", null, null);
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetLocalAreaItemFolderPath()}", localAreaItemDbItem1);

            var localAreasItems = $"{localAreaItemDbItem1.ID}";

            var localAreasDbItem1 = DevelopmentsHelper.CreateLocalAreas(localAreasTemplate.ID, "Local Areas Item 1", "Local Area", localAreasItems);
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetLocalAreasItemFolderPath()}", localAreasDbItem1);

            var localAreaDataSource = _db.Database.GetItem(DevelopmentsHelper.GetLocalAreasItemFolderPath() + "/Local Areas Item 1");

            var developmentPageDbItem =
                DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development Page 1", title: "Grand Union", latitude: "51.4311777926", longitude: "-0.9763324239",
                    marketingLatitude: "51.425972", marketingLongitude: "-0.994400");
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), developmentPageDbItem);

            var developmentPage = _db.Database.GetItem(DevelopmentsHelper.GetDevelopmentPagesFolderPath() + "/Development Page 1");

            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _developmentsRepository.GetLocalAreaItems(localAreaDataSource.ID.ToString(), developmentPage);

                // Assert
                Assert.NotNull(result);
                Assert.Empty(result.Categories);
                Assert.Equal("Grand Union", result.Development.Name);
                Assert.Equal(51.4311777926, result.Development.Latitude);
                Assert.Equal(-0.9763324239, result.Development.Longitude);
                Assert.Equal(51.425972, result.Development.MarketingLatitude);
                Assert.Equal(-0.994400, result.Development.MarketingLongitude);
            }
        }

        [Fact]
        public void GetLocalAreaItems_NullPageDevelopmentId_ReturnsNull()
        {
            // Arrange
            var siteContext = SetFakeContext(null);
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var baseTitleTemplate = DevelopmentsHelper.CreateBaseTitleTemplate();
            _db.Add(baseTitleTemplate);

            var categoryItemTemplate = DevelopmentsHelper.CreateCategoryItemTemplate();
            _db.Add(categoryItemTemplate);

            var subCategoryItemTemplate = DevelopmentsHelper.CreateSubCategoryItemTemplate(baseTitleTemplate.ID);
            _db.Add(subCategoryItemTemplate);

            var localAreaItemTemplate = DevelopmentsHelper.CreateLocalAreaItemTemplate();
            _db.Add(localAreaItemTemplate);

            var localAreasTemplate = DevelopmentsHelper.CreateLocalAreasTemplate(baseTitleTemplate.ID);
            _db.Add(localAreasTemplate);

            //Create items
            var categoryItemDbItem1 = DevelopmentsHelper.CreateCategoryItem(categoryItemTemplate.ID, "Category Item 1", "Culture");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetCategoryItemFolderPath()}", categoryItemDbItem1);

            var subcategoryItemDbItem1 = DevelopmentsHelper.CreateSubCategoryItem(subCategoryItemTemplate.ID, "SubCategory Item 1", "Airports");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetSubCategoryItemFolderPath()}", subcategoryItemDbItem1);

            var localAreaItemDbItem1 = DevelopmentsHelper.CreateLocalAreaItem(localAreaItemTemplate.ID, "Local Area Item 1", "Elmsleigh Shopping Centre", "62 South Street, Staines-Upon-Thames",
                "TW18 4QB", "51.43237", "-0.50899", categoryItemDbItem1.ID.ToString(), subcategoryItemDbItem1.ID.ToString());
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetLocalAreaItemFolderPath()}", localAreaItemDbItem1);

            var localAreasItems = $"{localAreaItemDbItem1.ID}";

            var localAreasDbItem1 = DevelopmentsHelper.CreateLocalAreas(localAreasTemplate.ID, "Local Areas Item 1", "Local Area", localAreasItems);
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetLocalAreasItemFolderPath()}", localAreasDbItem1);

            var localAreaDataSource = _db.Database.GetItem(DevelopmentsHelper.GetLocalAreasItemFolderPath() + "/Local Areas Item 1");

            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _developmentsRepository.GetLocalAreaItems(localAreaDataSource.ID.ToString(),
                    null);

                // Assert
                Assert.Null(result);
            }
        }

        [Fact]
        public void GetLocalAreaItems_NullDataSource_ReturnsNull()
        {
            // Arrange
            var siteContext = SetFakeContext(null);
            DevelopmentsHelper.SetDefaultStructure(_db);

            var basePropertiesTemplate = DevelopmentsHelper.CreateBasePropertiesTemplate();
            _db.Add(basePropertiesTemplate);

            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate(basePropertiesTemplate.ID);
            _db.Add(developmentPageTemplate);

            var developmentPageDbItem =
                DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development Page 1", title: "Grand Union", latitude: "51.4311777926", longitude: "-0.9763324239",
                    marketingLatitude: "51.425972", marketingLongitude: "-0.994400");
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), developmentPageDbItem);

            var developmentPage = _db.Database.GetItem(DevelopmentsHelper.GetDevelopmentPagesFolderPath() + "/Development Page 1");

            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _developmentsRepository.GetLocalAreaItems(null, developmentPage);

                // Assert
                Assert.Null(result);
            }
        }

        [Fact]
        public void GetLocalAreaItems_NullPageDevelopmentIdAndNullDataSource_ReturnsNull()
        {
            // Act
            var result = _developmentsRepository.GetLocalAreaItems(null, null);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetLocalAreaItems_AlphabeticalOrdering_ReturnsLocalAreaItems()
        {
            // Arrange
            var siteContext = SetFakeContext(null);
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var baseTitleTemplate = DevelopmentsHelper.CreateBaseTitleTemplate();
            _db.Add(baseTitleTemplate);

            var categoryItemTemplate = DevelopmentsHelper.CreateCategoryItemTemplate();
            _db.Add(categoryItemTemplate);

            var subCategoryItemTemplate = DevelopmentsHelper.CreateSubCategoryItemTemplate(baseTitleTemplate.ID);
            _db.Add(subCategoryItemTemplate);

            var localAreaItemTemplate = DevelopmentsHelper.CreateLocalAreaItemTemplate();
            _db.Add(localAreaItemTemplate);

            var localAreasTemplate = DevelopmentsHelper.CreateLocalAreasTemplate(baseTitleTemplate.ID);
            _db.Add(localAreasTemplate);

            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate();
            _db.Add(developmentPageTemplate);

            // Create Categories
            var categoryItemDbItem1 = DevelopmentsHelper.CreateCategoryItem(categoryItemTemplate.ID, "Category Item 1", "Z Category Value");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetCategoryItemFolderPath()}", categoryItemDbItem1);

            var categoryItemDbItem2 = DevelopmentsHelper.CreateCategoryItem(categoryItemTemplate.ID, "Category Item 2", "L Category Value");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetCategoryItemFolderPath()}", categoryItemDbItem2);

            var categoryItemDbItem3 = DevelopmentsHelper.CreateCategoryItem(categoryItemTemplate.ID, "Category Item 3", "B Category Value");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetCategoryItemFolderPath()}", categoryItemDbItem3);

            // Create SubCategories
            var subcategoryItemDbItem1 = DevelopmentsHelper.CreateSubCategoryItem(
                subCategoryItemTemplate.ID, "SubCategory Item 1", "P SubCategory Value");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetSubCategoryItemFolderPath()}", subcategoryItemDbItem1);

            var subcategoryItemDbItem2 = DevelopmentsHelper.CreateSubCategoryItem(
                subCategoryItemTemplate.ID, "SubCategory Item 2", "Z SubCategory Value");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetSubCategoryItemFolderPath()}", subcategoryItemDbItem2);

            var subcategoryItemDbItem3 = DevelopmentsHelper.CreateSubCategoryItem(
                subCategoryItemTemplate.ID, "SubCategory Item 3", "B SubCategory Value");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetSubCategoryItemFolderPath()}", subcategoryItemDbItem3);

            var subcategoryItemDbItem4 = DevelopmentsHelper.CreateSubCategoryItem(
                subCategoryItemTemplate.ID, "SubCategory Item 4", "N SubCategory Value");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetSubCategoryItemFolderPath()}", subcategoryItemDbItem4);

            // Local Area Items
            var localAreaItemDbItem1 = DevelopmentsHelper.CreateLocalAreaItem(
                localAreaItemTemplate.ID, "Local Area Item Name 01", "Name Field", "Address Field", "Post Code", "0.000000", "0.000000",
                categoryItemDbItem1.ID.ToString(), subcategoryItemDbItem1.ID.ToString());
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetLocalAreaItemFolderPath()}", localAreaItemDbItem1);

            var localAreaItemDbItem2 = DevelopmentsHelper.CreateLocalAreaItem(
                localAreaItemTemplate.ID, "Local Area Item Name 02", "Name Field", "Address Field", "Post Code", "0.000000", "0.000000",
                categoryItemDbItem1.ID.ToString(), subcategoryItemDbItem2.ID.ToString());
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetLocalAreaItemFolderPath()}", localAreaItemDbItem2);

            var localAreaItemDbItem3 = DevelopmentsHelper.CreateLocalAreaItem(
                localAreaItemTemplate.ID, "Local Area Item Name 03", "Name Field", "Address Field", "Post Code", "0.000000", "0.000000",
                categoryItemDbItem1.ID.ToString(), subcategoryItemDbItem3.ID.ToString());
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetLocalAreaItemFolderPath()}", localAreaItemDbItem3);

            var localAreaItemDbItem4 = DevelopmentsHelper.CreateLocalAreaItem(
                localAreaItemTemplate.ID, "Local Area Item Name 04", "Name Field", "Address Field", "Post Code", "0.000000", "0.000000",
                categoryItemDbItem1.ID.ToString(), subcategoryItemDbItem4.ID.ToString());
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetLocalAreaItemFolderPath()}", localAreaItemDbItem4);

            var localAreaItemDbItem5 = DevelopmentsHelper.CreateLocalAreaItem(
                localAreaItemTemplate.ID, "Local Area Item Name 05", "Name Field", "Address Field", "Post Code", "0.000000", "0.000000",
                categoryItemDbItem2.ID.ToString(), subcategoryItemDbItem1.ID.ToString());
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetLocalAreaItemFolderPath()}", localAreaItemDbItem5);

            var localAreaItemDbItem6 = DevelopmentsHelper.CreateLocalAreaItem(
                localAreaItemTemplate.ID, "Local Area Item Name 05", "Name Field", "Address Field", "Post Code", "0.000000", "0.000000",
                categoryItemDbItem2.ID.ToString(), subcategoryItemDbItem2.ID.ToString());
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetLocalAreaItemFolderPath()}", localAreaItemDbItem6);

            var localAreaItemDbItem7 = DevelopmentsHelper.CreateLocalAreaItem(
                localAreaItemTemplate.ID, "Local Area Item Name 05", "Name Field", "Address Field", "Post Code", "0.000000", "0.000000",
                categoryItemDbItem2.ID.ToString(), subcategoryItemDbItem3.ID.ToString());
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetLocalAreaItemFolderPath()}", localAreaItemDbItem7);

            var localAreaItemDbItem8 = DevelopmentsHelper.CreateLocalAreaItem(
                localAreaItemTemplate.ID, "Local Area Item Name 05", "Name Field", "Address Field", "Post Code", "0.000000", "0.000000",
                categoryItemDbItem3.ID.ToString(), subcategoryItemDbItem1.ID.ToString());
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetLocalAreaItemFolderPath()}", localAreaItemDbItem8);

            var localAreaItemDbItem9 = DevelopmentsHelper.CreateLocalAreaItem(
                localAreaItemTemplate.ID, "Local Area Item Name 05", "Name Field", "Address Field", "Post Code", "0.000000", "0.000000",
                categoryItemDbItem3.ID.ToString(), subcategoryItemDbItem2.ID.ToString());
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetLocalAreaItemFolderPath()}", localAreaItemDbItem9);

            var localAreasItems = $"{localAreaItemDbItem1.ID}|{localAreaItemDbItem2.ID}|{localAreaItemDbItem3.ID}|{localAreaItemDbItem4.ID}";
            localAreasItems += $"|{localAreaItemDbItem5.ID}|{localAreaItemDbItem6.ID}|{localAreaItemDbItem7.ID}";
            localAreasItems += $"|{localAreaItemDbItem8.ID}|{localAreaItemDbItem9.ID}";

            var localAreasDbItem1 = DevelopmentsHelper.CreateLocalAreas(localAreasTemplate.ID, "Local Areas Item 1", "Local Area", localAreasItems);
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetLocalAreasItemFolderPath()}", localAreasDbItem1);

            var localAreaDataSource = _db.Database.GetItem(DevelopmentsHelper.GetLocalAreasItemFolderPath() + "/Local Areas Item 1");

            var developmentPageDbItem =
                DevelopmentsHelper.CreateDevelopmentPage(
                    developmentPageTemplate.ID, "Development Page 1",
                    title: "Test Development Name",
                    latitude: "0.000000",
                    longitude: "0.000000",
                    marketingLatitude: "0.000000",
                    marketingLongitude: "0.000000"
                );
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), developmentPageDbItem);

            var developmentPage = _db.Database.GetItem(DevelopmentsHelper.GetDevelopmentPagesFolderPath() + "/Development Page 1");

            // Expected Results
            const string categoryDisplayOrder = "B Category Value,L Category Value,Z Category Value";
            const string subCategoryDisplayOrder01 = "P SubCategory Value,Z SubCategory Value";
            const string subCategoryDisplayOrder02 = "B SubCategory Value,P SubCategory Value,Z SubCategory Value";
            const string subCategoryDisplayOrder03 = "B SubCategory Value,N SubCategory Value,P SubCategory Value,Z SubCategory Value";

            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _developmentsRepository.GetLocalAreaItems(localAreaDataSource.ID.ToString(), developmentPage);

                // Assert
                Assert.NotNull(result);
                Assert.Equal(3, result.Categories.Count());
                Assert.Equal(categoryDisplayOrder, String.Join(",", result.Categories.Select(c => c.Title)));
                Assert.Equal(subCategoryDisplayOrder01, String.Join(",", result.Categories.ElementAt(0).Subcategories.Select(sc => sc.Title)));
                Assert.Equal(subCategoryDisplayOrder02, String.Join(",", result.Categories.ElementAt(1).Subcategories.Select(sc => sc.Title)));
                Assert.Equal(subCategoryDisplayOrder03, String.Join(",", result.Categories.ElementAt(2).Subcategories.Select(sc => sc.Title)));
            }
        }

        #endregion GetLocalAreaItems tests

        #region DevelopmentsSearchBar

        [Fact]
        public void GetRenderingDataSourceItem_Default_ReturnsItem()
        {
            // Arrange
            var dbDataSourceItem = new DbItem("Item", ID.NewID, Templates.DevelopmentsSearchBar.ID);
            _db.Add(dbDataSourceItem);

            var dataSourceItem = _db.GetItem(dbDataSourceItem.ID);

            var siteContext = SetFakeContext(null);

            using (new SiteContextSwitcher(siteContext))
            {
                // Inject expected item in Context
                using (RenderingContext.EnterContext(new Rendering { Item = dataSourceItem, DataSource = dataSourceItem.ID.ToString() }))
                {
                    // Act
                    var result = _developmentsRepository.GetRenderingDataSourceItem();

                    // Assert
                    Assert.Equal(Templates.DevelopmentsSearchBar.ID, result.TemplateID);
                    Assert.Equal(dbDataSourceItem.ID, result.ID);
                }
            }
        }

        [Fact]
        public void GetRenderingDataSourceItem_Default_ReturnsNull()
        {
            // Act
            // No Rendering initialized, exception occurs in tested method
            var result = _developmentsRepository.GetRenderingDataSourceItem();

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetSearchBarFilters_Default_ReturnsItems()
        {
            // Arrange
            var dbFilterFolderItem = DevelopmentsHelper.SetSearchBarFilters();
            _db.Add(dbFilterFolderItem);

            var filterFolderItem = _db.GetItem(dbFilterFolderItem.ID);

            var siteContext = SetFakeContext(null);

            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _developmentsRepository.GetSearchBarFilters("/sitecore/content/Bedrooms");

                // Assert
                Assert.Equal(filterFolderItem.Children.Count, result.Count());
            }
        }

        [Fact]
        public void GetSearchBarFilters_Default_ReturnsNull()
        {
            // Arrange
            var siteContext = SetFakeContext(null);

            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _developmentsRepository.GetSearchBarFilters("/sitecore/content/Bedrooms");

                // Assert
                Assert.NotNull(result);
                Assert.Empty(result);
            }
        }

        [Fact]
        public void GetMapPinIcons_Default_ReturnsValue()
        {
            var dbItem = new DbItem("Item", ID.NewID)
            {
                new DbField("Normal Pin Image", Templates.SearchResultsPin.Fields.NormalPinImage)
                {
                    Value = "Test"
                },
                new DbField("Hover Pin Image", Templates.SearchResultsPin.Fields.HoverPinImage)
            };

            _db.Add(dbItem);

            var siteContext = SetFakeContext(null);

            using (new SiteContextSwitcher(siteContext))
            {
                var result = _developmentsRepository.GetMapPinIcons("/sitecore/content/Item");

                Assert.NotNull(result);
                Assert.NotNull(result.NormalIconPin);
                Assert.NotNull(result.HoverIconPin);
            }
        }

        [Fact]
        public void GetMapPinIcons_NoItem_ReturnsEmptyValue()
        {
            var siteContext = SetFakeContext(null);

            using (new SiteContextSwitcher(siteContext))
            {
                var result = _developmentsRepository.GetMapPinIcons("/sitecore/content/Item");

                Assert.NotNull(result);
                Assert.Null(result.NormalIconPin);
                Assert.Null(result.HoverIconPin);
            }
        }

        [Fact]
        public void GetMapPinIcons_NoSiteContext_ReturnsEmptyValue()
        {
            Context.Database = null;
            var result = _developmentsRepository.GetMapPinIcons("/sitecore/content/Item");

            Assert.NotNull(result);
            Assert.Null(result.NormalIconPin);
            Assert.Null(result.HoverIconPin);
        }

        #endregion DevelopmentsSearchBar

        #region RelatedDevelopments

        #region GetDevelopmentCoordinates tests

        [Fact]
        public void GetDevelopmentCoordinates_DevelopmentItem_ReturnsDevelopmentCoordinates()
        {
            // Arrange
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate();
            _db.Add(developmentPageTemplate);

            const string latitude = "46.765467";
            const string longitude = "23.557875";
            var developmentPageItem =
                DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development Page 1", latitude: latitude, longitude: longitude);
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), developmentPageItem);

            var developmentPage =
                _db.Database.GetItem($"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1");
            Context.Item = developmentPage;

            // Act
            var result = _developmentsRepository.GetDevelopmentCoordinates();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(latitude, result.Latitude.ToString(CultureInfo.InvariantCulture));
            Assert.Equal(longitude, result.Longitude.ToString(CultureInfo.InvariantCulture));
        }

        [Fact]
        public void GetDevelopmentCoordinates_PhaseItem_ReturnsDevelopmentCoordinates()
        {
            // Arrange
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate();
            _db.Add(developmentPageTemplate);
            var phasePageTemplate = DevelopmentsHelper.CreatePhasePageTemplate();
            _db.Add(phasePageTemplate);

            const string latitude = "46.765467";
            const string longitude = "23.557875";
            var developmentPageItem =
                DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development Page 1", latitude: latitude, longitude: longitude);
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), developmentPageItem);
            var phasePageItem = DevelopmentsHelper.CreatePhasePage(phasePageTemplate.ID, "Phase Page 1");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1", phasePageItem);

            var phasePage =
                _db.Database.GetItem($"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1/Phase Page 1");
            Context.Item = _db.GetItem(phasePage.ID);

            // Act
            var result = _developmentsRepository.GetDevelopmentCoordinates();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(latitude, result.Latitude.ToString(CultureInfo.InvariantCulture));
            Assert.Equal(longitude, result.Longitude.ToString(CultureInfo.InvariantCulture));
        }

        [Fact]
        public void GetDevelopmentCoordinates_NullContextItem_ReturnsNull()
        {
            // Assert
            Context.Item = null;

            // Act
            var result = _developmentsRepository.GetDevelopmentCoordinates();

            // Assert
            Assert.Null(result);
        }

        #endregion GetDevelopmentCoordinates tests

        #endregion RelatedDevelopments

        #region GetCommercialUnitsList tests

        [Fact]
        public void PopulateCommercialUnitItemDetails_Default_ReturnCommercialUnitItem()
        {
            // Arrange
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var commercialUnitsTemplate = DevelopmentsHelper.CreateCommercialUnitsTemplate();
            _db.Add(commercialUnitsTemplate);

            var commercialUnitPageItemTemplate = DevelopmentsHelper.CreateCommercialUnitPageItemTemplate();
            _db.Add(commercialUnitPageItemTemplate);

            var baseTitleTemplate = DevelopmentsHelper.CreateBaseTitleTemplate();
            _db.Add(baseTitleTemplate);

            var availableUnitsItemTemplate = DevelopmentsHelper.CreateAvailableUnitsItemTemplate();
            _db.Add(availableUnitsItemTemplate);

            var availableUnitsContainerItemTemplate = DevelopmentsHelper.CreateAvailableUnitsContainerTemplate();
            _db.Add(availableUnitsContainerItemTemplate);

            var availableUnitsKeyItemTemplate = DevelopmentsHelper.CreateAvailableUnitsKeyItemTemplate(baseTitleTemplate.ID);
            _db.Add(availableUnitsKeyItemTemplate);

            var availableUnitsTypeItemTemplate = DevelopmentsHelper.CreateAvailableUnitsTypeItemTemplate(baseTitleTemplate.ID);
            _db.Add(availableUnitsTypeItemTemplate);

            var availableUnitsOccupiersItemTemplate = DevelopmentsHelper.CreateAvailableUnitsOccupiersItemTemplate(baseTitleTemplate.ID);
            _db.Add(availableUnitsOccupiersItemTemplate);

            var availableUnitsStatusItemTemplate = DevelopmentsHelper.CreateAvailableUnitsStatusItemTemplate();
            _db.Add(availableUnitsStatusItemTemplate);

            string keyName1 = "Alternative";
            string keyName2 = "Retail";

            // Create items
            var availableUnitsKeyDbItem1 =
                DevelopmentsHelper.CreateAvailableUnitsKeyItem(availableUnitsKeyItemTemplate.ID, "AvailableUnits Key Item 1", keyName1, "#008001");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetAvailableUnitsKeyItemFolderPath()}", availableUnitsKeyDbItem1);

            var availableUnitsKeyDbItem2 =
                DevelopmentsHelper.CreateAvailableUnitsKeyItem(availableUnitsKeyItemTemplate.ID, "AvailableUnits Key Item 2", keyName2, "#5946b2");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetAvailableUnitsKeyItemFolderPath()}", availableUnitsKeyDbItem2);

            var availableUnitsKeys = $"{availableUnitsKeyDbItem1.ID}|{availableUnitsKeyDbItem2.ID}";

            var availableUnitsTypeDbItem1 =
                DevelopmentsHelper.CreateAvailableUnitsTypeItem(availableUnitsTypeItemTemplate.ID, "AvailableUnits Type Item 1", availableUnitsKeyDbItem1.ID.ToString(), "A1");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetAvailableUnitsTypeItemFolderPath()}", availableUnitsTypeDbItem1);

            var availableUnitsTypeDbItem2 =
                DevelopmentsHelper.CreateAvailableUnitsTypeItem(availableUnitsTypeItemTemplate.ID, "AvailableUnits Type Item 2", availableUnitsKeyDbItem2.ID.ToString(), "A2");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetAvailableUnitsTypeItemFolderPath()}", availableUnitsTypeDbItem2);

            var availableUnitsTypes = $"{availableUnitsTypeDbItem1.ID}|{availableUnitsTypeDbItem2.ID}";

            var availableUnitsOccupiersDbItem =
                DevelopmentsHelper.CreateAvailableUnitsOccupiersItem(availableUnitsOccupiersItemTemplate.ID, "AvailableUnits Occupiers Item 1", string.Empty, "Benham and Reeves");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetAvailableUnitsOccupiersItemFolderPath()}", availableUnitsOccupiersDbItem);

            var availableUnitsStatusDbItem =
                DevelopmentsHelper.CreateAvailableUnitsStatusItem(availableUnitsStatusItemTemplate.ID, "AvailableUnits Status Item 1", "Available");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetAvailableUnitsStatusItemFolderPath()}", availableUnitsStatusDbItem);

            var availableUnitsContainerDbItem =
                DevelopmentsHelper.CreateAvailableUnitsContainerItem(availableUnitsContainerItemTemplate.ID, "AvailableUnitsContainer Item 1", availableUnitsKeys);
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetAvailableUnitsContainerItemFolderPath()}", availableUnitsContainerDbItem);

            var availableUnitsDbItem1 =
                DevelopmentsHelper.CreateAvailableUnitsItem(availableUnitsItemTemplate.ID, "AvailableUnits Item 1", "A1", "1A", availableUnitsStatusDbItem.ID.ToString(),
                    availableUnitsTypes, availableUnitsOccupiersDbItem.ID.ToString(), "720");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetAvailableUnitsContainerItemFolderPath()}/AvailableUnitsContainer Item 1", availableUnitsDbItem1);

            var availableUnitsDbItem2 =
                DevelopmentsHelper.CreateAvailableUnitsItem(availableUnitsItemTemplate.ID, "AvailableUnits Item 2", "A2", "2A", availableUnitsStatusDbItem.ID.ToString(),
                    availableUnitsTypes, availableUnitsOccupiersDbItem.ID.ToString(), "820");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetAvailableUnitsContainerItemFolderPath()}/AvailableUnitsContainer Item 1", availableUnitsDbItem2);

            var dataSourceAvailableUnits =
                _db.Database.GetItem($"{DevelopmentsHelper.GetAvailableUnitsContainerItemFolderPath()}/AvailableUnitsContainer Item 1");

            string commercialUnitsAddress = "London, W5 2XA";

            var commercialUnitsItem = DevelopmentsHelper.CreateCommercialUnitsItem(commercialUnitsTemplate.ID, "Commercial Units");
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), commercialUnitsItem);

            var commercialUnitPageItem1 = DevelopmentsHelper.CreateCommercialUnitPageItem(commercialUnitPageItemTemplate.ID, "Commercial Unit Page 1", "Dickens Yard", commercialUnitsAddress,
                "In addition to almost 700 new apartments being", availableUnitsItem: dataSourceAvailableUnits.ID.ToString());
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Commercial Units", commercialUnitPageItem1);

            var commercialUnitPage =
                _db.Database.GetItem($"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Commercial Units/Commercial Unit Page 1");

            // Act
            var result = _developmentsRepository.PopulateCommercialUnitItemDetails(commercialUnitPage);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(result.CommercialUnitsTypes, $"{keyName1} / {keyName2}");
            Assert.Equal(result.Address, commercialUnitsAddress);
        }

        [Fact]
        public void PopulateCommercialUnitItemDetails_LocalAreasNull_ReturnCommercialUnitItemWithCommercialUnitsTypesEmpty()
        {
            // Arrange
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var commercialUnitsTemplate = DevelopmentsHelper.CreateCommercialUnitsTemplate();
            _db.Add(commercialUnitsTemplate);

            var commercialUnitPageItemTemplate = DevelopmentsHelper.CreateCommercialUnitPageItemTemplate();
            _db.Add(commercialUnitPageItemTemplate);

            // Create items

            string commercialUnitsAddress = "London, W5 2XA";

            var commercialUnitsItem = DevelopmentsHelper.CreateCommercialUnitsItem(commercialUnitsTemplate.ID, "Commercial Units");
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), commercialUnitsItem);

            var commercialUnitPageItem1 = DevelopmentsHelper.CreateCommercialUnitPageItem(commercialUnitPageItemTemplate.ID, "Commercial Unit Page 1", "Dickens Yard", commercialUnitsAddress,
                "In addition to almost 700 new apartments being", null);
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Commercial Units", commercialUnitPageItem1);

            var commercialUnitPage =
                _db.Database.GetItem($"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Commercial Units/Commercial Unit Page 1");

            // Act
            var result = _developmentsRepository.PopulateCommercialUnitItemDetails(commercialUnitPage);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(result.CommercialUnitsTypes, string.Empty);
        }

        #endregion GetCommercialUnitsList tests

        #region GetPropertyEnergyEfficiencyRatingData tests

        [Fact]
        public void GetPropertyEnergyEfficiencyRatingData_Default_ReturnsData()
        {
            // Arrange
            var siteContext = SetFakeContext("en-GB");
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var dynamicsBaseDevelopmentTemplate = DevelopmentsHelper.CreateBaseDynamicsDevelopmentTemplate();
            _db.Add(dynamicsBaseDevelopmentTemplate);
            var dynamicsBasePhaseTemplate = DevelopmentsHelper.CreateBaseDynamicsPhaseTemplate();
            _db.Add(dynamicsBasePhaseTemplate);
            var dynamicsPropertyTemplate = DevelopmentsHelper.CreateDynamicsPropertyTemplate(
                                                dynamicsBaseDevelopmentTemplate.ID,
                                                dynamicsBasePhaseTemplate.ID
                                            );
            _db.Add(dynamicsPropertyTemplate);
            var propertyPageTemplate = DevelopmentsHelper.CreatePropertyPageTemplate();
            _db.Add(propertyPageTemplate);

            // Create items
            var dynamicsPropertyItem = DevelopmentsHelper.CreateDynamicsPropertyItem(
                                            dynamicsPropertyTemplate.ID,
                                            "Property Item",
                                            energyEfficiencyRating: "100"
                                        );
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDynamicsPropertyFolderPath(), dynamicsPropertyItem);
            var propertyDbPage = DevelopmentsHelper.CreatePropertyPage(
                                    propertyPageTemplate.ID,
                                    "Property Page",
                                    "Test description"
                                );
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), propertyDbPage);

            PopulatePropertyEnergyEfficiencyBands();

            var currentPropertyEnergyEfficiencyRating = "100";
            var propertyPage = _db.Database.GetItem($"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Property Page");

            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _developmentsRepository.GetPropertyEnergyEfficiencyRatingData(currentPropertyEnergyEfficiencyRating, propertyPage);

                // Assert
                Assert.NotNull(result);
                Assert.Equal("#008000", result.BandColor);
                Assert.Equal("A", result.BandName);
                Assert.Equal("(92+)", result.BandRange);
                Assert.Equal("100", result.CurrentEnergyEfficiencyRate);
                Assert.Equal("Test description", result.Description);
            }
        }

        [Fact]
        public void GetPropertyEnergyEfficiencyRatingData_PropertyWithoutEnergyEfficiencyRating_ReturnsNull()
        {
            // Arrange
            var siteContext = SetFakeContext("en-GB");
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var dynamicsBaseDevelopmentTemplate = DevelopmentsHelper.CreateBaseDynamicsDevelopmentTemplate();
            _db.Add(dynamicsBaseDevelopmentTemplate);
            var dynamicsBasePhaseTemplate = DevelopmentsHelper.CreateBaseDynamicsPhaseTemplate();
            _db.Add(dynamicsBasePhaseTemplate);
            var dynamicsPropertyTemplate = DevelopmentsHelper.CreateDynamicsPropertyTemplate(
                                                dynamicsBaseDevelopmentTemplate.ID,
                                                dynamicsBasePhaseTemplate.ID
                                            );
            _db.Add(dynamicsPropertyTemplate);
            var propertyPageTemplate = DevelopmentsHelper.CreatePropertyPageTemplate();
            _db.Add(propertyPageTemplate);

            // Create items
            var dynamicsPropertyItem = DevelopmentsHelper.CreateDynamicsPropertyItem(dynamicsPropertyTemplate.ID, "Property Item");
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDynamicsPropertyFolderPath(), dynamicsPropertyItem);
            var propertyDbPage = DevelopmentsHelper.CreatePropertyPage(propertyPageTemplate.ID, "Property Page", "Test description");
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), propertyDbPage);

            PopulatePropertyEnergyEfficiencyBands();

            var currentPropertyEnergyEfficiencyRating = "";
            var propertyPage = _db.Database.GetItem($"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Property Page");

            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _developmentsRepository.GetPropertyEnergyEfficiencyRatingData(currentPropertyEnergyEfficiencyRating, propertyPage);

                // Assert
                Assert.NotNull(result);
                Assert.Null(result.BandColor);
                Assert.Null(result.BandName);
                Assert.Null(result.BandRange);
                Assert.Null(result.CurrentEnergyEfficiencyRate);
                Assert.Null(result.Description);
            }
        }

        [Fact]
        public void GetPropertyEnergyEfficiencyRatingData_PropertyWithWrongEnergyEfficiencyRating_ReturnsOnlyDescription()
        {
            // Arrange
            var siteContext = SetFakeContext("en-GB");
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var dynamicsBaseDevelopmentTemplate = DevelopmentsHelper.CreateBaseDynamicsDevelopmentTemplate();
            _db.Add(dynamicsBaseDevelopmentTemplate);
            var dynamicsBasePhaseTemplate = DevelopmentsHelper.CreateBaseDynamicsPhaseTemplate();
            _db.Add(dynamicsBasePhaseTemplate);
            var dynamicsPropertyTemplate = DevelopmentsHelper.CreateDynamicsPropertyTemplate(
                                                dynamicsBaseDevelopmentTemplate.ID,
                                                dynamicsBasePhaseTemplate.ID
                                            );
            _db.Add(dynamicsPropertyTemplate);
            var propertyPageTemplate = DevelopmentsHelper.CreatePropertyPageTemplate();
            _db.Add(propertyPageTemplate);

            // Create items
            var dynamicsPropertyItem = DevelopmentsHelper.CreateDynamicsPropertyItem(dynamicsPropertyTemplate.ID, "Property Item", energyEfficiencyRating: "0");
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDynamicsPropertyFolderPath(), dynamicsPropertyItem);
            var propertyDbPage = DevelopmentsHelper.CreatePropertyPage(
                                    propertyPageTemplate.ID,
                                    "Property Page",
                                    "Test description"
                                );
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), propertyDbPage);

            PopulatePropertyEnergyEfficiencyBands();

            var currentPropertyEnergyEfficiencyRating = "0";
            var propertyPage = _db.Database.GetItem($"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Property Page");

            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _developmentsRepository.GetPropertyEnergyEfficiencyRatingData(currentPropertyEnergyEfficiencyRating, propertyPage);

                // Assert
                Assert.NotNull(result);
                Assert.Null(result.BandColor);
                Assert.Null(result.BandName);
                Assert.Null(result.BandRange);
                Assert.Equal("0", result.CurrentEnergyEfficiencyRate);
                Assert.Equal("Test description", result.Description);
            }
        }

        private void PopulatePropertyEnergyEfficiencyBands()
        {
            var propertyEnergyEfficiencyBand = DevelopmentsHelper.CreatePropertyEnergyEfficiencyBandTemplate();
            _db.Add(propertyEnergyEfficiencyBand);

            var propertyEnergyEfficiencyBandA = DevelopmentsHelper.CreatePropertyEnergyEfficiencyBandItem(propertyEnergyEfficiencyBand.ID, "A", "92", "", "#008000");
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetPropertyEnergyEfficiencyBandsFolderPath(), propertyEnergyEfficiencyBandA);

            var propertyEnergyEfficiencyBandB = DevelopmentsHelper.CreatePropertyEnergyEfficiencyBandItem(propertyEnergyEfficiencyBand.ID, "B", "81", "91", "#00bf00");
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetPropertyEnergyEfficiencyBandsFolderPath(), propertyEnergyEfficiencyBandB);

            var propertyEnergyEfficiencyBandC = DevelopmentsHelper.CreatePropertyEnergyEfficiencyBandItem(propertyEnergyEfficiencyBand.ID, "C", "69", "80", "#96c606");
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetPropertyEnergyEfficiencyBandsFolderPath(), propertyEnergyEfficiencyBandC);

            var propertyEnergyEfficiencyBandD = DevelopmentsHelper.CreatePropertyEnergyEfficiencyBandItem(propertyEnergyEfficiencyBand.ID, "D", "55", "68", "#f9f900");
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetPropertyEnergyEfficiencyBandsFolderPath(), propertyEnergyEfficiencyBandD);

            var propertyEnergyEfficiencyBandE = DevelopmentsHelper.CreatePropertyEnergyEfficiencyBandItem(propertyEnergyEfficiencyBand.ID, "E", "39", "54", "#fbc200");
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetPropertyEnergyEfficiencyBandsFolderPath(), propertyEnergyEfficiencyBandE);

            var propertyEnergyEfficiencyBandF = DevelopmentsHelper.CreatePropertyEnergyEfficiencyBandItem(propertyEnergyEfficiencyBand.ID, "F", "21", "38", "#ff8000");
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetPropertyEnergyEfficiencyBandsFolderPath(), propertyEnergyEfficiencyBandF);

            var propertyEnergyEfficiencyBandG = DevelopmentsHelper.CreatePropertyEnergyEfficiencyBandItem(propertyEnergyEfficiencyBand.ID, "G", "1", "20", "#ca0000");
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetPropertyEnergyEfficiencyBandsFolderPath(), propertyEnergyEfficiencyBandG);
        }

        #endregion GetPropertyEnergyEfficiencyRatingData tests

        #region GetFindCallShare tests

        [Fact]
        public void GetFindCallShare_OnDevelopmentPage_ReturnsData()
        {
            // Arrange
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var basePropertiesTemplate = DevelopmentsHelper.CreateBasePropertiesTemplate();
            _db.Add(basePropertiesTemplate);

            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate(basePropertiesTemplate.ID);
            _db.Add(developmentPageTemplate);

            const string phoneNumber = "020 8108 3878";
            const string callDescription = "callDescription";
            const string findAddress = "findAddress";

            var developmentPageDbItem =
                DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development Page 1", string.Empty,
                    phoneNumber: phoneNumber, callDescription: callDescription, findAddress: findAddress);
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), developmentPageDbItem);

            var developmentPageItem =
                _db.Database.GetItem($"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1");

            using (new ContextItemSwitcher(developmentPageItem))
            {
                // Act
                var result = _developmentsRepository.GetFindCallShare(developmentPageItem.ID.ToString());

                // Assert
                Assert.Equal(phoneNumber, result.CallTracking.PhoneNumber);
                Assert.Equal(callDescription, result.CallDescription);
                Assert.Equal(findAddress, result.FindAddress);
            }
        }

        [Fact]
        public void GetFindCallShare_OnPhasePage_ReturnsData()
        {
            // Arrange
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var basePropertiesTemplate = DevelopmentsHelper.CreateBasePropertiesTemplate();
            _db.Add(basePropertiesTemplate);

            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate(basePropertiesTemplate.ID);
            _db.Add(developmentPageTemplate);

            var phasePageTemplate = DevelopmentsHelper.CreatePhasePageTemplate(basePropertiesTemplate.ID);
            _db.Add(phasePageTemplate);

            const string phoneNumber = "020 8108 3878";
            const string callDescription = "callDescription";
            const string findAddress = "findAddress";

            var developmentPageDbItem =
                DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development Page 1", string.Empty,
                    phoneNumber: phoneNumber, callDescription: callDescription, findAddress: findAddress);
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), developmentPageDbItem);

            var phaseDbItem1 = DevelopmentsHelper.CreatePhasePage(phasePageTemplate.ID, "Phase Page 1", "Affinity House", "True");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1", phaseDbItem1);

            var phasePageItem =
                _db.Database.GetItem($"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1/Phase Page 1");

            var developmentPageItem =
                _db.Database.GetItem($"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1");

            using (new ContextItemSwitcher(phasePageItem))
            {
                // Act
                var result = _developmentsRepository.GetFindCallShare(developmentPageItem.ID.ToString());

                // Assert
                Assert.Equal(phoneNumber, result.CallTracking.PhoneNumber);
                Assert.Equal(callDescription, result.CallDescription);
                Assert.Equal(findAddress, result.FindAddress);
            }
        }

        [Fact]
        public void GetFindCallShare_OnPropertyPage_ReturnsData()
        {
            // Arrange
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var basePropertiesTemplate = DevelopmentsHelper.CreateBasePropertiesTemplate();
            _db.Add(basePropertiesTemplate);

            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate(basePropertiesTemplate.ID);
            _db.Add(developmentPageTemplate);

            var phasePageTemplate = DevelopmentsHelper.CreatePhasePageTemplate(basePropertiesTemplate.ID);
            _db.Add(phasePageTemplate);

            var propertyPageTemplate = DevelopmentsHelper.CreatePropertyPageTemplate();
            _db.Add(propertyPageTemplate);

            const string phoneNumber = "020 8108 3878";
            const string callDescription = "callDescription";
            const string findAddress = "findAddress";

            var developmentPageDbItem =
                DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development Page 1", string.Empty,
                    phoneNumber: phoneNumber, callDescription: callDescription, findAddress: findAddress);
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), developmentPageDbItem);

            var phaseDbItem1 = DevelopmentsHelper.CreatePhasePage(phasePageTemplate.ID, "Phase Page 1", "Affinity House", "True");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1", phaseDbItem1);

            var propertyDbItem1 = DevelopmentsHelper.CreatePropertyPage(propertyPageTemplate.ID, "Property Page 1");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1/Phase Page 1", propertyDbItem1);

            var propertyPageItem =
                _db.Database.GetItem($"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1/Phase Page 1/Property Page 1");

            var developmentPageItem =
                _db.Database.GetItem($"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1");

            using (new ContextItemSwitcher(propertyPageItem))
            {
                // Act
                var result = _developmentsRepository.GetFindCallShare(developmentPageItem.ID.ToString());

                // Assert
                Assert.Equal(phoneNumber, result.CallTracking.PhoneNumber);
                Assert.Equal(callDescription, result.CallDescription);
                Assert.Equal(findAddress, result.FindAddress);
            }
        }

        [Fact]
        public void GetFindCallShare_DevelopmentItemNull_ReturnsDataEmpty()
        {
            // Arrange
            var siteContext = SetFakeContext("en-GB");

            var dbItem = new DbItem("Item", ID.NewID);

            _db.Add(dbItem);
            var dataSourceItem = _db.GetItem(dbItem.ID);

            using (new SiteContextSwitcher(siteContext))
            {
                Sitecore.Context.Item = dataSourceItem;

                // Act
                var result = _developmentsRepository.GetFindCallShare(string.Empty);

                // Assert
                Assert.Null(result.DataSourceItem);
                Assert.Null(result.CallDescription);
                Assert.Null(result.FindAddress);
                Assert.Null(result.CallTracking);
            }
        }

        #endregion GetFindCallShare tests

        #region PopulateDevelopment

        [Fact]
        public void PopulateDevelopmentItemStep1_Default_ReturnsData()
        {
            // Arrange
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var basePropertiesTemplate = DevelopmentsHelper.CreateBasePropertiesTemplate();
            _db.Add(basePropertiesTemplate);

            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate(basePropertiesTemplate.ID);
            _db.Add(developmentPageTemplate);

            var phasePageTemplate = DevelopmentsHelper.CreatePhasePageTemplate(basePropertiesTemplate.ID);
            _db.Add(phasePageTemplate);

            var brandTemplate = DevelopmentsHelper.CreateBrandTemplate();
            _db.Add(brandTemplate);

            const string address = "London";
            const string title = "Grand Union";
            const string shortDescription = "shortDescription";

            var brandDbItem =
                DevelopmentsHelper.CreateBandsItem(brandTemplate.ID, "/BGTenant/GroupWebsite/Home/developments/kent", name: "St George");
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetBrandsFolderPath(), brandDbItem);

            var developmentPageDbItem =
                DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development Page 1", string.Empty,
                    title: title, address: address, shortDescription: shortDescription, previewImage: "image", brand: brandDbItem.ID.ToString());
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), developmentPageDbItem);

            var developmentPageItem =
                _db.Database.GetItem($"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1");

            using (new ContextItemSwitcher(developmentPageItem))
            {
                // Act
                var result = _developmentsRepository.PopulateDevelopmentItemStep1(developmentPageItem);

                // Assert
                Assert.NotNull(result);
                Assert.Equal(address, result.Address);
                Assert.Equal(title, result.Name);
                Assert.Equal(shortDescription, result.ShortDescription);
            }
        }

        [Fact]
        public void PopulateDevelopmentItemStep2_Default_ReturnsData()
        {
            // Arrange
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var basePropertiesTemplate = DevelopmentsHelper.CreateBasePropertiesTemplate();
            _db.Add(basePropertiesTemplate);

            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate(basePropertiesTemplate.ID);
            _db.Add(developmentPageTemplate);

            const string phoneNumber = "020 3797 0275";

            var developmentPageDbItem =
                DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development Page 1",
                    phoneNumber: phoneNumber);
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), developmentPageDbItem);

            var developmentPageItem =
                _db.Database.GetItem($"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1");

            var developmentItem = new DevelopmentItem();

            using (new ContextItemSwitcher(developmentPageItem))
            {
                // Act
                var result = _developmentsRepository.PopulateDevelopmentItemStep2(developmentItem, developmentPageItem);

                // Assert
                Assert.NotNull(result);
                Assert.Equal(phoneNumber, result.CallTracking.PhoneNumber);
            }
        }

        #endregion PopulateDevelopment

        #region PropertyFloorPlan

        [Fact]
        public void GetPropertyFloorPlanMediaFolder_Default_ReturnsItem()
        {
            // Arrange
            DevelopmentsHelper.SetDefaultStructure(_db);

            _db.Add(new DbItem("media library", new ID(), TemplateIDs.Folder)
            {
                new DbItem("Feature", new ID(), TemplateIDs.Folder)
                {
                    new DbItem("Developments", new ID(), TemplateIDs.Folder)
                    {
                        new DbItem("PropertiesFloorPlan", new ID(), TemplateIDs.Folder)
                        {
                            new DbItem("H555", new ID(), TemplateIDs.Folder)
                            {
                                new DbItem("0111", new ID(), TemplateIDs.Folder)
                                {
                                    new DbItem("H555_0111_0_plotimage_The-Bennington", new ID()),
                                    new DbItem("H555_0111_1_sitemap_Location-of-Property-599", new ID())
                                }
                            },
                            new DbItem("H550", new ID(), TemplateIDs.Folder)
                            {
                                new DbItem("0511", new ID(), TemplateIDs.Folder)
                                {
                                    new DbItem("H550_0511_0_plotimage_The-Bennington", new ID()),
                                    new DbItem("H550_0511_1_sitemap_Location-of-Property-599", new ID()),
                                    new DbItem("H550_0511_2_sitemap_Location-of-Property-599", new ID())
                                }
                            }
                        }
                    }
                }
            });

            // Create templates
            var dynamicsBaseDevelopmentTemplate = DevelopmentsHelper.CreateBaseDynamicsDevelopmentTemplate();
            _db.Add(dynamicsBaseDevelopmentTemplate);

            var dynamicsBasePhaseTemplate = DevelopmentsHelper.CreateBaseDynamicsPhaseTemplate();
            _db.Add(dynamicsBasePhaseTemplate);

            var dynamicsPropertyTemplate =
                DevelopmentsHelper.CreateDynamicsPropertyTemplate(dynamicsBaseDevelopmentTemplate.ID, dynamicsBasePhaseTemplate.ID);
            _db.Add(dynamicsPropertyTemplate);

            const string siteCode = "H550";
            const string plotCode = "0511";

            var dynamicsPropertyDbItem =
                DevelopmentsHelper.CreateDynamicsPropertyItem(dynamicsPropertyTemplate.ID, "Property Item 1", siteCode: siteCode,
                    plotCode: plotCode);
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDynamicsPropertyFolderPath(), dynamicsPropertyDbItem);

            var propertyPageItem =
                _db.Database.GetItem($"{DevelopmentsHelper.GetDynamicsPropertyFolderPath()}/Property Item 1");

            using (new ContextItemSwitcher(propertyPageItem))
            {
                // Act
                var result = _developmentsRepository.GetPropertyFloorPlanMediaFolder(propertyPageItem.ID);

                // Assert
                Assert.NotNull(result);
                Assert.Equal($"{plotCode}", result.DisplayName);
            }
        }

        [Fact]
        public void GetPropertyFloorPlanMediaFolder_NotFoundPropertiesFloorPlanMediaFolderByPath_ReturnsNull()
        {
            // Arrange
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var dynamicsBaseDevelopmentTemplate = DevelopmentsHelper.CreateBaseDynamicsDevelopmentTemplate();
            _db.Add(dynamicsBaseDevelopmentTemplate);

            var dynamicsBasePhaseTemplate = DevelopmentsHelper.CreateBaseDynamicsPhaseTemplate();
            _db.Add(dynamicsBasePhaseTemplate);

            var dynamicsPropertyTemplate =
                DevelopmentsHelper.CreateDynamicsPropertyTemplate(dynamicsBaseDevelopmentTemplate.ID, dynamicsBasePhaseTemplate.ID);
            _db.Add(dynamicsPropertyTemplate);

            const string siteCode = "H550";
            const string plotCode = "0511";

            var dynamicsPropertyDbItem =
                DevelopmentsHelper.CreateDynamicsPropertyItem(dynamicsPropertyTemplate.ID, "Property Item 1", siteCode: siteCode,
                    plotCode: plotCode);
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDynamicsPropertyFolderPath(), dynamicsPropertyDbItem);

            var propertyPageItem =
                _db.Database.GetItem($"{DevelopmentsHelper.GetDynamicsPropertyFolderPath()}/Property Item 1");

            using (new ContextItemSwitcher(propertyPageItem))
            {
                // Act
                var result = _developmentsRepository.GetPropertyFloorPlanMediaFolder(propertyPageItem.ID);

                // Assert
                Assert.Null(result);
            }
        }

        [Fact]
        public void GetPropertyFloorPlanMediaFolder_NotFoundPropertyFloorPlanMediaFolder_ReturnsNull()
        {
            // Arrange
            DevelopmentsHelper.SetDefaultStructure(_db);

            _db.Add(new DbItem("media library", new ID(), TemplateIDs.Folder)
            {
                new DbItem("Feature", new ID(), TemplateIDs.Folder)
                {
                    new DbItem("Developments", new ID(), TemplateIDs.Folder)
                    {
                        new DbItem("PropertiesFloorPlan", new ID(), TemplateIDs.Folder)
                        {
                            new DbItem("H555", new ID(), TemplateIDs.Folder)
                            {
                                new DbItem("H555_0111_0_plotimage_The-Bennington", new ID()),
                                new DbItem("H555_0111_1_sitemap_Location-of-Property-599", new ID())
                            }
                        }
                    }
                }
            });

            // Create templates
            var dynamicsBaseDevelopmentTemplate = DevelopmentsHelper.CreateBaseDynamicsDevelopmentTemplate();
            _db.Add(dynamicsBaseDevelopmentTemplate);

            var dynamicsBasePhaseTemplate = DevelopmentsHelper.CreateBaseDynamicsPhaseTemplate();
            _db.Add(dynamicsBasePhaseTemplate);

            var dynamicsPropertyTemplate =
                DevelopmentsHelper.CreateDynamicsPropertyTemplate(dynamicsBaseDevelopmentTemplate.ID, dynamicsBasePhaseTemplate.ID);
            _db.Add(dynamicsPropertyTemplate);

            const string siteCode = "H550";
            const string plotCode = "0511";

            var dynamicsPropertyDbItem =
                DevelopmentsHelper.CreateDynamicsPropertyItem(dynamicsPropertyTemplate.ID, "Property Item 1", siteCode: siteCode,
                    plotCode: plotCode);
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDynamicsPropertyFolderPath(), dynamicsPropertyDbItem);

            var propertyPageItem =
                _db.Database.GetItem($"{DevelopmentsHelper.GetDynamicsPropertyFolderPath()}/Property Item 1");

            using (new ContextItemSwitcher(propertyPageItem))
            {
                // Act
                var result = _developmentsRepository.GetPropertyFloorPlanMediaFolder(propertyPageItem.ID);

                // Assert
                Assert.Null(result);
            }
        }

        #endregion PropertyFloorPlan

        #region RelatedDevelopment

        [Fact]
        public void GetRelatedDevelopment_Default_ReturnsItem()
        {
            // Arrange
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var basePropertiesTemplate = DevelopmentsHelper.CreateBasePropertiesTemplate();
            _db.Add(basePropertiesTemplate);

            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate(basePropertiesTemplate.ID);
            _db.Add(developmentPageTemplate);

            const string address = "London";
            const string title = "Grand Union";

            var developmentPageDbItem =
                DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development Page 1", title: title, address: address);
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), developmentPageDbItem);

            var developmentPageItem =
                _db.Database.GetItem($"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1");

            using (new ContextItemSwitcher(developmentPageItem))
            {
                // Act
                var result = _developmentsRepository.GetDevelopmentBaseData(developmentPageItem);

                // Assert
                Assert.NotNull(result);
                Assert.Equal(address, result.DevelopmentAddress);
                Assert.Equal(title, result.DevelopmentName);
            }
        }

        [Fact]
        public void GetRelatedDevelopment_DevelopmentPageNull_ReturnsNull()
        {
            // Act
            var result = _developmentsRepository.GetDevelopmentBaseData(null);

            // Assert
            Assert.Null(result);
        }

        #endregion RelatedDevelopment

        #region GetRecentlyViewedDevelopment

        [Fact]
        public void GetRecentlyViewedDevelopment_Default_ReturnsItem()
        {
            // Arrange
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var basePropertiesTemplate = DevelopmentsHelper.CreateBasePropertiesTemplate();
            _db.Add(basePropertiesTemplate);

            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate(basePropertiesTemplate.ID);
            _db.Add(developmentPageTemplate);

            const string address = "London";
            const string title = "Grand Union";

            var developmentPageDbItem =
                DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development Page 1", string.Empty,
                    title: title, address: address);

            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), developmentPageDbItem);

            var developmentPageItem =
                _db.Database.GetItem($"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1");

            using (new ContextItemSwitcher(developmentPageItem))
            {
                // Act
                var result = _developmentsRepository.GetRecentlyViewedDevelopment(developmentPageItem);

                // Assert
                Assert.NotNull(result);
                Assert.Equal(address, result.DevelopmentAddress);
                Assert.Equal(title, result.DevelopmentName);
            }
        }

        [Fact]
        public void GetRecentlyViewedDevelopment_isDevelopmentCompleteTrue_ReturnsNull()
        {
            // Arrange
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var basePropertiesTemplate = DevelopmentsHelper.CreateBasePropertiesTemplate();
            _db.Add(basePropertiesTemplate);

            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate(basePropertiesTemplate.ID);
            _db.Add(developmentPageTemplate);

            var developmentPageDbItem =
                DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development Page 1");

            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), developmentPageDbItem);

            var developmentPageItem =
                _db.Database.GetItem($"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1");

            CheckboxField fldCompleted = developmentPageItem.Fields[Templates.Pages.DevelopmentPage.Fields.Completed];

            using (new EditContext(developmentPageItem))
            {
                fldCompleted.Checked = true;
            }

            using (new ContextItemSwitcher(developmentPageItem))
            {
                // Act
                var result = _developmentsRepository.GetRecentlyViewedDevelopment(developmentPageItem);

                // Assert
                Assert.Null(result);
            }
        }

        [Fact]
        public void GetRecentlyViewedDevelopment_DevelopmentPageNull_ReturnsNull()
        {
            // Act
            var result = _developmentsRepository.GetRecentlyViewedDevelopment(null);

            // Assert
            Assert.Null(result);
        }

        #endregion GetRecentlyViewedDevelopment

        #region PropertyDescription

        [Fact]
        public void GetPropertyDescription_DevelopmentPage_ReturnsValue()
        {
            // Arrange
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var basePropertiesTemplate = DevelopmentsHelper.CreateBasePropertiesTemplate();
            _db.Add(basePropertiesTemplate);

            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate(basePropertiesTemplate.ID);
            _db.Add(developmentPageTemplate);

            var phasePageTemplate = DevelopmentsHelper.CreatePhasePageTemplate(basePropertiesTemplate.ID);
            _db.Add(phasePageTemplate);

            var developmentPageDbItem =
                DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development Page 1", string.Empty, title: "Development Page 1", address: "Test Address 1");
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), developmentPageDbItem);

            var developmentPageItem =
                _db.GetItem($"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1");

            using (new ContextItemSwitcher(developmentPageItem))
            {
                // Act
                var result = _developmentsRepository.GetPropertyDescription(developmentPageItem.ID);

                // Assert
                Assert.Equal("Development Page 1", result.Title);
                Assert.Equal("Test Address 1", result.Address);
            }
        }

        [Fact]
        public void GetPropertyDescription_PhasePage_ReturnsValue()
        {
            // Arrange
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var basePropertiesTemplate = DevelopmentsHelper.CreateBasePropertiesTemplate();
            _db.Add(basePropertiesTemplate);

            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate(basePropertiesTemplate.ID);
            _db.Add(developmentPageTemplate);

            var phasePageTemplate = DevelopmentsHelper.CreatePhasePageTemplate(basePropertiesTemplate.ID);
            _db.Add(phasePageTemplate);

            var developmentPageDbItem =
                DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development Page 1", string.Empty, title: "Development Page 1");
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), developmentPageDbItem);

            var phaseDbItem1 = DevelopmentsHelper.CreatePhasePage(phasePageTemplate.ID, "Phase Page 1", "Affinity House", "True");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1", phaseDbItem1);

            var phasePageItem =
                _db.Database.GetItem($"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1/Phase Page 1");

            using (new ContextItemSwitcher(phasePageItem))
            {
                // Act
                var result = _developmentsRepository.GetPropertyDescription(phasePageItem.ID);

                // Assert
                Assert.Equal("Development Page 1", result.DevelopmentTitle);
            }
        }

        #endregion PropertyDescription

        [Fact]
        public void GetPropertyButton_OnDevelopmentPageAndStatusReserved_ReturnsData()
        {
            // Arrange
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate();
            _db.Add(developmentPageTemplate);

            // Create Items
            const string status = "Reserved";

            var developmentPageItem =
                DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development Page 1");
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), developmentPageItem);

            var developmentPage =
                _db.Database.GetItem($"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1");

            // Act
            var result = _developmentsRepository.GetPropertyButton(new PropertyItem() { PropertyStatus = status }, developmentPage);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(status, result.Name);
            Assert.Equal(string.Empty, result.Url);
        }

        [Fact]
        public void GetPropertyButton_Default_ReturnsData()
        {
            // Arrange
            DevelopmentsHelper.SetDefaultStructure(_db);

            var dbPropertyItem = new DbItem("Property Item", SitecoreItems.PropertyItem.ID);

            _db.Add(dbPropertyItem);

            var propertyId = new ID();
            var propertySiteCode = "HC100";
            var propertyPlotCode = "HC";
            var propertyNumber = "100";
            var developmentPageName = "Development Page 1";

            var propertyItem = new PropertyItem()
            {
                PropertyId = propertyId,
                PropertySiteCode = propertySiteCode,
                PropertyPlotCode = propertyPlotCode,
                PropertyNumber = propertyNumber
            };

            // Create templates
            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate();
            _db.Add(developmentPageTemplate);

            var phasePageTemplate = DevelopmentsHelper.CreatePhasePageTemplate();
            _db.Add(phasePageTemplate);

            // Create Items

            var developmentPageItem =
                DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, developmentPageName);
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), developmentPageItem);

            var phasePageItem =
                DevelopmentsHelper.CreatePhasePage(phasePageTemplate.ID, "Phase Page 1");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1", phasePageItem);

            var phasePage =
                _db.Database.GetItem($"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1/Phase Page 1");

            var developmentPage =
                _db.Database.GetItem($"{DevelopmentsHelper.GetDevelopmentPagesFolderPath()}/Development Page 1");

            // Act
            var result = _developmentsRepository.GetPropertyButton(propertyItem, phasePage);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("View property", result.Name);
            Assert.Contains(propertyId.ToShortID().ToString(), result.Url);
            Assert.Contains(propertyPlotCode, result.Url);
            Assert.Contains(propertySiteCode, result.Url);
            Assert.Contains(propertyNumber, result.Url);
            Assert.Contains(developmentPageName.Replace(" ", "-"), result.Url);
            Assert.Contains(developmentPage.ID.ToShortID().ToString(), result.Url);
        }

        [Fact]
        public void GetDevelopmentUrl_Default_ReturnsValue()
        {
            var dbItem = new DbItem("TestItem", ID.NewID);
            _db.Add(dbItem);

            var item = _db.GetItem(dbItem.ID);

            var siteContext = SetFakeContext(null);

            using (new SiteContextSwitcher(siteContext))
            {
                var expectedUrl = LinkManager.GetItemUrl(item);
                var result = _developmentsRepository.GetDevelopmentUrl(item.ID);

                Assert.NotNull(result);
                Assert.Equal(expectedUrl, result);
            }
        }

        [Fact]
        public void GetDevelopmentUrl_Default_ReturnsEmpty()
        {
            var siteContext = SetFakeContext(null);

            using (new SiteContextSwitcher(siteContext))
            {
                var result = _developmentsRepository.GetDevelopmentUrl(ID.NewID);

                Assert.Empty(result);
            }
        }

        [Fact]
        public void GetFieldValue_Default_ReturnsValue()
        {
            //Arrange
            //Create templates
            var phaseDynamicsTemplate = DevelopmentsHelper.CreateBaseDynamicsPhaseTemplate();
            _db.Add(phaseDynamicsTemplate);
            var phasePageTemplate = DevelopmentsHelper.CreatePhasePageTemplate();
            _db.Add(phasePageTemplate);

            //Create items
            var id = new ID();

            var dynamicsPhase =
                DevelopmentsHelper.CreateDynamicsPhaseItem(phaseDynamicsTemplate.ID, "Related phase", ID.NewID, id);
            _db.Add(dynamicsPhase);

            var phaseItem = _db.GetItem(dynamicsPhase.ID);

            var result = _developmentsRepository.GetFieldValue(phaseItem, Templates.DynamicsData.Property.Fields.PhaseID);

            Assert.NotNull(result);
            Assert.Equal(id.ToString(), result);
        }

        #region SavedFavoritesProperties

        [Fact]
        public void GetTableActionsData_Default_ReturnsTableActionData()
        {
            var developmentItem = new Feature.Developments.Models.DevelopmentsSearch.DevelopmentItem()
            {
                DevelopmentUrl = "/development/Grand Union"
            };

            var result = _developmentsRepository.GetTableActionsData(developmentItem.DevelopmentUrl,
                developmentItem.DynamicsDevelopmentId, true, "development");

            Assert.NotNull(result);
            Assert.Equal(developmentItem.DevelopmentUrl, result.View.Url);
            Assert.Equal("View", result.View.Name);
            Assert.Equal("Delete", result.Delete.Name);
        }

        #endregion SavedFavoritesProperties

        [Fact]
        public void GetDevelopmentPostCode_Default_ReturnsValue()
        {
            var result = _developmentsRepository.GetDevelopmentPostCode(null);
            Assert.Empty(result);

            result = _developmentsRepository.GetDevelopmentPostCode("");
            Assert.Empty(result);

            result = _developmentsRepository.GetDevelopmentPostCode("SE18 6FR");
            Assert.Equal("SE18 6FR", result);

            result = _developmentsRepository.GetDevelopmentPostCode("SE18 6FR ");
            Assert.Equal("SE18 6FR", result);

            result = _developmentsRepository.GetDevelopmentPostCode("TEST STRING");
            Assert.Empty(result);
        }

        #region PropertyFeatureArticle tests

        [Fact]
        public void GetPropertyFeatureArticle_EmptyStringValuesPassed_ReturnsValue()
        {
            // Arrange
            var expected = new PropertyFeatureArticle();

            // Act
            var result = _developmentsRepository.GetPropertyFeatureArticle("", "");

            // Assert
            Assert.Equal(expected.FeatureArticle, result.FeatureArticle);
        }

        [Fact]
        public void GetPropertyFeatureArticle_Default_ReturnsValue()
        {
            // Arrange
            var dbFeatuerArticleID = ID.NewID;
            var dbImageItem = new DbItem("Item", ID.NewID);

            // BGTenant/GroupWebsite/Home/Data/Developments/Properties/FeatureArticles
            var dbItems = new DbItem("BGTenant", new ID())
            {
                new DbItem("GroupWebsite", new ID())
                {
                    new DbItem("Home", new ID())
                    {
                        new DbItem("Data", new ID())
                        {
                            new DbItem("Developments", new ID())
                            {
                                new DbItem("Properties", new ID())
                                {
                                    new DbItem("FeatureArticles", new ID())
                                    {
                                        new DbItem("A1234", ID.NewID)
                                        {
                                            new DbField("Name", ID.NewID)
                                            {
                                                Value = "A1234"
                                            },

                                            new DbItem("P0001", dbFeatuerArticleID, Templates.PlotcodeFeatureArticle.ID)
                                            {
                                                new DbField("Property Code", Templates.PlotcodeFeatureArticle.Fields.PropertyCode)
                                                {
                                                    Value = "P0001"
                                                },
                                                new DbField("Heading", Templates.PlotcodeFeatureArticle.Fields.Heading)
                                                {
                                                    Value = "Heading - lorem ipsum"
                                                },
                                                new DbField("Article Text", Templates.PlotcodeFeatureArticle.Fields.ArticleText)
                                                {
                                                    Value = "Article Text - lorem ipsum"
                                                },
                                                new DbField("Display Media Right", Templates.PlotcodeFeatureArticle.Fields.DisplayMediaRight)
                                                {
                                                    Value = "false",
                                                    Type = "Checkbox"
                                                },
                                                new DbField("Article Image", Templates.PlotcodeFeatureArticle.Fields.ArticleImage)
                                                {
                                                    Value = dbImageItem.ID.ToString(),
                                                    Type = "ImageField"
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            };

            _db.Add(dbItems);

            var featureArticleItem = _db.GetItem(dbFeatuerArticleID);

            var expected = new PropertyFeatureArticle()
            {
                FeatureArticle = featureArticleItem
            };

            // Act
            var result = _developmentsRepository.GetPropertyFeatureArticle("A1234", "P0001");

            // Assert
            Assert.Equal(expected.FeatureArticle, result.FeatureArticle);
        }

        #endregion PropertyFeatureArticle tests
    }
}