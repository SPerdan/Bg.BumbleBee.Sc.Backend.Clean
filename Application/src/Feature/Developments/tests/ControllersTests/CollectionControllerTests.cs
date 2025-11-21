using BG.Feature.Developments.Controllers;
using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.CollectionMapsSearch;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Services;
using BG.Foundation.JsonResults.Models.TableConfigurations;
using NSubstitute;
using Sitecore.Data;
using Sitecore.FakeDb;
using System;
using System.Collections.Generic;
using Xunit;

namespace BG.Feature.Developments.Tests.ControllersTests
{
    public class CollectionControllerTests
    {
        private readonly Db _db;
        private readonly IPropertiesService _propertiesService;
        private readonly IPropertiesSearchService _propertiesSearchService;
        private readonly ICollectionMapsSearchService _collectionMapsSearchService;
        private readonly CollectionController _collectionController;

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

        public CollectionControllerTests()
        {
            _db = new Db();
            _propertiesService = Substitute.For<IPropertiesService>();
            _propertiesSearchService = Substitute.For<IPropertiesSearchService>();
            _collectionMapsSearchService = Substitute.For<ICollectionMapsSearchService>();

            _collectionController = new CollectionController(_propertiesService, _propertiesSearchService, _collectionMapsSearchService);
        }

        [Fact]
        public void Collections_Properties_Default_Results()
        {
            // Arrange
            var dbItem = new DbItem("Item", ID.NewID);

            _db.Add(dbItem);
            var dataSourceItem = _db.GetItem(dbItem.ID);

            var collectionId = ID.NewID.ToString();
            var collectionPropertyMapID = ID.NewID.ToString();
            var propertyId = ID.NewID;

            var collectionMapItem = new CollectionMapItem()
            { 
                CollectionId = collectionId,
                CollectionPropertyMapID = collectionPropertyMapID,
                PropertyId = propertyId.ToString()
            };

            var propertyItem = new PropertyItem()
            {
                PropertyId = propertyId
            };

            var propertyTableData = new TableData<PropertyData>()
            {
                Items = new List<PropertyData>() { new PropertyData() }
            };

            _collectionMapsSearchService.SearchCollectionMapsService(Arg.Any<ICollectionMapsQuery>()).Returns(new List<CollectionMapItem>() { collectionMapItem });
            _propertiesSearchService.SearchProperties(Arg.Any<IPropertiesQuery>()).Returns(new List<PropertyItem>() { propertyItem });
            _propertiesService.PropertiesTableData(Arg.Any<IEnumerable<PropertyItem>>(), Arg.Any<string>(), Arg.Any<int>()).Returns(propertyTableData);

            // Act
            var result = _collectionController.CollectionOfProperties(10, dataSourceItem.ID.ToString());

            // Assert
            Assert.NotNull(result);
        }
    }
}
