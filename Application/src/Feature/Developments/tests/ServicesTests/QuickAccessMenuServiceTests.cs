using BG.Feature.Developments.Models;
using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Services;
using BG.Feature.Developments.Tests.Helpers;
using NSubstitute;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Mvc.Presentation;
using Sitecore.Sites;
using System;
using Xunit;

namespace BG.Feature.Developments.Tests.ServicesTests
{
    public class QuickAccessMenuServiceTests : IDisposable
    {
        private readonly IDevelopmentsRepository substituteDevelopmentsRepository;
        Db _db { get; set; }

        public QuickAccessMenuServiceTests()
        {
            _db = new Db();
            substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();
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
        public void GetRenderingDataSourceItem_Default_ReturnsItem()
        {
            //Arrange
            var model = new QuickAccessMenu();
            var dbDataSourceItem = new DbItem("QuickAccessMenu", ID.NewID, Templates.QuickAccessMenu.ID);
            _db.Add(dbDataSourceItem);

            var quickAccessMenuItem = _db.GetItem(dbDataSourceItem.ID);

            // Inject expected item in Context
            using (RenderingContext.EnterContext(new Rendering { Item = quickAccessMenuItem }))
            {
                substituteDevelopmentsRepository.GetRenderingDataSourceItem().Returns(quickAccessMenuItem);
            }

            //Act
            model.CurrentRenderingItem = quickAccessMenuItem;

            //Assert
            Assert.NotNull(model.CurrentRenderingItem);
        }

        [Fact]
        public void GetDevelopmentsCurrentData_Default_ReturnsDevelopmentData()
        {
            //Arrange
            //Create templates
            var developmentDynamicsTemplate = DevelopmentsHelper.CreateBaseDynamicsDevelopmentTemplate();
            _db.Add(developmentDynamicsTemplate);
            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate();
            _db.Add(developmentPageTemplate);

            //Create items
            var dynamicsDevelopment =
                DevelopmentsHelper.CreateDynamicsDevelopmentItem(developmentDynamicsTemplate.ID, "Related development", ID.NewID);
            _db.Add(dynamicsDevelopment);
            var developmentPage = DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID,
                "Development Page 1", dynamicsDevelopment.ID.ToString());
            _db.Add(developmentPage);
            var propertyId = string.Empty;
            var model = new QuickAccessMenu();

            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");

            using (new SiteContextSwitcher(siteContext))
            {
                var developmentItem = _db.GetItem(developmentPage.ID);
                var dynamicsDevelopmentItem = _db.GetItem(dynamicsDevelopment.ID);

                Context.Item = developmentItem;

                model.DevelopmentId = dynamicsDevelopmentItem.Fields[Templates.DynamicsData.Development.Fields.DevelopmentID].Value;
                var quickAccessMenuService = new QuickAccessMenuService(substituteDevelopmentsRepository);

                // Act
                var result = quickAccessMenuService.GetDevelopmentsCurrentData(propertyId);

                //Assert
                Assert.NotNull(result);
                Assert.NotEqual(Guid.Empty, new Guid(model.DevelopmentId));
            }
        }

        [Fact]
        public void GetDevelopmentsCurrentData_Default_ReturnsEmptyModel()
        {
            //Arrange
            var propertyId = string.Empty;

            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");

            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = null;

                var quickAccessMenuService = new QuickAccessMenuService(substituteDevelopmentsRepository);

                // Act
                var result = quickAccessMenuService.GetDevelopmentsCurrentData(propertyId);

                //Assert
                Assert.NotNull(result);
                Assert.Null(result.CurrentRenderingItem);
            }
        }

        [Fact]
        public void GetDevelopmentsCurrentData_Default_ReturnsNoRelatedDynamic()
        {
            //Arrange
            var dbItem = new DbItem("Item", ID.NewID, Templates.Pages.DevelopmentPage.ID);
            _db.Add(dbItem);

            var propertyId = string.Empty;

            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");

            using (new SiteContextSwitcher(siteContext))
            {
                var developmentItem = _db.GetItem(dbItem.ID);

                Context.Item = developmentItem;

                var quickAccessMenuService = new QuickAccessMenuService(substituteDevelopmentsRepository);

                // Act
                var result = quickAccessMenuService.GetDevelopmentsCurrentData(propertyId);

                //Assert
                Assert.NotNull(result);
                Assert.Null(result.DevelopmentId);
            }
        }

