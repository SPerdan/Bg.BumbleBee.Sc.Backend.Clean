using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.OptionsAndChoices.PostModels;
using BG.Foundation.ExternalWebAPI.Repositories;
using BG.Foundation.ExternalWebAPI.Tests.Helpers;
using Sitecore.FakeDb;
using System;
using System.Collections.Generic;
using System.Net;
using Xunit;

namespace BG.Foundation.ExternalWebAPI.Tests.RepositoriesTests
{
    public class GenericApiRequestHandlerRepositoryTests : IDisposable
    {
        private readonly Db _db;
        private const string Path = "/apiPath";
        private readonly UserEmailAddress _userEmailAddress;

        public GenericApiRequestHandlerRepositoryTests()
        {
            _db = new Db();
            _db.Configuration.Settings["ApiSubscriptionKeyHeader"] = "Ocp-Apim-Subscription-Key";
            _db.Configuration.Settings["DynamicsSubscriptionKey"] = "123456789";
            _userEmailAddress = new UserEmailAddress { EmailAddress = "test@test.com" };
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposing || _db == null)
            {
                return;
            }
            _db.Dispose();
        }

        [Fact]
        public void Get_Default_ReturnsValue()
        {
            var configModel = ExternalWebApiHelper.CreateFakeConfig();

            var returnedData = ExternalWebApiHelper.UserPropertiesReturnedData();

            var fakeHttpClient = ExternalWebApiHelper.SetFakeHttpClient(returnedData, false, configModel);

            var requestParams = new Dictionary<string, string>
            {
                { Constants.AdminPlusRequestHeaders.UserEmail, "test@test.com" }
            };

            var genericApiRepository = new GenericApiRequestHandlerRepository(fakeHttpClient);
            var result = genericApiRepository.Get<List<UserProperty>>(Path, requestParams);

            Assert.NotNull(result);
            Assert.Single(result);
        }

        [Theory]
        [InlineData(HttpStatusCode.NotModified)]
        [InlineData(HttpStatusCode.NotFound)]
        public void Get_StatusCodeNotModified_ReturnsNull(HttpStatusCode statusCode)
        {
            var configModel = ExternalWebApiHelper.CreateFakeConfig();

            var returnedData = ExternalWebApiHelper.UserPropertiesReturnedData();
            var fakeHttpClient = ExternalWebApiHelper.SetFakeHttpClient(returnedData, false, configModel, statusCode);

            var requestParams = new Dictionary<string, string>
            {
                { Constants.AdminPlusRequestHeaders.UserEmail, "test@test.com" }
            };

            var genericApiRepository = new GenericApiRequestHandlerRepository(fakeHttpClient);
            var result = genericApiRepository.Get<List<UserProperty>>(Path, requestParams);

            Assert.Null(result);
        }

        [Fact]
        public void Post_Default_ReturnsValue()
        {
            var configModel = ExternalWebApiHelper.CreateFakeConfig();

            var returnedData = ExternalWebApiHelper.UserPropertiesReturnedData();

            var fakeHttpClient = ExternalWebApiHelper.SetFakeHttpClient(returnedData, false, configModel);

            var genericApiRepository = new GenericApiRequestHandlerRepository(fakeHttpClient);
            var result = genericApiRepository.Post<List<UserProperty>>(Path, _userEmailAddress);

            Assert.NotNull(result);
            Assert.Single(result);
        }

        [Theory]
        [InlineData(HttpStatusCode.NotModified)]
        [InlineData(HttpStatusCode.NotFound)]
        public void Post_StatusCodeNotModified_ReturnsNull(HttpStatusCode statusCode)
        {
            var configModel = ExternalWebApiHelper.CreateFakeConfig();

            var returnedData = ExternalWebApiHelper.UserPropertiesReturnedData();

            var fakeHttpClient = ExternalWebApiHelper.SetFakeHttpClient(returnedData, false, configModel, statusCode);

            var genericApiRepository = new GenericApiRequestHandlerRepository(fakeHttpClient);
            var result = genericApiRepository.Post<List<UserProperty>>(Path, _userEmailAddress);

            Assert.Null(result);
        }

        [Fact]
        public void PostToAdminPlus_Default_ReturnsValue()
        {
            var configModel = ExternalWebApiHelper.CreateFakeConfig();

            var returnedData = ExternalWebApiHelper.AdminPlusStatusReturnedData();

            var fakeHttpClient = ExternalWebApiHelper.SetFakeHttpClient(returnedData, false, configModel);

            var genericApiRepository = new GenericApiRequestHandlerRepository(fakeHttpClient);
            var body = ExternalWebApiHelper.AdminPlusOptionAndChoicePostedScheme();

            var result = genericApiRepository.PostToAdminPlus<AdminPlusSetScheme>(Path, body);

            Assert.NotNull(result);
            Assert.Equal(returnedData,result);
        }
    }
}
