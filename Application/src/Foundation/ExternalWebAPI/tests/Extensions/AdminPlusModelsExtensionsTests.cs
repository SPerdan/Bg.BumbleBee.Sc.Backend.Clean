using BG.Foundation.ExternalWebAPI.Extensions;
using System;
using Xunit;

namespace BG.Foundation.ExternalWebAPI.Tests.Extensions
{
    public class AdminPlusModelsExtensionsTests
    {
        private readonly string _text = @"Test content containing this image {0} and this image {1}";

        private readonly string _relativeTestImage = "<img src=\"test/image1.jpg\">";
        private readonly string _relativeTestImageWithoutSrc = "<img src=\"test/image1.jpg\">";
        private readonly string _absoluteTestImage = "<img src=\"http://www.test.com/test/image2.jpg\">";
        private readonly string _customDomain = "domain.com";

        [Fact]
        public void UpdateImagesWithCustomHostName_ForRelativeUrls()
        {
            var result = String.Format(_text, _relativeTestImage, _relativeTestImage).UpdateImagesWithCustomHostName(_customDomain);

            Assert.Contains(_customDomain, result);
        }

        [Fact]
        public void UpdateImagesWithCustomHostName_ForAbsoluteUrls()
        {
            var result = string.Format(_text, _absoluteTestImage, _absoluteTestImage).UpdateImagesWithCustomHostName(_customDomain);

            Assert.Contains(_customDomain, result);
        }

        [Fact]
        public void UpdateImageWithCustomHostName_InvalidDomain()
        {
            var text = string.Format(_text, _absoluteTestImage, _absoluteTestImage);
            var result = text.UpdateImagesWithCustomHostName(string.Empty);

            Assert.Equal(result, text);
        }

        [Fact]
        public void UpdateImageWithCustomHostName_SrcNotSet()
        {
            var result = string.Format(_text, _relativeTestImageWithoutSrc, _absoluteTestImage).UpdateImagesWithCustomHostName(_customDomain);

            Assert.Contains(_customDomain, result);
        }

        [Fact]
        public void IsProxyEnabled_Default_ReturnsTrue()
        {
            var result = AdminPlusExtensions.IsProxyEnabled();

            Assert.True(result);
        }
    }
}
