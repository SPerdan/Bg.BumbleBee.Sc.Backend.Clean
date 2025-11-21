using BG.Feature.MyHomePlus.Controllers;
using BG.Feature.MyHomePlus.Models.Properties;
using BG.Feature.MyHomePlus.Services;
using BG.Feature.MyHomePlus.Tests.Helpers;
using BG.Foundation.AzureSearch.Models.PropertiesSearch;
using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.JsonResults.Models;
using BG.Foundation.JsonResults.Models.TableConfigurations;
using BG.Foundation.SessionManager.Services;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using Xunit;

namespace BG.Feature.MyHomePlus.Tests.ControllersTests
{
    public class MhpPropertiesSearchControllerTests  : IDisposable
    {
        private readonly Db _db;
        private readonly IMhpPropertiesService _substitutePropertiesService;
        private readonly ISessionManagerService _substituteSessionManagerService;

        private const string Failure = "failure";
        private const string Success = "success";

        public MhpPropertiesSearchControllerTests()
        {
            _db = new Db();
            _substitutePropertiesService = Substitute.For<IMhpPropertiesService>();
            _substituteSessionManagerService = Substitute.For<ISessionManagerService>();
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
                _db?.Dispose();
            }
        }

        [Fact]
        public void Properties_Default_ReturnsValue()
        {
            var developmentId = ID.NewID;

            var contactInformation = MhpHelper.SetModel();
            _substitutePropertiesService.GetPropertiesTableData(developmentId, 3, new PropertiesQuery(), new List<UserProperty>())
                .ReturnsForAnyArgs(new TableData<PropertyData>());
            _substituteSessionManagerService.GetSessionValue<ContactInformation>(
                    Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey)
                .ReturnsForAnyArgs(contactInformation);

            var propertiesSearchController = new MhpPropertiesSearchController(_substitutePropertiesService, _substituteSessionManagerService);
            var result = propertiesSearchController.Properties(3, developmentId.ToString());

            Assert.NotNull(result);
            Assert.Equal(Success, ((JsonResponseModel<ITableData<PropertyData>>)result.Data).Status);
        }

        [Fact]
        public void Properties_IncorrectDevId_ReturnsNull()
        {
            var propertiesSearchController =
                new MhpPropertiesSearchController(_substitutePropertiesService, _substituteSessionManagerService);
            var siteContext = MhpHelper.SetFakeContext();
            MhpHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = propertiesSearchController.Properties(3, "incorrect id");

                Assert.NotNull(result);
                Assert.Equal(Failure, ((JsonResponseModel<object>) result.Data).Status);
            }
        }

        [Fact]
        public void Properties_ThrowsException_ReturnsFailure()
        {
            var developmentId = ID.NewID;
            var contactInformation = MhpHelper.SetModel();
            _substituteSessionManagerService.GetSessionValue<ContactInformation>(
                    Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey)
                .ReturnsForAnyArgs(contactInformation);
            _substitutePropertiesService
                .GetPropertiesTableData(developmentId, 3, new PropertiesQuery(), new List<UserProperty>())
                .ThrowsForAnyArgs(new Exception());

            var propertiesSearchController =
                new MhpPropertiesSearchController(_substitutePropertiesService, _substituteSessionManagerService);
            var siteContext = MhpHelper.SetFakeContext();
            MhpHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = propertiesSearchController.Properties(3, developmentId.ToString());

                Assert.NotNull(result);
                Assert.Equal(Failure, ((JsonResponseModel<object>) result.Data).Status);
            }
        }

        [Fact]
        public void Properties_NoProperties_ReturnsFailure()
        {
            var developmentId = ID.NewID;
            _substituteSessionManagerService.GetSessionValue<ContactInformation>(
                    Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey)
                .ReturnsForAnyArgs(new ContactInformation());
            _substitutePropertiesService
                .GetPropertiesTableData(developmentId, 3, new PropertiesQuery(), new List<UserProperty>())
                .ThrowsForAnyArgs(new Exception());

            var propertiesSearchController =
                new MhpPropertiesSearchController(_substitutePropertiesService, _substituteSessionManagerService);
            var siteContext = MhpHelper.SetFakeContext();
            MhpHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = propertiesSearchController.Properties(3, developmentId.ToString());

                Assert.NotNull(result);
                Assert.Equal(Failure, ((JsonResponseModel<object>) result.Data).Status);
            }
        }
    }
}
