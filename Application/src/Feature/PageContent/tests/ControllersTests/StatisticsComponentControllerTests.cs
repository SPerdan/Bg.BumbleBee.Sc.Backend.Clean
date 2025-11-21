using BG.Feature.PageContent.Controllers;
using BG.Feature.PageContent.Models;
using BG.Feature.PageContent.Services;
using NSubstitute;
using Xunit;

namespace BG.Feature.PageContent.Tests.ControllersTests
{
    public class StatisticsComponentControllerTests
    {
        [Fact]
        public void StatisticsComponent_Default_ResponseNotNull()
        {
            // setup substitutes
            var substituteStatisticsComponentService = Substitute.For<IStatisticsComponentService>();
            substituteStatisticsComponentService.MapSitecoreItems().Returns(new StatisticsComponentModel());

            var statisticsComponentController = new StatisticsComponentController(substituteStatisticsComponentService);

            // Act
            var result = statisticsComponentController.StatisticsComponent();

            // Assert
            Assert.NotNull(result);
        }
    }
}