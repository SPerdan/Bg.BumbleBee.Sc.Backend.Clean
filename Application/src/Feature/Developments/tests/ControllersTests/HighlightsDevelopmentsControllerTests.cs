using BG.Feature.Developments.Controllers;
using BG.Feature.Developments.Models;
using BG.Feature.Developments.Services;
using NSubstitute;
using System.Collections.Generic;
using Xunit;

namespace BG.Feature.Developments.Tests.ControllersTests
{
    public class HighlightsDevelopmentsControllerTests
    {
        [Fact]
        public void HighlightsDevelopments_Default_ReturnsResult()
        {
            // Arrange
            var substituteHighlightsDevelopmentsService = Substitute.For<IHighlightsDevelopmentsService>();
            substituteHighlightsDevelopmentsService.GetHighlightsDevelopments().Returns(new List<DevelopmentBaseData>());

            var highlightsDevelopmentsController = new HighlightsDevelopmentsController(substituteHighlightsDevelopmentsService);

            // Act
            var result = highlightsDevelopmentsController.GetHighlightsDevelopments();

            // Assert
            Assert.NotNull(result);
        }
    }
}