        [Fact]
        public void GetPhasesCurrentData_Default_ReturnsPhaseData()
        {
            //Arrange
            //Create templates
            var phaseDynamicsTemplate = DevelopmentsHelper.CreateBaseDynamicsPhaseTemplate();
            _db.Add(phaseDynamicsTemplate);
            var phasePageTemplate = DevelopmentsHelper.CreatePhasePageTemplate();
            _db.Add(phasePageTemplate);

            //Create items
            var dynamicsPhase =
                DevelopmentsHelper.CreateDynamicsPhaseItem(phaseDynamicsTemplate.ID, "Related phase", ID.NewID, ID.NewID);
            _db.Add(dynamicsPhase);
            var phasePage = DevelopmentsHelper.CreatePhasePage(phasePageTemplate.ID,
                "Phase Page 1", relatedPhase: dynamicsPhase.ID.ToString());
            _db.Add(phasePage);
            var propertyId = string.Empty;
            var model = new QuickAccessMenu();

            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");
            using (new SiteContextSwitcher(siteContext))
            {
                var phaseItem = _db.GetItem(phasePage.ID);
                var dynamicsPhaseItem = _db.GetItem(dynamicsPhase.ID);

                Context.Item = phaseItem;
                model.PhaseId = dynamicsPhaseItem.Fields[Templates.DynamicsData.Phase.Fields.PhaseID].Value;
                var quickAccessMenuService = new QuickAccessMenuService(substituteDevelopmentsRepository);

                // Act
                var result = quickAccessMenuService.GetDevelopmentsCurrentData(propertyId);

                //Assert
                Assert.NotNull(result);
                Assert.NotEqual(Guid.Empty, new Guid(model.PhaseId));
            }
        }

        [Fact]
        public void GetPhasesCurrentData_Default_ReturnsNoRelatedDynamic()
        {
            //Arrange
            var dbItem = new DbItem("Item", ID.NewID, Templates.Pages.PhasePage.ID);
            _db.Add(dbItem);

            var propertyId = string.Empty;

            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");

            using (new SiteContextSwitcher(siteContext))
            {
                var phaseItem = _db.GetItem(dbItem.ID);

                Context.Item = phaseItem;

                var quickAccessMenuService = new QuickAccessMenuService(substituteDevelopmentsRepository);

                // Act
                var result = quickAccessMenuService.GetDevelopmentsCurrentData(propertyId);

                //Assert
                Assert.NotNull(result);
                Assert.Null(result.PhaseId);
            }
        }

        [Fact]
        public void GetPropertiesCurrentData_Default_ReturnsPropertyData()
        {
            var propertyId = ID.NewID;
            var model = new QuickAccessMenu();

            var dbPropertyRelatedItem = new DbItem("PropertyRelatedItem", ID.NewID)
            {
                new DbField("RelatedPropertyDynamicsID", Templates.DynamicsData.Property.Fields.PropertyID)
                {
                    Value = ID.NewID.ToString()
                }
            };

            _db.Add(dbPropertyRelatedItem);

            var propertyRelatedItem = _db.GetItem(dbPropertyRelatedItem.ID);

            var dbPropertyItem = new DbItem("Plot", new ID(), Templates.Pages.PropertyPage.ID)
            {
                new DbField("RelatedPropertyField")
                {
                    Value = propertyRelatedItem.ID.ToString()
                }
            };

            _db.Add(dbPropertyItem);

            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");
            using (new SiteContextSwitcher(siteContext))
            {

                var plotItem = _db.GetItem(dbPropertyItem.ID);

                Context.Item = plotItem;

                model.PropertyId = propertyRelatedItem.Fields[Templates.DynamicsData.Property.Fields.PropertyID].Value;

                var quickAccessMenuService = new QuickAccessMenuService(substituteDevelopmentsRepository);

                //act
                var result = quickAccessMenuService.GetDevelopmentsCurrentData(propertyId.ToString());

                //assert
                Assert.NotNull(result);
                Assert.NotEqual(Guid.Empty, new Guid(model.PropertyId));
            }
        }

        [Fact]
        public void GetPropertiesCurrentData_Default_ReturnsNoRelatedDynamic()
        {
            //arrange
            var propertyId = ID.Null;
            var model = new QuickAccessMenu();
            var dbPropertyItem = new DbItem("Plot", new ID(), Templates.Pages.PropertyPage.ID);
            _db.Add(dbPropertyItem);

            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");
            using (new SiteContextSwitcher(siteContext))
            {
                var plotItem = _db.GetItem(dbPropertyItem.ID);

                Context.Item = plotItem;

                var quickAccessMenuService = new QuickAccessMenuService(substituteDevelopmentsRepository);

                //act
                var result = quickAccessMenuService.GetDevelopmentsCurrentData(propertyId.ToString());

                //assert
                Assert.NotNull(result);
                Assert.Null(model.PropertyId);
            }
        }

        private static FakeSiteContext SetFakeContext(string culture, string extraRootPath = "")
        {
            // Arrange

            return new FakeSiteContext(new StringDictionary()
            {
                ["rootPath"] = "/sitecore/content" + extraRootPath,
                ["culture"] = culture,
                ["database"] = "master",
                ["name"] = "websiteName"
            });
        }
    }
}
