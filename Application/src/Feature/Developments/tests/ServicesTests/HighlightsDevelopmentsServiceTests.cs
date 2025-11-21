using BG.Feature.Developments.Models;
using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Services;
using BG.Feature.Developments.Tests.Helpers;
using NSubstitute;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using System;
using Xunit;

namespace BG.Feature.Developments.Tests.ServicesTests
{
    public class HighlightsDevelopmentsServiceTests : IDisposable
    {
        private readonly Db _db;

        private readonly IDevelopmentsRepository _developmentsRepository;
        private readonly IDevelopmentsService _developmentsService;

        private readonly HighlightsDevelopmentsService _highlightsDevelopmentsService;

        public HighlightsDevelopmentsServiceTests()
        {
            _db = new Db();
            _developmentsRepository = Substitute.For<IDevelopmentsRepository>();
            _developmentsService = Substitute.For<IDevelopmentsService>();

            _highlightsDevelopmentsService = new HighlightsDevelopmentsService(_developmentsRepository, _developmentsService);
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

        [Fact]
        public void GetHighlightsDevelopments_Default_ReturnsItem()
        {
            // Arrange
            var dbItem = new DbItem("Item", ID.NewID);

            _db.Add(dbItem);
            var dataSourceItem = _db.GetItem(dbItem.ID);

            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate();
            _db.Add(developmentPageTemplate);

            // Create Items
            const string price = "34334343";
            const string developmentName = "Grand Union";
            const string developmentAddress = "London, HA0 1NW";
            const string developmentUrl = "/developments/London/Alperton/Grand-Union";

            var developmentPageItem1 =
                DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development Page 1");
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), developmentPageItem1);

            var developmentBase = new DevelopmentBaseData
            {
                DevelopmentName = developmentName,
                DevelopmentAddress = developmentAddress,
                DevelopmentUrl = developmentUrl
            };

            _developmentsRepository.GetRenderingDataSourceItem().Returns(dataSourceItem);
            _developmentsRepository.GetDevelopmentBaseData(Arg.Any<Item>()).Returns(developmentBase);

            _developmentsService.GetRelatedDynamicsItem(Arg.Any<Item>()).Returns(dataSourceItem);
            _developmentsService
                .GetDevelopmentPriceRange(Arg.Any<string>(), Arg.Is<Item>(dataSourceItem), out Arg.Any<int>())
                .Returns(price);

            // Act
            var result = _highlightsDevelopmentsService.GetHighlightsDevelopments();

            // Assert
            Assert.NotNull(result);
            foreach (var item in result)
            {
                Assert.Equal(price, item.PriceRange);
                Assert.Equal(developmentAddress, item.DevelopmentAddress);
                Assert.Equal(developmentName, item.DevelopmentName);
                Assert.Equal(developmentUrl, item.DevelopmentUrl);
            }
        }

        [Fact]
        public void GetHighlightsDevelopments_DevelopmentPageNull_ReturnsItem()
        {
            // Arrange
            var dbItem = new DbItem("Item", ID.NewID);

            _db.Add(dbItem);
            var dataSourceItem = _db.GetItem(dbItem.ID);

            DevelopmentsHelper.SetDefaultStructure(_db);

            // Create templates
            var developmentPageTemplate = DevelopmentsHelper.CreateDevelopmentPageTemplate();
            _db.Add(developmentPageTemplate);

            // Create Items
            const string price = "34334343";
            const string developmentName = "Grand Union";
            const string developmentAddress = "London, HA0 1NW";
            const string developmentUrl = "/developments/London/Alperton/Grand-Union";

            var developmentPageItem1 =
                DevelopmentsHelper.CreateDevelopmentPage(developmentPageTemplate.ID, "Development Page 1");
            DevelopmentsHelper.InsertItemAtPath(_db, DevelopmentsHelper.GetDevelopmentPagesFolderPath(), developmentPageItem1);

            _developmentsRepository.GetRenderingDataSourceItem().Returns(dataSourceItem);

            // Act
            var result = _highlightsDevelopmentsService.GetHighlightsDevelopments();

            // Assert
            Assert.NotNull(result);
            foreach (var item in result)
            {
                Assert.Equal(price, item.PriceRange);
                Assert.Equal(developmentAddress, item.DevelopmentAddress);
                Assert.Equal(developmentName, item.DevelopmentName);
                Assert.Equal(developmentUrl, item.DevelopmentUrl);
            }
        }

        [Fact]
        public void GetHighlightsDevelopments_TreeListEmpty_ReturnsEmptyData()
        {
            // Act
            var result = _highlightsDevelopmentsService.GetHighlightsDevelopments();

            // Assert
            Assert.Empty(result);
        }
    }
}
