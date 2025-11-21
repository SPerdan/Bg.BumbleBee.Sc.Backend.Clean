using BG.Feature.PageContent.Controllers;
using BG.Feature.PageContent.Models;
using BG.Feature.PageContent.Services;
using NSubstitute;
using Xunit;

namespace BG.Feature.PageContent.Tests.ControllersTests
{
    public class DownloadContentCardControllerTests
    {
        [Fact]
        public void DownloadContentCardController_Default_ResponseNotNull()
        {
            // setup substitutes
            var substituteDownloadContentCardService = Substitute.For<IDownloadContentCardService>();
            substituteDownloadContentCardService.GetDownloadCardsData().Returns(new DownloadContentCard());

            var downloadContentCardController = new DownloadContentCardController(substituteDownloadContentCardService);

            // Act
            var result = downloadContentCardController.GetDownloadCards();

            // Assert
            Assert.NotNull(result);
        }
    }
}
