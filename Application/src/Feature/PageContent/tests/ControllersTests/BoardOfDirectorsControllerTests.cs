using BG.Feature.PageContent.Controllers;
using BG.Feature.PageContent.Services;
using NSubstitute;
using Sitecore.Data.Items;
using System.Collections.Generic;
using Xunit;

namespace BG.Feature.PageContent.Tests.ControllersTests
{
    public class BoardOfDirectorsControllerTests
    {
        [Fact]
        public void BoardOfDirectors_Default_ResponseNotNull()
        {
            // setup substitutes
            var boardOfDirectorsService = Substitute.For<IBoardOfDirectorsService>();
            boardOfDirectorsService.GetBoardOfDirectorsItems().Returns(new List<Item>());

            var boardOfDirectorsController = new BoardOfDirectorsController(boardOfDirectorsService);

            // Act
            var result = boardOfDirectorsController.BoardOfDirectors();

            // Assert
            Assert.NotNull(result);
        }
    }
}
