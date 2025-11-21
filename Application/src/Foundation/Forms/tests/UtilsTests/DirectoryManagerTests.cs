using BG.Foundation.Forms.Utils;
using Xunit;

namespace BG.Foundation.Forms.Tests.UtilsTests
{
    public class DirectoryManagerTests
    {
        [Fact]
        public void Exists_Default_ReturnsFalse()
        {
            //arrange
            const string path = "/veryRandomPathTest";
            var dm = new DirectoryManager();

            // act
            var result = dm.Exists(path);

            //assert
            Assert.False(result);
        }

        [Fact]
        public void Create_Default_ReturnsNull()
        {
            //arrange
            var dm = new DirectoryManager();

            //act
            var result = dm.Create(null);

            //assert
            Assert.Null(result);
        }

        [Fact]
        public void GetPathCombined_Default_ReturnsNotNull()
        {
            //arrange
            const string path = "/test";
            const string fileName = "testFile";

            var dm = new DirectoryManager();

            //act
            var result = dm.GetPathCombined(path, fileName);

            //assert
            Assert.NotNull(result);
        }
    }
}
