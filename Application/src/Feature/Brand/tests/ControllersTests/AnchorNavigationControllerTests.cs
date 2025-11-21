using BG.Feature.Brand.Controllers;
using BG.Feature.Brand.Models;
using BG.Feature.Brand.Services;
using NSubstitute;
using Xunit;

namespace BG.Feature.Brand.Tests.ControllersTests
{
    public class AnchorNavigationControllerTests
    {
        [Fact]
        public void GetAnchorNavigation_Default_ResponseNotNull()
        {

            // setup substitutes
            var substituteAnchorNavigationService = Substitute.For<IAnchorNavigationService>();
            substituteAnchorNavigationService.MapSitecoreItems().Returns(new AnchorNavigation());

            var anchorNavigationController = new AnchorNavigationController(substituteAnchorNavigationService);

            // Act
            var result = anchorNavigationController.GetAnchorNavigation();

            // Assert
            Assert.NotNull(result);
        }
    }
}
