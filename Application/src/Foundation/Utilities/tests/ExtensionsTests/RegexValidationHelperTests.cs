using BG.Foundation.Utilities.Extensions;
using Xunit;

namespace BG.Foundation.Utilities.Tests.ExtensionsTests
{
    public class RegexValidationHelperTests
    {
        [Fact]
        public void VerifyRegEx_Default_ReturnsTrue()
        {
            //Arrange
            // Act
            var result = RegexValidationHelper.VerifyRegEx("test");

            // Assert
            Assert.True(result);
        }
        [Theory]
        [InlineData(@"^(?:192\.|127\.([0-9]|[0-9][0-9]|1([0-9][0-9])|2([0-4][0-9]|5[0-5]))\." +
                    @"([0-9]|[0-9][0-9]|1([0-9][0-9])|2([0-4][0-9]|5[0-5]))\.([0-9]|[1-9][0-9]|1([0-9][0-9])|2([0-4][0-9]|5[0-4]))$")]
        [InlineData("")]
        public void VerifyRegEx_Default_ReturnsFalse(string testPattern)
        {
            var result = RegexValidationHelper.VerifyRegEx(testPattern);

            Assert.False(result);
        }
    }
}
