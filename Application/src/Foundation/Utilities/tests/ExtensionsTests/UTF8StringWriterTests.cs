using BG.Foundation.Utilities.Extensions;
using System.Text;
using Xunit;

namespace BG.Foundation.Utilities.Tests.ExtensionsTests
{
    public class Utf8StringWriterTests
    {

        [Fact]
        public void UTF8StringWriter_Default_ReturnsStringWriter()
        {
            var stringWriter = new Utf8StringWriter();

            Assert.NotNull(stringWriter);
            Assert.Equal(Encoding.UTF8, stringWriter.Encoding);
        }
    }
}
