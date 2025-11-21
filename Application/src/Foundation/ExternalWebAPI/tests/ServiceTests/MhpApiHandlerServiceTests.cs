using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.OptionsAndChoices.PostModels;
using BG.Foundation.ExternalWebAPI.Repositories;
using BG.Foundation.ExternalWebAPI.Services;
using BG.Foundation.ExternalWebAPI.Tests.Helpers;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.FakeDb;
using System;
using System.Reflection;
using Xunit;

namespace BG.Foundation.ExternalWebAPI.Tests.ServiceTests
{
    public class MhpApiHandlerServiceTests : IDisposable
    {
        private readonly Db _db;
        private const string Path = "/apiPath";
        private readonly IGenericApiRequestHandlerRepository _substituteGenericApiRequestHandlerRepository;

        public MhpApiHandlerServiceTests()
        {
            _db = new Db();
            _db.Configuration.Settings["MhpBaseUrl"] = "https://unittests.local";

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
            var returnedData = ExternalWebApiHelper.MockedAdminPlusProperty("");
            _substituteGenericApiRequestHandlerRepository.Get<AdminPlusProperty>(Path, null)
                .ReturnsForAnyArgs(returnedData);

            var genericService = GetService(_substituteGenericApiRequestHandlerRepository);
            if (genericService == null)
            {
                return;
            }

            var result = genericService.Get<AdminPlusProperty>(Path, null);

            Assert.NotNull(result);
        }

        [Fact]
        public void Get_ThrowsException_ReturnsNull()
        {
            _substituteGenericApiRequestHandlerRepository.Get<AdminPlusProperty>(Path, null)
                .Throws(new Exception());

            var genericService = GetService(_substituteGenericApiRequestHandlerRepository);
            if (genericService == null)
            {
                return;
            }

            var result = genericService.Get<AdminPlusProperty>(Path, null);

            Assert.Null(result);
        }

        [Fact]
        public void PostToAdminPlus_Default_ReturnsValue()
        {
            var returnedData = ExternalWebApiHelper.AdminPlusStatusReturnedData();

            _substituteGenericApiRequestHandlerRepository.PostToAdminPlus<AdminPlusStatus>(Path, null)
                .ReturnsForAnyArgs(returnedData);

            var genericService = GetService(_substituteGenericApiRequestHandlerRepository);
            if (genericService == null)
            {
                return;
            }

            var result = genericService.PostToAdminPlus<AdminPlusStatus>(Path, null);

            Assert.NotNull(result);
        }

        [Fact]
        public void PostToAdminPlus_ThrowsException_ReturnsNull()
        {
            _substituteGenericApiRequestHandlerRepository.PostToAdminPlus<AdminPlusStatus>(Path, null)
                .Throws(new Exception());

            var genericService = GetService(_substituteGenericApiRequestHandlerRepository);
            if (genericService == null)
            {
                return;
            }

            var result = genericService.PostToAdminPlus<AdminPlusStatus>(Path, null);

            Assert.Null(result);
        }

        private static MhpApiHandlerService GetService(IGenericApiRequestHandlerRepository genericApiRequestHandlerRepository)
        {
            return (MhpApiHandlerService)typeof(MhpApiHandlerService)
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
