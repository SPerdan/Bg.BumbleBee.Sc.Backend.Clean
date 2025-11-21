using BG.Feature.PageContent.Controllers;
using BG.Feature.PageContent.Services;
using NSubstitute;
using Sitecore.Data.Items;
using System.Collections.Generic;
using Xunit;

namespace BG.Feature.PageContent.Tests.ControllersTests
{
    public class ImageCarouselControllerTests
    {
        [Fact]
        public void GetImageCarousel_Default_ResponseNotNull()
        {

            // setup substitutes
            var substituteImageCarouselService = Substitute.For<IImageCarouselService>();
            substituteImageCarouselService.GetImagesCarousel().Returns(new List<Item>());

            var imageCarouselController = new ImageCarouselController(substituteImageCarouselService);

            // Act
            var result = imageCarouselController.ImageCarousel();

            // Assert
            Assert.NotNull(result);
        }
    }
}
