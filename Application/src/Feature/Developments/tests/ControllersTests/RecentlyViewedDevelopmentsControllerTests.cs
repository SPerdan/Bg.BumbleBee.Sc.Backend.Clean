using BG.Feature.Developments.Controllers;
using BG.Feature.Developments.Models;
using BG.Feature.Developments.Services;
using NSubstitute;
using System.Collections.Generic;
using Xunit;

namespace BG.Feature.Developments.Tests.ControllersTests
{
    public class RecentlyViewedDevelopmentsControllerTests
    {
        [Fact]
        public void GetRecentlyViewedDevelopments_Default_ReturnsResult()
        {
            // Arrange
            var substituteRecentlyViewedDevelopmentsService = Substitute.For<IRecentlyViewedDevelopmentsService>();
            substituteRecentlyViewedDevelopmentsService.GetRecentlyViewDevelopments().Returns(new List<DevelopmentBaseData>());

            var recentlyViewedDevelopmentsController = new RecentlyViewedDevelopmentsController(substituteRecentlyViewedDevelopmentsService);

            // Act
            var result = recentlyViewedDevelopmentsController.GetRecentlyViewedDevelopments();

            // Assert
            Assert.NotNull(result);
        }
    }
}
