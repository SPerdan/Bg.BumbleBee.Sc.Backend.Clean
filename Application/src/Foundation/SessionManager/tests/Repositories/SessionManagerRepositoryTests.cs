using BG.Foundation.SessionManager.Models;
using BG.Foundation.SessionManager.Repositories;
using BG.Foundation.SessionManager.Tests.Mocks;
using System;
using System.Web;
using Xunit;

namespace BG.Foundation.SessionManager.Tests.Repositories
{
    public class SessionManagerRepositoryTests : IDisposable
    {
        private readonly ISessionManagerRepository _operationStatusRepository;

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

        public SessionManagerRepositoryTests()
        {
            _operationStatusRepository = new SessionManagerRepository();
        }

        [Fact]
        public void GetSessionValues_SessionIsSet_ReturnValues()
        {
            MockHttpContext.MockHttpContextCurrent();
            var ops = new OperationStatus() { Status = "success", Message = "Success" };
            HttpContext.Current.Session[Constants.SessionKeys.OperationStatusKey] = ops;
            var result =
                _operationStatusRepository.GetSessionValues<OperationStatus>(Constants.SessionKeys.OperationStatusKey);

            Assert.NotNull(result);
            Assert.Equal("success", result.Status);
            Assert.Equal("Success", result.Message);
        }


        [Fact]
        public void GetSessionValues_SessionIsNotSet_ReturnNull()
        {
            MockHttpContext.MockHttpContextCurrent();
            var result =
                _operationStatusRepository.GetSessionValues<OperationStatus>(Constants.SessionKeys.OperationStatusKey);

            Assert.Null(result);
        }

        [Fact]
        public void RemoveSessionValue_SessionIsSet_ReturnNull()
        {
            MockHttpContext.MockHttpContextCurrent();
            var ops = new OperationStatus() { Status = "success", Message = "Success" };
            HttpContext.Current.Session[Constants.SessionKeys.OperationStatusKey] = ops;
            _operationStatusRepository.RemoveSessionValue(Constants.SessionKeys.OperationStatusKey);
            var op = (OperationStatus)HttpContext.Current.Session[Constants.SessionKeys.OperationStatusKey];
            Assert.Null(op);
        }

        [Fact]
        public void RemoveSessionValue_SessionIsNotSet_ReturnNull()
        {
            MockHttpContext.MockHttpContextCurrent();
            _operationStatusRepository.RemoveSessionValue(Constants.SessionKeys.OperationStatusKey);
            var op = (OperationStatus)HttpContext.Current.Session[Constants.SessionKeys.OperationStatusKey];
            Assert.Null(op);
        }

        [Fact]
        public void SetSessionObject_Default_NoValue()
        {
            MockHttpContext.MockHttpContextCurrent();

            var model = new OperationStatus
            {
                Message = "Your operation was successful",
                Status = Constants.StatusMessages.Success
            };

            _operationStatusRepository.SetSessionObject(ref model, Constants.SessionKeys.OperationStatusKey);

            var sessionValue = (OperationStatus)HttpContext.Current.Session[Constants.SessionKeys.OperationStatusKey];

            //Assert
            Assert.NotNull(sessionValue);
            Assert.Equal(Constants.StatusMessages.Success, sessionValue.Status);
        }

        [Fact]
        public void SetSessionObject_ExistingSessionKey_NoValue()
        {
            MockHttpContext.MockHttpContextCurrent();

            var existingModel = new OperationStatus
            {
                Message = "Your operation was successful",
                Status = Constants.StatusMessages.Success
            };

            HttpContext.Current.Session[Constants.SessionKeys.OperationStatusKey] = existingModel;

            var model = new OperationStatus
            {
                Message = "Your operation was not successful",
                Status = Constants.StatusMessages.Failure
            };

            _operationStatusRepository.SetSessionObject(ref model, Constants.SessionKeys.OperationStatusKey);

            var sessionValue = (OperationStatus)HttpContext.Current.Session[Constants.SessionKeys.OperationStatusKey];

            //Assert
            Assert.NotNull(sessionValue);
            Assert.Equal(Constants.StatusMessages.Failure, sessionValue.Status);
        }
    }
}
