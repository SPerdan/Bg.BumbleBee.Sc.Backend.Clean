using BG.Feature.PageContent.Models;
using BG.Feature.PageContent.Repositories;
using BG.Feature.PageContent.Services;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BG.Feature.PageContent.Tests.ServicesTests
{
    public class StatisticsComponentServiceTests : IDisposable
    {
        private readonly Db _db;

        // Will run before each test
        public StatisticsComponentServiceTests()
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
            // clean up code
            if (!disposing || _db == null)
            {
                return;
            }
            _db.Dispose();
        }

        [Fact]
        public void GetStatisticsItems_Default_ReturnsItemsFromMultilist()
        {
            // Arrange
            // Create test items
            var dbItem = new DbItem("Test Item", ID.NewID);
            var dbMultiListField = new DbField(Templates.Statistics.Fields.StatisticsTileSource)
            {
                Value = dbItem.ID.ToString(),
                Type = "MultilistField"
            };

            var dbDataSourceItem = new DbItem("Item", ID.NewID)
            {
                dbMultiListField
            };

            _db.Add(dbItem);
            _db.Add(dbDataSourceItem);

            var dataSourceItem = _db.GetItem(dbDataSourceItem.ID);

            // setup substitutes
            var substitutePageContentRepository = Substitute.For<IPageContentRepository>();

            var statisticsComponentServiceService = new StatisticsComponentService(substitutePageContentRepository);

            using (RenderingContext.EnterContext(new Rendering() {Item = dataSourceItem}))
            {
                // Act
                var result = statisticsComponentServiceService.GetStatisticsItems();

                // Assert
                Assert.Single(result);
            }
        }

        [Fact]
        public void GetStatisticsItems_Default_ReturnsNullFromMultilist()
        {
            // setup substitutes
            var substitutePageContentRepository = Substitute.For<IPageContentRepository>();

            var statisticsComponentServiceService = new StatisticsComponentService(substitutePageContentRepository);

            // Act
            var result = statisticsComponentServiceService.GetStatisticsItems();
            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetBackgroundImage_Default_ReturnsNull()
        {
            // Arrange
            // setup substitutes
            var substitutePageContentRepository = Substitute.For<IPageContentRepository>();
            substitutePageContentRepository.GetImageField(Templates.Statistics.Fields.Image).Throws(new Exception());

            var statisticsComponentServiceService = new StatisticsComponentService(substitutePageContentRepository);

            // Act
            var result = statisticsComponentServiceService.GetBackgroundImage();

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void MapSitecoreItems_Default_ReturnsModel()
        {
            // Arrange
            // setup substitutes
            var substitutePageContentRepository = Substitute.For<IPageContentRepository>();
            var statisticsComponentServiceService = new StatisticsComponentService(substitutePageContentRepository);

            var dbItem = new DbItem("Test Item", ID.NewID);
            var dbMultiListField = new DbField(Templates.Statistics.Fields.StatisticsTileSource)
            {
                Value = dbItem.ID.ToString(),
                Type = "MultilistField"
            };

            var dbDataSourceItem = new DbItem("Item", ID.NewID)
            {
                dbMultiListField
            };

            _db.Add(dbItem);
            _db.Add(dbDataSourceItem);

            var dataSourceItem = _db.GetItem(dbDataSourceItem.ID);

            var imageField = new ImageField(new Field(ID.NewID, dataSourceItem));

            var sourceItems = new List<Item> { dataSourceItem };
            substitutePageContentRepository.GetImageField(Templates.Statistics.Fields.Image).Returns(imageField);

            var model = new StatisticsComponentModel
            {
                StatisticsComponentTiles = sourceItems,
                BackgroundImageItem = dataSourceItem
            };

            using (RenderingContext.EnterContext(new Rendering() {Item = dataSourceItem }))
            {
                // Act
                var result = statisticsComponentServiceService.MapSitecoreItems();

                //Assert
                Assert.Null(result.BackgroundImageItem);
                Assert.Equal(result.StatisticsComponentTiles.Count(), model.StatisticsComponentTiles.Count());
            }
        }
    }
}