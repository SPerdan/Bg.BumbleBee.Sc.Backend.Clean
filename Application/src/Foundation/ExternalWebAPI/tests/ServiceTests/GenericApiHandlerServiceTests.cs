using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.ExternalWebAPI.Repositories;
using BG.Foundation.ExternalWebAPI.Services;
using BG.Foundation.ExternalWebAPI.Tests.Helpers;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.FakeDb;
using System;
using System.Collections.Generic;
using System.Reflection;
using Xunit;

namespace BG.Foundation.ExternalWebAPI.Tests.ServiceTests
{
    public class GenericApiHandlerServiceTests : IDisposable
    {
        private readonly Db _db;
        private const string Path = "/apiPath";
        private readonly UserEmailAddress _userEmailAddress;
        private readonly IGenericApiRequestHandlerRepository _substituteGenericApiRequestHandlerRepository;

        public GenericApiHandlerServiceTests()
        {
            _db = new Db();
            _db.Configuration.Settings["DynamicsBaseUrl"] = "https://unittests.local";

            _userEmailAddress = new UserEmailAddress { EmailAddress = "test@test.com" };
            _substituteGenericApiRequestHandlerRepository = Substitute.For<IGenericApiRequestHandlerRepository>();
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
            var requestParams = new Dictionary<string, string>
            {
                { Constants.AdminPlusRequestHeaders.UserEmail, "test@test.com" }
            };

            var returnedData = ExternalWebApiHelper.GetUserProperties();
            _substituteGenericApiRequestHandlerRepository.Get<List<UserProperty>>(Path, requestParams)
                .ReturnsForAnyArgs(returnedData);

            var genericService = GetService(_substituteGenericApiRequestHandlerRepository);
            if (genericService == null)
            {
                return;
            }

            var result = genericService.Get<List<UserProperty>>(Path, requestParams);

            Assert.NotNull(result);
            Assert.Single(result);
        }

        [Fact]
        public void Get_ThrowsException_ReturnsValue()
        {
            var requestParams = new Dictionary<string, string>
            {
                { Constants.AdminPlusRequestHeaders.UserEmail, "test@test.com" }
            };

            _substituteGenericApiRequestHandlerRepository.Get<List<UserProperty>>(Path, requestParams)
                .Throws(new Exception());

            var genericService = GetService(_substituteGenericApiRequestHandlerRepository);
            if (genericService == null)
            {
                return;
            }

            var result = genericService.Get<List<UserProperty>>(Path, requestParams);

            Assert.Null(result);
        }

        [Fact]
        public void Post_Default_ReturnsValue()
        {
            var returnedData = ExternalWebApiHelper.GetUserProperties();
            _substituteGenericApiRequestHandlerRepository.Post<List<UserProperty>>(Path, _userEmailAddress)
                .ReturnsForAnyArgs(returnedData);

            var genericService = GetService(_substituteGenericApiRequestHandlerRepository);
            if (genericService == null)
            {
                return;
            }

            var result = genericService.Post<List<UserProperty>>(Path, _userEmailAddress);

            Assert.NotNull(result);
            Assert.Single(result);
        }

        [Fact]
        public void Post_ThrowsException_ReturnsValue()
        {
            _substituteGenericApiRequestHandlerRepository.Post<List<UserProperty>>(Path, _userEmailAddress)
                .Throws(new Exception());

            var genericService = GetService(_substituteGenericApiRequestHandlerRepository);
            if (genericService == null)
            {
                return;
            }

            var result = genericService.Post<List<UserProperty>>(Path, _userEmailAddress);

            Assert.Null(result);
        }

        private static GenericApiHandlerService GetService(IGenericApiRequestHandlerRepository genericApiRequestHandlerRepository)
        {
            return (GenericApiHandlerService)typeof(GenericApiHandlerService)
                .GetConstructor(
                    BindingFlags.NonPublic | BindingFlags.CreateInstance | BindingFlags.Instance,
                    null,
                    new[] { typeof(IGenericApiRequestHandlerRepository) },
                    null
                )
                ?.Invoke(new object[] { genericApiRequestHandlerRepository });
        }
    }
}
