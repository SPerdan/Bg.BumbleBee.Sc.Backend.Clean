using BG.Feature.Developments.Controllers;
using BG.Feature.Developments.Models;
using BG.Feature.Developments.Services;
using NSubstitute;
using Sitecore.Data;
using System.IO;
using System.Web;
using Xunit;

namespace BG.Feature.Developments.Tests.ControllersTests
{
    public class PropertyImageCarouselControllerTests
    {
        [Fact]
        public void ImageCarousel_Default_ReturnsResult()
        {
            // Arrange
            var developmentid = ID.NewID.ToString();
            var propertyid = ID.NewID.ToString();

            var queryString = "developmentid=" + developmentid + "&propertyid=" + propertyid;


            HttpContext.Current = new HttpContext(
                new HttpRequest("", "http://tempuri.org", queryString),
                new HttpResponse(new StringWriter())
            );

            var substitutePropertiesService = Substitute.For<IPropertiesService>();
            substitutePropertiesService.GetImageCarouselData(new ID(developmentid), new ID(propertyid)).Returns(new PropertyImageCarousel());

            var propertyImageCarouselController = new PropertyImageCarouselController(substitutePropertiesService);

            // Act
            var result = propertyImageCarouselController.ImageCarousel();

            // Assert
            Assert.NotNull(result);
        }
    }
}
