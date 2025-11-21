using Xunit;
using BG.Feature.Redirect.Models;

namespace BG.Feature.Redirect.Tests.ServicesTests
{
    public class RedirectMapResolverServiceTests
    {
        private static readonly string _groupWebsiteVirtualFolder = "/";
        private static readonly string _query = "?utm_source=12345&utm_campaign=web-test-123";

        [Fact]
        public void GroupWebsite_Query_Returns_Url()
        {
            // Arrange
            var input = "/my-output";
            var target = "/about-us";

            var redirectMapping = new RedirectMapping()
            {
                IsRegex = false,
                PreserveQueryString = true,
                Domain = string.Empty,
                Target = target
            };

            // Act
            var result = Helpers.RedirectHelper.GetTargetUrl(redirectMapping, input, string.Empty, _groupWebsiteVirtualFolder);

            // Assert
            Assert.Equal(result, target);
        }

        [Fact]
        public void GroupWebsite_WithParamsAndRegularExpression_Returns_Url()
        {
            // Arrange
            var target = "/buying-with-us/your-buying-journey";
            var redirectMapping = new RedirectMapping()
            {
                IsRegex = true,
                Pattern = "^/our-vision(/.*)?$",
                PreserveQueryString = true,
                Domain = string.Empty,
                Target = target
            };
            var expectedResult = $"{target}{_query}";

            // Act
            var result = Helpers.RedirectHelper.GetTargetUrl(redirectMapping, "/our-vision/part1/part2/part3/", _query, _groupWebsiteVirtualFolder);

            // Assert
            Assert.Equal(result, expectedResult);
        }

        [Fact]
        public void Microsite_Query_Returns_Url()
        {
            // Arrange
            var input = "/feeds/";
            var target = "/about-us";
            var redirectMapping = new RedirectMapping()
            {
                IsRegex = false,
                PreserveQueryString = true,
                Domain = "https://dev.endavaberkeleyfoundation.co.uk",
                Target = target
            };

            // Act
            var result = Helpers.RedirectHelper.GetTargetUrl(redirectMapping, input, _query, _groupWebsiteVirtualFolder);

            // Assert
            Assert.Equal(result, $"{target}{_query}");
        }

        [Fact]
        public void Microsite_Query_WithParamsAndRegularExpression_Returns_Url()
        {
            // Arrange
            var input = "/xgrid/";
            var target = "/about-us";
            var redirectMapping = new RedirectMapping()
            {
                IsRegex = true,
                Pattern = "^/xgrid(/.*)?$",
                PreserveQueryString = true,
                Domain = "https://dev.endavaberkeleyfoundation.co.uk",
                Target = target
            };

            // Act
            var result = Helpers.RedirectHelper.GetTargetUrl(redirectMapping, input, _query, _groupWebsiteVirtualFolder);

            // Assert
            Assert.Equal(result, $"{target}{_query}");
        }
    }
}
