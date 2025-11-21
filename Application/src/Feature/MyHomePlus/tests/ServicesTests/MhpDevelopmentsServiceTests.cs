using BG.Feature.MyHomePlus.Models.Developments;
using BG.Feature.MyHomePlus.Repositories;
using BG.Feature.MyHomePlus.Services;
using BG.Foundation.BumbleBeeScSettings.Models.Development;
using BG.Foundation.Common.Services;
using NSubstitute;
using Sitecore.Data;
using Sitecore.FakeDb;
using System;
using System.Linq;
using Xunit;

namespace BG.Feature.MyHomePlus.Tests.ServicesTests
{
    public class MhpDevelopmentsServiceTests : IDisposable
    {
        private readonly Db _db;
        private readonly IMhpRepository _substituteMhpRepository;
        private readonly MhpDevelopmentsService mhpDevelopmentsService;
        private readonly IMhpDevelopmentService _substituteMhpDevelopmentService;
        private const string PropertySiteCode = "Q001";
        private const string PropertyPlotCode = "01";
        private readonly ID _propertyItemId = ID.NewID;

        public MhpDevelopmentsServiceTests()
        {
            _db = new Db();
            _substituteMhpRepository = Substitute.For<IMhpRepository>();
            _substituteMhpDevelopmentService = Substitute.For<IMhpDevelopmentService>();
            mhpDevelopmentsService = new MhpDevelopmentsService(_substituteMhpRepository, _substituteMhpDevelopmentService);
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
        public void GetDevelopmentById_Default_ReturnsResult()
        {
            // Arrange
            var dbItem = new DbItem("Development", ID.NewID,
                Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentPage);
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);
            var devItem = new DevelopmentItem()
            {
                Address = "test",
                Name = "test",
                ShortDescription = "test short description"
            };

            _substituteMhpRepository.GetItem(item.ID).ReturnsForAnyArgs(item);

            _substituteMhpRepository.PopulateDevelopmentItem(item).ReturnsForAnyArgs(devItem);
            // Act
            var result = mhpDevelopmentsService.GetDevelopmentById(item.ID.ToString());

            // Assert
            Assert.NotNull(result);
        }

        [Theory]
        [InlineData("")]
        [InlineData("itemId")]
        public void GetDevelopmentById_Default_ReturnsNull(string testValue)
        {
            // Arrange
            if (testValue.Equals("itemId"))
            {
                var dbItem = new DbItem("Development", ID.NewID,
                    Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentPage);
                _db.Add(dbItem);
                var item = _db.GetItem(dbItem.ID);
                testValue = item.ID.ToString();
            }

            // Act
            var result = mhpDevelopmentsService.GetDevelopmentById(testValue);

            // Assert
            Assert.NotNull(result);
            Assert.Null(result.Name);
        }

        [Theory]
        [InlineData("")]
        [InlineData("red")]
        public void GetDevelopmentTheme_Default_ReturnsModel(string testValue)
        {
            var propertyId = ID.NewID;
            // Arrange
            var dbLayout = new DbItem("layoutTheme", ID.NewID, Foundation.BaseTemplates.Templates.LayoutTheme.TemplateId)
            {
                new DbItem("Development", ID.NewID,
                    Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentPage)
                {
                    new DbItem("property", propertyId, ID.NewID)
                }
            };

            _db.Add(dbLayout);
            var propertyItem = _db.GetItem(propertyId);

            var themeColors = new DevelopmentTheme()
            {
                PrimaryColor = testValue,
            };


            _substituteMhpRepository.GetDevelopmentTheme(propertyItem).ReturnsForAnyArgs(themeColors);

            // Act
            var result = mhpDevelopmentsService.GetDevelopmentTheme(propertyItem);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(result.PrimaryColor, themeColors.PrimaryColor);
        }


        [Fact]
        public void GetDevelopmentTheme_GetFieldsFromDevelopment_ReturnsValue()
        {
            // Arrange
            var dBDevItem = new DbItem("Development", ID.NewID,
                Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentPage)
            {
                new DbItem("property", _propertyItemId, ID.NewID)
            };
            
            _db.Add(dBDevItem);
            var propertyItem = _db.GetItem(_propertyItemId);
          
            _substituteMhpDevelopmentService.GetProperty(PropertySiteCode, PropertyPlotCode).ReturnsForAnyArgs(propertyItem);
            _substituteMhpDevelopmentService.GetDevelopment(propertyItem).ReturnsForAnyArgs(propertyItem.Parent);

            var themeColors = new DevelopmentTheme()
            {
                PrimaryColor = "red"
            };

            _substituteMhpRepository.GetDevelopmentTheme(propertyItem).ReturnsForAnyArgs(themeColors);

            // Act
            var result = mhpDevelopmentsService.GetDevelopmentTheme(propertyItem, PropertySiteCode);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(result.PrimaryColor, themeColors.PrimaryColor);
        }

        [Fact]
        public void GetDevelopmentLogo_Default_ReturnsModel()
        {
            // Arrange
            var dbItem = new DbItem("Development", ID.NewID,
                Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentPage)
            {
                new DbItem("property", ID.NewID, ID.NewID)
            };
            _db.Add(dbItem);
            var propertyItem = _db.GetItem(dbItem.ID).Children.FirstOrDefault();

            var developmentLogo = new DevelopmentLogo()
            {
                CurrentItem = propertyItem,
                Image = "imagehere"
            };

            _substituteMhpRepository.GetLogo(developmentLogo.CurrentItem, Foundation.BaseTemplates.Templates.DevelopmentLogo.Fields.DevelopmentLogo).ReturnsForAnyArgs(developmentLogo);

            // Act
            var result = mhpDevelopmentsService.GetLogo(propertyItem, Foundation.BaseTemplates.Templates.DevelopmentLogo.Fields.DevelopmentLogo);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(result.CurrentItem, developmentLogo.CurrentItem);
        }
    }
}