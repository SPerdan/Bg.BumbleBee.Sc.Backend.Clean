using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using System;
using Xunit;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Feature.Developments.Tests.Helpers;
using BG.Feature.Developments.Repositories;
using Sitecore.Sites;

namespace BG.Feature.Developments.Tests.ServicesTests
{
    public class PropertyVirtualTourContentCardRepositoryTests : IDisposable
    {
        private readonly Db _db;

        private const string _propertySiteCode = "A493";
        private const string _propertyPlotCode = "P0002";
        private PropertyVirtualTourContentCardRepository _propertyVirtualTourContentCardRepository;
        private Item _propertyPage;

        public PropertyVirtualTourContentCardRepositoryTests()
        {
            _db = new Db();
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
        public void PropertyVirtualTourContentCard_Default_ReturnsItem()
        {
            // Arrange
            Arrange();

            // Act
            using (new SiteContextSwitcher(DevelopmentsHelper.SetFakeContext()))
            {
                var propertyVirtualTourContentCardItem = _propertyVirtualTourContentCardRepository.GetPropertyVirtualTourContentCards(_propertyPage);
                // Assert
                Assert.NotNull(propertyVirtualTourContentCardItem);
            }
        }

        [Fact]
        public void PropertyVirtualTourContentCard_Default_ReturnsNull()
        {
            // Arrange
            Arrange("S999", "P999");

            // Act
            using (new SiteContextSwitcher(DevelopmentsHelper.SetFakeContext()))
            {
                var propertyVirtualTourContentCardItem = _propertyVirtualTourContentCardRepository.GetPropertyVirtualTourContentCards(_propertyPage);
                // Assert
                Assert.Null(propertyVirtualTourContentCardItem);
            }
        }

        private void Arrange(string siteCode = _propertySiteCode, string plotCode = _propertyPlotCode)
        {
            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var dynamicsBaseDevelopmentTemplate = DevelopmentsHelper.CreateBaseDynamicsDevelopmentTemplate();
            _db.Add(dynamicsBaseDevelopmentTemplate);

            var dynamicsBasePhaseTemplate = DevelopmentsHelper.CreateBaseDynamicsPhaseTemplate();
            _db.Add(dynamicsBasePhaseTemplate);

            var dynamicsPropertyTemplate =
            DevelopmentsHelper.CreateDynamicsPropertyTemplate(dynamicsBaseDevelopmentTemplate.ID, dynamicsBasePhaseTemplate.ID);
            _db.Add(dynamicsPropertyTemplate);

            // Create items
            var dynamicsPropertyDbItem =
                DevelopmentsHelper.CreateDynamicsPropertyItem(dynamicsPropertyTemplate.ID, "Property Item 1", siteCode: _propertySiteCode,
                    plotCode: _propertyPlotCode);

            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDynamicsPropertyFolderPath(), dynamicsPropertyDbItem);

            var path = DevelopmentsHelper.GetPropertVirtualTourContentCardPath();

            DevelopmentsHelper.InsertItemAtPath(_db, path, new DbItem(siteCode));
            DevelopmentsHelper.InsertItemAtPath(_db, $"{path}/{siteCode}", new DbItem(plotCode));
            DevelopmentsHelper.InsertItemAtPath(_db, $"{path}/{siteCode}/{plotCode}", GetPropertyVirtualTourItem());

            _propertyVirtualTourContentCardRepository = new PropertyVirtualTourContentCardRepository();

            _db.Configuration.Settings[Constants.SettingsItems.PropertyVirtualTourContentCardPath] = "/sitecore/content/BGTenant/GroupWebsite/Home/Data/PageContent/VirtualTourContentCard/Properties";

            _propertyPage = ItemExtensions.GetItemById(dynamicsPropertyDbItem.ID);
        }

        private DbItem GetPropertyVirtualTourItem()
        {
            return new DbItem("PropertyVirtualTourItem", new ID(), Templates.PropertyVirtualTourContentCard.ID);
        }
    }
}
