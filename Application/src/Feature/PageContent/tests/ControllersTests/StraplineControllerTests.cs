using BG.Feature.PageContent.Controllers;
using BG.Feature.PageContent.Models;
using BG.Feature.PageContent.Services;
using NSubstitute;
using Xunit;

namespace BG.Feature.PageContent.Tests.ControllersTests
{
    public class StraplineControllerTests
    {
        [Fact]
        public void StraplineController_Default_ResponseNotNull()
        {
            // setup substitutes
            var substituteStatisticsComponentService = Substitute.For<IStraplineService>();
            substituteStatisticsComponentService.GetStraplineData().Returns(new Strapline());

            var straplineController = new StraplineController(substituteStatisticsComponentService);

            // Act
            var result = straplineController.GetStrapline();

            // Assert
            Assert.NotNull(result);
        }
    }
}
