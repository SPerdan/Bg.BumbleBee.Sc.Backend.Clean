using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.ExternalWebAPI.Repositories;
using BG.Foundation.ExternalWebAPI.Services;
using BG.Foundation.ExternalWebAPI.Tests.Helpers;
using BG.Foundation.SessionManager.Services;
using NSubstitute;
using System;
using System.Net;
using Xunit;

namespace BG.Foundation.ExternalWebAPI.Tests.ServiceTests
{
    public class ODataServicesTests : IDisposable
    {
        private ODataRepository _repository;
        private ODataServices<ContactInformation> _service;
        public ODataServicesTests()
        {
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                _service?.Dispose();
                _repository?.Dispose();
            }
        }

        [Fact]
        public void Get_Return_ValueIfExists()
        {
            var configModel = ExternalWebApiHelper.CreateFakeConfig();
            var jToken = ExternalWebApiHelper.CrateFakeJToken();
            var fakeHttpClient = ExternalWebApiHelper.SetFakeHttpClient(jToken, false, configModel);
            _repository = new ODataRepository(fakeHttpClient, configModel);
            var entityId = "yyyyyyyy-yyyy-yyyy-yyyyyyyyyyyy";
            var operationStatus = Substitute.For<ISessionManagerService>();
            _service = new ODataServices<ContactInformation>(_repository, operationStatus);
            var result = _service.Load(entityId);
            Assert.NotNull(result);
            Assert.NotNull(result.Email);
        }
        [Fact]
        public void Get_Return_NullValueIfNotExists()
        {
            var configModel = ExternalWebApiHelper.CreateFakeConfig();
            var jToken = ExternalWebApiHelper.CrateFakeJToken();
            var fakeHttpClient = ExternalWebApiHelper.SetFakeHttpClient(jToken, false, configModel, HttpStatusCode.NotFound);
            _repository = new ODataRepository(fakeHttpClient, configModel);
            var entityId = "yyyyyyyy-yyyy-yyyy-yyyyyyyyyyyy";
            var operationStatus = Substitute.For<ISessionManagerService>();
            _service = new ODataServices<ContactInformation>(_repository, operationStatus);
            var result = _service.Load(entityId);
            Assert.Null(result);
        }
    }
}
