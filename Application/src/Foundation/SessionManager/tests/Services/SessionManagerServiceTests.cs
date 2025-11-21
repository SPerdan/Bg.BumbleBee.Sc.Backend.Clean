using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.SessionManager.Models;
using BG.Foundation.SessionManager.Repositories;
using BG.Foundation.SessionManager.Services;
using BG.Foundation.SessionManager.Tests.Mocks;
using NSubstitute;
using System;
using System.Web;
using Xunit;

namespace BG.Foundation.SessionManager.Tests.Services
{
    public class SessionManagerServiceTests : IDisposable
    {
        private readonly ISessionManagerService _sessionManagerService;
        private readonly IDictionaryExtensions _dictionaryExtensions;
        private readonly ISessionManagerRepository _sessionManagerRepository;

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                HttpContext.Current = null;
            }
        }

        public SessionManagerServiceTests()
        {
            _sessionManagerRepository = Substitute.For<ISessionManagerRepository>();
            _dictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            _sessionManagerService = new SessionManagerService(_sessionManagerRepository, _dictionaryExtensions);
        }

        [Fact]
        public void GetSessionValue_SessionIsSet_SessionNotReset_ReturnValue()
        {
            //arrange
            MockHttpContext.MockHttpContextCurrent();
            var ops = new OperationStatus { Status = "success", Message = "Success" };
            HttpContext.Current.Session[Constants.SessionKeys.OperationStatusKey] = ops;

            _sessionManagerRepository.GetSessionValues<OperationStatus>(Constants.SessionKeys.OperationStatusKey).Returns(ops);

            //act
            var result =
                _sessionManagerService.GetSessionValue<OperationStatus>(Constants.SessionKeys.OperationStatusKey);

            //assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetSessionValue_SessionIsSet_SessionReset_ReturnValue()
        {
            //arrange
            MockHttpContext.MockHttpContextCurrent();
            var ops = new OperationStatus { Status = "success", Message = "Success" };
            HttpContext.Current.Session[Constants.SessionKeys.OperationStatusKey] = ops;

            _sessionManagerRepository.GetSessionValues<OperationStatus>(Constants.SessionKeys.OperationStatusKey).Returns(ops);

            //act
            var result =
                _sessionManagerService.GetSessionValue<OperationStatus>(Constants.SessionKeys.OperationStatusKey, true);

            //assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetSessionValue_SessionNotSet_SessionReset_ReturnNull()
        {
            //arrange
            MockHttpContext.MockHttpContextCurrent();

            //act
            var result =
                _sessionManagerService.GetSessionValue<OperationStatus>(Constants.SessionKeys.OperationStatusKey,
                    true);

            //assert
            Assert.Null(result);
        }

        [Fact]
        public void GetSessionValue_SessionNotSet_SessionNotReset_ReturnNull()
        {
            //arrange
            MockHttpContext.MockHttpContextCurrent();

            //act
            var result =
                _sessionManagerService.GetSessionValue<OperationStatus>(Constants.SessionKeys.OperationStatusKey);

            //assert
            Assert.Null(result);
        }

        [Fact]
        public void GetPositiveMessage_Default_ReturnsValue()
        {
            //arrange
            const string positiveMessage = "operation successful";

            _dictionaryExtensions
                .Dictionary(Constants.FeedbackMessages.PositiveFeedback, Arg.Any<string>())
                .Returns(positiveMessage);

            //act
            var result = _sessionManagerService.GetPositiveMessage();

            //assert
            Assert.Equal(positiveMessage, result);
        }

        [Fact]
        public void GetNegativeMessage_Default_ReturnsValue()
        {
            //arrange
            const string negativeMessage = "operation failed";

            _dictionaryExtensions
                .Dictionary(Constants.FeedbackMessages.NegativeFeedback, Arg.Any<string>())
                .Returns(negativeMessage);

            //act
            var result = _sessionManagerService.GetNegativeMessage();

            //assert
            Assert.Equal(negativeMessage, result);
        }

        [Fact]
        public void SetSessionValue_Default_NoValue()
        {
            MockHttpContext.MockHttpContextCurrent();
            var model = new OperationStatus
            {
                Message = "Your operation was successful",
                Status = Constants.StatusMessages.Success
            };

            _sessionManagerRepository.WhenForAnyArgs(x => x.SetSessionObject(ref model, Constants.SessionKeys.OperationStatusKey))
                .Do(x => HttpContext.Current.Session.Add(Constants.SessionKeys.OperationStatusKey, model));

            _sessionManagerService.SetSessionValue(ref model, Constants.SessionKeys.OperationStatusKey);

            var sessionValue = (OperationStatus)HttpContext.Current.Session[Constants.SessionKeys.OperationStatusKey];

            //Assert
            Assert.NotNull(sessionValue);
            Assert.Equal(Constants.StatusMessages.Success, sessionValue.Status);
        }

        [Fact]
        public void SetFeedbackMessageSession_IsPositive_NoValue()
        {
            //Arrange
            MockHttpContext.MockHttpContextCurrent();

            var model = new OperationStatus
            {
                Message = "Your operation was successful",
                Status = Constants.StatusMessages.Success
            };

            _sessionManagerRepository.WhenForAnyArgs(x => x.SetSessionObject(ref model, Constants.SessionKeys.OperationStatusKey))
                .Do(x => HttpContext.Current.Session.Add(Constants.SessionKeys.OperationStatusKey, model));


            //Act
            _sessionManagerService.SetFeedbackMessageSession();

            var sessionValue = (OperationStatus)HttpContext.Current.Session[Constants.SessionKeys.OperationStatusKey];

            //Assert
            Assert.NotNull(sessionValue);
            Assert.Equal(Constants.StatusMessages.Success, sessionValue.Status);
        }

        [Fact]
        public void SetFeedbackMessageSession_IsNotPositive_NoValue()
        {
            //Arrange
            MockHttpContext.MockHttpContextCurrent();

            var model = new OperationStatus
            {
                Message = "Your operation was not successful",
                Status = Constants.StatusMessages.Failure
            };

            _dictionaryExtensions
                .Dictionary(Constants.FeedbackMessages.NegativeFeedback, Arg.Any<string>())
                .Returns(model.Message);

            _sessionManagerRepository.WhenForAnyArgs(x => x.SetSessionObject(ref model, Constants.SessionKeys.OperationStatusKey))
                .Do(x => HttpContext.Current.Session.Add(Constants.SessionKeys.OperationStatusKey, model));

            //Act
            _sessionManagerService.SetFeedbackMessageSession(false);

            var sessionValue = (OperationStatus)HttpContext.Current.Session[Constants.SessionKeys.OperationStatusKey];

            //Assert
            Assert.NotNull(sessionValue);
            Assert.Equal(Constants.StatusMessages.Failure, sessionValue.Status);
        }
    }
}
