using BG.Foundation.MediaSettings.Utils;
using Xunit;

namespace BG.Foundation.MediaSettings.Tests.Utils
{
    public class CharactersToBeReplacedConfigElementTests
    {
        [Fact]
        public void CharactersToBeReplacedConfigElement_HasElements()
        {
            var elements = CharactersToBeReplacedConfigElement.GetElements();

            Assert.NotNull(elements);
            Assert.True(elements.Count == 1);
            Assert.Equal("-", elements[0].NewValue);
            Assert.Equal("~", elements[0].OldValue);
        }
    }
}
