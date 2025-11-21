using BG.Feature.Developments.Controllers;
using BG.Feature.Developments.Models;
using BG.Feature.Developments.Services;
using NSubstitute;
using System.Collections.Generic;
using Xunit;

namespace BG.Feature.Developments.Tests.ControllersTests
{
    public class PhasesControllerTests
    {
        [Fact]
        public void PhasesList_Default_ResponseNotNull()
        {
            // Arrange
            var substitutePhasesService = Substitute.For<IPhasesService>();
            substitutePhasesService.PhasesList().Returns(new List<Phase>());

            var phasesController = new PhasesController(substitutePhasesService);

            // Act
            var result = phasesController.PhasesList();

            // Assert
            Assert.NotNull(result);
        }
    }
}
