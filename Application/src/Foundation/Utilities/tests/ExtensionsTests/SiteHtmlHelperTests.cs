using BG.Foundation.Utilities.Extensions;
using Xunit;

namespace BG.Foundation.Utilities.Tests.ExtensionsTests
{
    public class SiteHtmlHelperTests
    {
        [Fact]
        public void ConditionalClass_Default_ReturnsValue()
        {
            //Arrange
            var cssClass = "testcss";
            // Act
            var result = SiteHtmlHelper.ConditionalClass(true, cssClass);

            // Assert
            Assert.Equal(result, cssClass);
        }


        [Fact]
        public void RenderHtmlConditional_Default_ReturnsValue()
        {
            // Act
            var result = SiteHtmlHelper.RenderHtmlConditional(true, "p", "class", "testcss", false);

            // Assert
            Assert.NotNull(result);
        }


        [Fact]
        public void RenderHtmlConditional_Default_ReturnsNull()
        {
            // Act
            var result = SiteHtmlHelper.RenderHtmlConditional(false, "p", "", "", true);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetNoOfItemsPerColumn_Default_ReturnsValue()
        {
            // Act
            var result = SiteHtmlHelper.GetNoOfItemsPerColumn(14, 5);

            // Assert
            Assert.Equal(3, result);
        }

        [Fact]
        public void ConvertNumberFromString_Default_ReturnsValue()
        {
            // Act
            var result = SiteHtmlHelper.ConvertNumberFromString("3");

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void ConvertNumberFromString_Default_ReturnsNull()
        {
            // Act
            var result = SiteHtmlHelper.ConvertNumberFromString("  ");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void InputEscapedText_Default_ReturnsValue()
        {
            //Arrange
            const string textToBeEscaped = "#$@&Test";
            const string textExpected = "Test";

            // Act
            var result = SiteHtmlHelper.InputEscapedText(textToBeEscaped);

            // Assert
            Assert.NotEmpty(result);
            Assert.Equal(result, textExpected);
        }

        [Fact]
        public void ConvertBytesToMb_Default_ReturnsResultInKiloBytes()
        {
            //Arrange
            const string expectedValue = "2KB";
            // Act
            var result = SiteHtmlHelper.ConvertBytesToReadableSize("1203.00");

            // Assert
            Assert.Equal(expectedValue,result);
        }
        
        [Fact]
        public void ConvertBytesToMb_Default_ReturnsResultInMegaBytes()
        {
            //Arrange
            const string expectedValue = "1.2MB";
            // Act
            var result = SiteHtmlHelper.ConvertBytesToReadableSize("1203000.00");

            // Assert
            Assert.Equal(expectedValue, result);
        }
    }
}