using BG.Feature.PageContent.Controllers;
using BG.Feature.PageContent.Models;
using BG.Feature.PageContent.Services;
using NSubstitute;
using Xunit;

namespace BG.Feature.PageContent.Tests.ControllersTests
{
    public class MarketingMediaCardControllerTests
    {
        [Fact]
        public void MarketingMediaCardController_Default_ResponseNotNull()
        {
            // setup substitutes
            var substituteMarketingMediaCardService = Substitute.For<IMarketingMediaCardService>();
            substituteMarketingMediaCardService.GetMarketingMediaCardsData().Returns(new MarketingMediaCard());

            var marketingMediaCardController = new MarketingMediaCardController(substituteMarketingMediaCardService);

            // Act
            var result = marketingMediaCardController.GetMarketingMediaCards();

            // Assert
            Assert.NotNull(result);
        }
    }
}