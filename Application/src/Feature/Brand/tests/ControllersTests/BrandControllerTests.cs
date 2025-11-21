using BG.Feature.Brand.Controllers;
using BG.Feature.Brand.Services;
using NSubstitute;
using Sitecore.Data.Items;
using System.Collections.Generic;
using Xunit;

namespace BG.Feature.Brand.Tests.ControllersTests
{
    public class BrandControllerTests
    {
        [Fact]
        public void GetBrands_Default_ResponseNotNull()
        {
            // Arrange
            // Create test items

            // setup substitutes
            var substituteBrandService = Substitute.For<IBrandService>();
            substituteBrandService.GetBrands().Returns(new List<Item>());

            var brandController = new BrandController(substituteBrandService);

            // Act
            var result = brandController.GetBrands();

            // Assert
            Assert.NotNull(result);
        }
    }
}
