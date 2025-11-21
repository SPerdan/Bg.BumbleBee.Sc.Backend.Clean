using BG.Feature.PageContent.Controllers;
using BG.Feature.PageContent.Models;
using BG.Feature.PageContent.Services;
using NSubstitute;
using Xunit;

namespace BG.Feature.PageContent.Tests.ControllersTests
{
    public class CarouselCardsControllerTests
    {
        [Fact]
        public void CarouselCards_Default_ResponseNotNull()
        {
            var substituteCarouselCardsService = Substitute.For<ICarouselCardsService>();
            substituteCarouselCardsService.PopulateCarouselCards().Returns(new CarouselCards());

            var carouselCardsController = new CarouselCardsController(substituteCarouselCardsService);

            var result = carouselCardsController.CarouselCards();

            Assert.NotNull(result);
        }
    }
}
