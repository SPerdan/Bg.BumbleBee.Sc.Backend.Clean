using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.ExternalWebAPI.Repositories;
using BG.Foundation.ExternalWebAPI.Tests.Helpers;
using System;
using System.Net;
using Xunit;


namespace BG.Foundation.ExternalWebAPI.Tests.RepositoriesTests
{
    public class ODataRepositoryTests : IDisposable
    {
        private ODataRepository _repository;
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                _repository?.Dispose();
            }
        }

        [Fact]
        public void Get_Return_ValueIfExists()
        {
            var configModel = ExternalWebApiHelper.CreateFakeConfig();
            var jtoken = ExternalWebApiHelper.CrateFakeJToken();
            var fakeHttpClient = ExternalWebApiHelper.SetFakeHttpClient(jtoken, false, configModel);
            _repository = new ODataRepository(fakeHttpClient, configModel);
            var entityId = "yyyyyyyy-yyyy-yyyy-yyyyyyyyyyyy";
            var requestUrl = ExternalWebApiHelper.BuildRequestUrl(entityId);

            var result = _repository.Get<ContactInformation>(requestUrl, null);
            Assert.NotNull(result);
            Assert.NotNull(result.Email);
        }

        [Fact]
        public void Get_Return_NullValueIfNotExists()
        {
            var configModel = ExternalWebApiHelper.CreateFakeConfig();
            var jtoken = ExternalWebApiHelper.CrateFakeJToken();
            var fakeHttpClient = ExternalWebApiHelper.SetFakeHttpClient(jtoken, false, configModel, HttpStatusCode.NotFound);
            _repository = new ODataRepository(fakeHttpClient, configModel);
            var entityId = "yyyyyyyy-yyyy-yyyy-yyyyyyyyyyyy";
            var requestUrl = ExternalWebApiHelper.BuildRequestUrl(entityId);

            var result = _repository.Get<ContactInformation>(requestUrl, null);
            Assert.Null(result);
        }
    }
}
