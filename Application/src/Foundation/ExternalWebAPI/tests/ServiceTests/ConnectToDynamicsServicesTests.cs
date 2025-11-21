using BG.Foundation.ExternalWebAPI.Services;
using BG.Foundation.ExternalWebAPI.Tests.Helpers;
using Sitecore.FakeDb;
using System;
using Xunit;

namespace BG.Foundation.ExternalWebAPI.Tests.ServiceTests
{
    public class ConnectToDynamicsServicesTests : IDisposable
    {
        private ConnectToDynamicsServices _connectToDynamicsServices;
        private readonly Db _db;

        private const string LocalUrl = "http://dev.berkeley.local";
        private const string DefaultNoOfRetries = "1";

        public ConnectToDynamicsServicesTests()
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
        public void SendDataToDynamics_Default_ReturnsResultStatusTrue()
        {
            //arrange
            var data = ExternalWebApiHelper.CreateTestJson();
            var emailModel = ExternalWebApiHelper.GetEmailModel();

            var httpClient = ExternalWebApiHelper.SetFakeHttpClient(data, false, LocalUrl);

            //act
            _connectToDynamicsServices = new ConnectToDynamicsServices(httpClient);
            var result = _connectToDynamicsServices.SendDataToDynamics(data, emailModel);

            //assert
            Assert.True(result);
        }

        [Fact]
        public void SendDataToDynamics_Default_ReturnsResultStatusFalse()
        {
            //arrange
            var data = ExternalWebApiHelper.CreateTestJson();
            var emailModel = ExternalWebApiHelper.GetEmailModel();
            _db.Configuration.Settings[Constants.SaveToDynamics.DefaultNoOfRetries] = DefaultNoOfRetries;

            var httpClient = ExternalWebApiHelper.SetFakeHttpClient(data, true, LocalUrl);

            //act
            _connectToDynamicsServices = new ConnectToDynamicsServices(httpClient);

            var result = _connectToDynamicsServices.SendDataToDynamics(data, emailModel);

            //assert
            Assert.False(result);
        }
    }
}
