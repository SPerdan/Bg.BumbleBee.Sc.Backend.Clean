using BG.Foundation.Utilities.Extensions;
using System.Collections.Generic;
using Xunit;

namespace BG.Foundation.Utilities.Tests.ExtensionsTests
{
    public class StringExtensionsTests
    {
        private const string UncompressedText = "[{'Id':1,'SearchDate':'10 December 2020','SearchPrice':'2000','SearchPropertyType':'Flat','SearchBedrooms':'3','SearchLocation':'test'}]";
        private const string CompressedText = "i65W90xRtzLUUQ9OTSxKznBJLElVt1I3NFBwSU1OzU1KLVIwMjAyUIfJBxRlJoMUGBkYIAvmF6QWlVSGVBaA5NxyEkvgGpxSU4ry83OLgeLGcEGf/OTEksz8PKBgSWpxiXptLAA=";

        [Fact]
        public void ReplaceSubString_Default_ReturnsValue()
        {
            //Arrange
            const string input = "-/media";
            const string pattern = "-/media";
            const string replacement = "/-/media";

            // Act
            var result = StringExtensions.ReplaceSubString(input, pattern, replacement);

            // Assert
            Assert.Equal(replacement, result);
            Assert.Equal(replacement.Length, result.Length);
        }

        [Fact]
        public void Compress_Default_ReturnsValue()
        {
            var result = UncompressedText.Compress();

            Assert.NotNull(result);
            Assert.Equal(CompressedText, result);
        }

        [Fact]
        public void Decompress_Default_ReturnsValue()
        {
            var result = CompressedText.Decompress();

            Assert.NotNull(result);
            Assert.Equal(UncompressedText, result);
        }

        [Fact]
        public void ReplaceKeywords_Default_ReturnsValue()
        {
            //arrange
            var src = "{{token}}";
            var expectedText = "testTokenReplaced";
            var replacements = new Dictionary<string, string>
            {
                {src, expectedText},
            };

            //act
            var result = StringExtensions.ReplaceKeywords(src, replacements);
            //assert
            Assert.NotNull(result);
            Assert.Equal(expectedText, result);
        }
    }
}
