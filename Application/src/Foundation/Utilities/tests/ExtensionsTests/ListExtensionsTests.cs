using BG.Foundation.Utilities.Extensions;
using System.Collections.Generic;
using Xunit;

namespace BG.Foundation.Utilities.Tests.ExtensionsTests
{
    public class ListExtensionsTests
    {
        [Fact]
        public void ExceptWhere_Default_ReturnsList()
        {
            var listExpected = new List<string>();
            listExpected.Add("test");

            var listToCompare = new List<string>();
            listToCompare.Add("test");
            listToCompare.Add("test2");
            // Act
            var result = listToCompare.ExceptWhere(q => !q.Contains("test2"));

            // Assert
            Assert.Contains("test", listToCompare);
            Assert.Equal(listExpected, result);
        }
    }
}
