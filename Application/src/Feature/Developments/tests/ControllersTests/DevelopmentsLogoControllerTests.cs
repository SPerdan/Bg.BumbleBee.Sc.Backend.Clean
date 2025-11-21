using BG.Feature.Developments.Controllers;
using BG.Feature.Developments.Models;
using BG.Feature.Developments.Services;
using NSubstitute;
using Sitecore.Data;
using Sitecore.FakeDb;
using System;
using System.IO;
using System.Web;
using Xunit;

namespace BG.Feature.Developments.Tests.ControllersTests
{
    public class DevelopmentsLogoControllerTests : IDisposable
    {
        Db _db { get; set; }

        public DevelopmentsLogoControllerTests()
        {
            _db = new Db();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            // clean up code
            _db.Dispose();
        }

        [Fact]
        public void DevelopmentsLogo_Default_ResponseNotNull()
        {
            // Arrange
            var developmentId = ID.NewID.ToString();
            var queryString = "developmentId=" + developmentId;

            HttpContext.Current = new HttpContext(
                new HttpRequest("", "http://tempuri.org", queryString),
                new HttpResponse(new StringWriter())
            );

            // Substitutes
            var substituteDevelopmentsLogoService = Substitute.For<IDevelopmentLogoService>();
            substituteDevelopmentsLogoService.GetLogo(developmentId).Returns(new DevelopmentLogo());

            var developmentsLogoController = new DevelopmentLogoController(substituteDevelopmentsLogoService);

            // Act
            var result = developmentsLogoController.DevelopmentLogo();

            // Assert
            Assert.NotNull(result);
        }
    }
}
