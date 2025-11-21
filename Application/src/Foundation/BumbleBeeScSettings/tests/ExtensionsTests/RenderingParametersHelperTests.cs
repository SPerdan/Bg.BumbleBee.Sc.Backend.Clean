using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.Mvc.Presentation;
using System.Collections.Generic;
using Xunit;

namespace BG.Foundation.BumbleBeeScSettings.Tests.ExtensionsTests
{
    public class RenderingParametersHelperTests
    {
        public static IEnumerable<object[]> GetItems()
        {
            // Arrange
            var data = new List<object[]>
            {
                new object[] { @"Position=/sitecore/content/testPosition", false },
                new object[] { @"Position=/sitecore/content/testPosition", true },
                new object[] { null, true }
            };

            return data;
        }

        [Theory]
        [MemberData(nameof(GetItems))]
        public void GetValue_RenderingExists_ReturnsString(string parametersAsQueryString, bool hasReferenceItem)
        {
            using (var db = new Db("master"))
            {
                // Arrange
                var dbDataSourceItem = new DbItem("testPosition", ID.NewID)
                {
                    new DbField("Value")
                };
                db.Add(dbDataSourceItem);

                // Inject expected item in Context
                using (RenderingContext.EnterContext(new Rendering()
                { Parameters = new RenderingParameters(parametersAsQueryString) }))
                {
                    // Act
                    var result = RenderingParametersHelper.GetValue("Position", hasReferenceItem);

                    // Assert
                    Assert.NotNull(result);
                }
            }
        }

        [Fact]
        public void GetValue_RenderingNull_ReturnsNull()
        {
            // Act
            var result = RenderingParametersHelper.GetValue("Position");

            // Assert
            Assert.Null(result);

        }
    }
}
