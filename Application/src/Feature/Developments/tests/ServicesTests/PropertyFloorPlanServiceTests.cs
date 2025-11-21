using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Services;
using NSubstitute;
using Sitecore;
using Sitecore.Data;
using Sitecore.FakeDb;
using System;
using System.Linq;
using Xunit;

namespace BG.Feature.Developments.Tests.ServicesTests
{
    public class PropertyFloorPlanServiceTests : IDisposable
    {
        private readonly Db _db;
        public PropertyFloorPlanServiceTests()
        {
            _db = new Db();
            _db.Configuration.Settings[Foundation.BumbleBeeScSettings.Constants.Separators.Dash] = "-";
            _db.Configuration.Settings[Foundation.BumbleBeeScSettings.Constants.Separators.Space] = " ";
            _db.Configuration.Settings[Foundation.BumbleBeeScSettings.Constants.Separators.Underscore] = "_";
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
        public void PropertyFloorPlan_Default_ReturnsItem()
        {
            // Assert
            var dbPropertyItem = new DbItem("Item", ID.NewID);

            _db.Add(dbPropertyItem);

            var itemDb = new DbItem("H550_0511", new ID(), TemplateIDs.Folder)
            {
                new DbItem("H550_0511_0_plotimage_The-Bennington", new ID()),
                new DbItem("H550_0511_1_sitemap_Location-of-Property-599", new ID()),
                new DbItem("H550_0511_2_sitemap_Location-of-Property-599", new ID())
            };
            _db.Add(itemDb);

            var item = _db.GetItem(itemDb.ID);

            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();
            substituteDevelopmentsRepository.GetPropertyFloorPlanMediaFolder(Arg.Any<ID>()).Returns(item);
            substituteDevelopmentsRepository.GetCurrentRenderingDataSourceId().Returns("Home/Data/Developments/PropertyFloorPlan/PropertyFloorPlan");

            var propertyFloorPlanService = new PropertyFloorPlanService(substituteDevelopmentsRepository);

            // Act
            var result = propertyFloorPlanService.GetPropertyFloorPlan(dbPropertyItem.ID);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(item.Children.Count, result.PropertyFloorPlanItems.Count());
        }

        [Fact]
        public void PropertyFloorPlan_DataSourceIsNull_ReturnsItem()
        {
            // Assert
            var dbPropertyItem = new DbItem("Item", ID.NewID);
            _db.Add(dbPropertyItem);

            var itemDb = new DbItem("H550_0511", new ID(), TemplateIDs.Folder)
            {
                new DbItem("H550_0511_0_plotimage_The-Bennington", new ID()),
                new DbItem("H550_0511_1_sitemap_Location-of-Property-599", new ID()),
                new DbItem("H550_0511_2_sitemap_Location-of-Property-599", new ID())
            };
            _db.Add(itemDb);

            var item = _db.GetItem(itemDb.ID);

            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();
            substituteDevelopmentsRepository.GetPropertyFloorPlanMediaFolder(Arg.Any<ID>()).Returns(item);

            var propertyFloorPlanService = new PropertyFloorPlanService(substituteDevelopmentsRepository);

            // Act
            var result = propertyFloorPlanService.GetPropertyFloorPlan(dbPropertyItem.ID);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(item.Children.Count, result.PropertyFloorPlanItems.Count());
            Assert.Null(result.DataSourceItem);
        }

        [Fact]
        public void PropertyFloorPlan_PropertyFloorPlanMediaFolderReturnEmpty_ReturnsItem()
        {
            // Assert
            var dbPropertyItem = new DbItem("Item", ID.NewID);
            _db.Add(dbPropertyItem);

            var itemDb = new DbItem("H550_0511", new ID());
            _db.Add(itemDb);

            var item = _db.GetItem(itemDb.ID);

            var substituteDevelopmentsRepository = Substitute.For<IDevelopmentsRepository>();
            substituteDevelopmentsRepository.GetPropertyFloorPlanMediaFolder(Arg.Any<ID>()).Returns(item);

            var propertyFloorPlanService = new PropertyFloorPlanService(substituteDevelopmentsRepository);

            // Act
            var result = propertyFloorPlanService.GetPropertyFloorPlan(dbPropertyItem.ID);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result.PropertyFloorPlanItems);
            Assert.Null(result.DataSourceItem);
        }
    }
}
