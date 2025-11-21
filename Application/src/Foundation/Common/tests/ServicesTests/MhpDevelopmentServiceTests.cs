using BG.Foundation.AzureSearch.Models.PropertiesSearch;
using BG.Foundation.AzureSearch.Services.Mhp;
using BG.Foundation.Common.Services;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.Data;
using Sitecore.FakeDb;
using System;
using Xunit;

namespace BG.Foundation.Common.Tests.ServicesTests
{
    public class MhpDevelopmentServiceTests : IDisposable
    {
        private readonly Db _db;
        private readonly IMhpPropertiesSearchService _substituteMhpPropertiesSearchService;
        private readonly MhpDevelopmentService _mhpDevelopmentService;

        private const string PropertySiteCode = "Q001";
        private const string PropertyPlotCode = "01";
        private readonly ID _propertyItemId = ID.NewID;

        public MhpDevelopmentServiceTests()
        {
            _db = new Db();
            _substituteMhpPropertiesSearchService = Substitute.For<IMhpPropertiesSearchService>();
            _mhpDevelopmentService = new MhpDevelopmentService(_substituteMhpPropertiesSearchService);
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
        public void GetDevelopment_Default_ReturnsNotNull()
        {
            //arrange
            var dBDevItem = new DbItem("Development", ID.NewID,
                Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentPage)
            {
                new DbItem("property", _propertyItemId, ID.NewID)
            };

            _db.Add(dBDevItem);
            var propertyItem = _db.GetItem(_propertyItemId);

            //act
            var result = _mhpDevelopmentService.GetDevelopment(propertyItem);

            //assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetDevelopment_Default_ReturnsNull()
        {
            //act
            var result = _mhpDevelopmentService.GetDevelopment(null);

            //assert
            Assert.Null(result);
        }

        [Fact]
        public void GetProperty_Default_ReturnsNotNull()
        {
            //arrange
            var dbPropertyItem = new DbItem("Item", ID.NewID);

            _db.Add(dbPropertyItem);
            var property = _db.GetItem(dbPropertyItem.ID);

            var propertiesQuery = new PropertiesQuery()
            {
                SiteCode = PropertySiteCode,
                PlotCode = PropertyPlotCode
            };

            _substituteMhpPropertiesSearchService.GetPropertyItem(propertiesQuery).ReturnsForAnyArgs(property);

            //act
            var result = _mhpDevelopmentService.GetProperty(PropertySiteCode, PropertyPlotCode);

            //assert
            Assert.NotNull(result);
            Assert.Equal(property.ID, result.ID);
        }

        [Fact]
        public void GetProperty_Default_ReturnsNull()
        {
            //arrange
            var propertiesQuery = new PropertiesQuery()
            {
                SiteCode = PropertySiteCode,
                PlotCode = PropertyPlotCode
            };

            _substituteMhpPropertiesSearchService.GetPropertyItem(propertiesQuery).ThrowsForAnyArgs(new Exception());

            //act
            var result = _mhpDevelopmentService.GetProperty(PropertySiteCode, PropertyPlotCode);

            //assert
            Assert.Null(result);
        }
    }
}
