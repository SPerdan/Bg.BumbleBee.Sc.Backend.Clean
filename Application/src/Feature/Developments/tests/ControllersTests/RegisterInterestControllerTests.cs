using BG.Feature.Developments.Controllers;
using BG.Feature.Developments.Models;
using BG.Feature.Developments.Services;
using NSubstitute;
using System.IO;
using System.Web;
using Xunit;

namespace BG.Feature.Developments.Tests.ControllersTests
{
    public class RegisterInterestControllerTests
    {
        [Fact]
        public void RegisterInterestForm_Default_ReturnsNotNullResponse()
        {
            // Arrange
            var substituteRegisterInterestService = Substitute.For<IRegisterInterestService>();
            substituteRegisterInterestService.GetRegisterInterestForm(Arg.Any<string>(), Arg.Any<string>())
                .Returns(new RegisterInterest());

            HttpContext.Current = new HttpContext(
                new HttpRequest("", "http://tempuri.org", ""),
                new HttpResponse(new StringWriter())
            );

            var registerInterestController = new RegisterInterestController(substituteRegisterInterestService);

            // Act
            var result = registerInterestController.RegisterInterestForm();

            // Assert
            Assert.NotNull(result);
        }
    }
}
