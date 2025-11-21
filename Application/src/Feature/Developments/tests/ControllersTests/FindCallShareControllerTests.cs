using BG.Feature.Developments.Controllers;
using BG.Feature.Developments.Models;
using BG.Feature.Developments.Services;
using NSubstitute;
using Sitecore.Data;
using System.IO;
using System.Web;
using Xunit;

namespace BG.Feature.Developments.Tests.ControllersTests
{
    public class FindCallShareControllerTests
    {
        [Fact]
        public void FindCallShare_Default_ReturnsResult()
        {
            // Arrange
            var developmentId = ID.NewID.ToString();
            var queryString = "developmentId=" + developmentId;

            HttpContext.Current = new HttpContext(
                new HttpRequest("", "http://tempuri.org", queryString),
                new HttpResponse(new StringWriter())
            );

            var substituteFindCallShareService = Substitute.For<IFindCallShareService>();
            substituteFindCallShareService.PopulateFindCallShare(developmentId).Returns(new FindCallShare());

            var findCallShareController = new FindCallShareController(substituteFindCallShareService);

            // Act
            var result = findCallShareController.FindCallShare();

            // Assert
            Assert.NotNull(result);
        }
    }
}
