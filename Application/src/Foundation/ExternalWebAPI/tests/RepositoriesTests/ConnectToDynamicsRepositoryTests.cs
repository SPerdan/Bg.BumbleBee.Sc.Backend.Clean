using BG.Foundation.ExternalWebAPI.Repositories;
using BG.Foundation.ExternalWebAPI.Tests.Helpers;
using Sitecore.FakeDb;
using System;
using System.Net.Http;
using System.Text;
using Xunit;

namespace BG.Foundation.ExternalWebAPI.Tests.RepositoriesTests
{
    public class ConnectToDynamicsRepositoryTests : IDisposable
    {
        private ConnectToDynamicsRepository _connectToDynamicsRepository;
        private readonly Db _db;

        private const string LocalUrl = "http://dev.berkeley.local";
        private const string DefaultNoOfRetries = "1";

        public ConnectToDynamicsRepositoryTests()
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
            if (disposing && _db != null)
            {
                _db.Dispose();
            }
        }

        [Fact]
        public void PostRetry_Default_ReturnsSuccess()
        {
            //arrange
            var data = ExternalWebApiHelper.CreateTestJson();

            var fakeHttpClient = ExternalWebApiHelper.SetFakeHttpClient(data, false, LocalUrl);

            //act
            _connectToDynamicsRepository = new ConnectToDynamicsRepository(fakeHttpClient);
            var result = _connectToDynamicsRepository.PostRetry(new StringContent(data, Encoding.UTF8,
                Constants.DynamicsOData.GeneralSetting.ApplicationJson));

            //assert
            Assert.NotNull(data);
            Assert.NotNull(result.Result);
            Assert.Equal(Polly.OutcomeType.Successful, result.Outcome);
        }

        [Fact]
        public void PostRetry_Default_ReturnsFailure()
        {
            //arrange
            var data = ExternalWebApiHelper.CreateTestJson();

            var fakeHttpClient = ExternalWebApiHelper.SetFakeHttpClient(data, true, LocalUrl);

            _db.Configuration.Settings[Constants.SaveToDynamics.DefaultNoOfRetries] = DefaultNoOfRetries;

            //act
            _connectToDynamicsRepository = new ConnectToDynamicsRepository(fakeHttpClient);
            var result = _connectToDynamicsRepository.PostRetry(new StringContent(data, Encoding.UTF8,
                Constants.DynamicsOData.GeneralSetting.ApplicationJson));

            //assert
            Assert.NotNull(data);
            Assert.Null(result.Result);
            Assert.NotNull(result.FinalException);
            Assert.Equal(Polly.OutcomeType.Failure, result.Outcome);
        }
    }
}
