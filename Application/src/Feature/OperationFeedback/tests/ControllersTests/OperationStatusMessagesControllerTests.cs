using BG.Feature.OperationFeedback.Controllers;
using BG.Foundation.SessionManager.Models;
using BG.Foundation.SessionManager.Services;
using NSubstitute;
using System.IO;
using System.Reflection;
using System.Web;
using System.Web.SessionState;
using Xunit;

namespace BG.Feature.OperationFeedback.Tests.ControllersTests
{
    public class OperationStatusMessagesControllerTests
    {
        private readonly ISessionManagerService _substituteSessionManagerService;

        public OperationStatusMessagesControllerTests()
        {
            _substituteSessionManagerService = Substitute.For<ISessionManagerService>();
        }

        [Fact]
        public void GetOperationStatus_Default_ReturnsNotNull()
        {
            //arrange
            SetFakeHttpContext();

            var operationStatusMessagesController = new OperationStatusMessagesController(_substituteSessionManagerService);

            var model = new OperationStatus
            {
                Message = "Your operation was successful",
                Status = Foundation.SessionManager.Constants.StatusMessages.Success
            };

            _substituteSessionManagerService.GetSessionValue<OperationStatus>(Foundation.SessionManager.Constants.SessionKeys.OperationStatusKey).ReturnsForAnyArgs(model);

            //act
            var result = operationStatusMessagesController.GetOperationStatus();

            //assert
            Assert.NotNull(result);
            Assert.Equal(Foundation.SessionManager.Constants.StatusMessages.Success, ((OperationStatus)((System.Web.Mvc.ViewResultBase)result).Model).Status);
        }

        private static void SetFakeHttpContext()
        {
            var httpRequest = new HttpRequest("", "http://localhost/", "");
            var httpResponse = new HttpResponse(new StringWriter());

            var fakeContext = new HttpContext(httpRequest, httpResponse);
            var sessionContainer =
                new HttpSessionStateContainer("id",
                    new SessionStateItemCollection(),
                    new HttpStaticObjectsCollection(),
                    10,
                    true,
                    HttpCookieMode.AutoDetect,
                    SessionStateMode.InProc,
                    false);
            fakeContext.Items["AspSession"] =
                typeof(HttpSessionState)
                    .GetConstructor(
                        BindingFlags.NonPublic | BindingFlags.Instance,
                        null,
                        CallingConventions.Standard,
                        new[] { typeof(HttpSessionStateContainer) },
                        null)
                    ?.Invoke(new object[] { sessionContainer });

            HttpContext.Current = fakeContext;
        }
    }
}
