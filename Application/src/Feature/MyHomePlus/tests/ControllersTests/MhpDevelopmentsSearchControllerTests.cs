using BG.Feature.MyHomePlus.Controllers;
using BG.Feature.MyHomePlus.Models.Developments;
using BG.Feature.MyHomePlus.Models.DevelopmentsSearch;
using BG.Feature.MyHomePlus.Services;
using BG.Feature.MyHomePlus.Tests.Helpers;
using BG.Foundation.AzureSearch.Models.PropertiesSearch;
using BG.Foundation.AzureSearch.Services.Mhp;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.JsonResults.Models;
using BG.Foundation.SessionManager.Services;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BG.Feature.MyHomePlus.Tests.ControllersTests
{
    public class MhpDevelopmentsSearchControllerTests : IDisposable
    {
        private readonly Db _db;
        private readonly ISessionManagerService _substituteSessionManagerService;
        private readonly IMhpDevelopmentsService _substituteDevelopmentsService;
        private readonly IMhpPropertiesSearchService _substituteMhpPropertiesSearchService;
        private readonly MhpDevelopmentsSearchController _mhpDevelopmentsSearchController;
        private readonly IMhpDevelopmentsSearchService _substituteDevelopmentsSearchService;

        private const string Failure = "failure";
        private const string Success = "success";

        public MhpDevelopmentsSearchControllerTests()
        {
            _db = new Db();
            _substituteDevelopmentsSearchService = Substitute.For<IMhpDevelopmentsSearchService>();
            var substituteDictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            _substituteDevelopmentsService = Substitute.For<IMhpDevelopmentsService>();
            _substituteSessionManagerService = Substitute.For<ISessionManagerService>();
            _substituteMhpPropertiesSearchService = Substitute.For<IMhpPropertiesSearchService>();

            _mhpDevelopmentsSearchController = new MhpDevelopmentsSearchController(_substituteDevelopmentsSearchService, _substituteDevelopmentsService, _substituteSessionManagerService, substituteDictionaryExtensions, _substituteMhpPropertiesSearchService);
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
        public void Developments_Default_ReturnsValue()
        {
            var contactInformation = MhpHelper.SetModel();
            ID.TryParse(contactInformation?.UserProperties?.FirstOrDefault()?.DevelopmentId, out var devId);
            var developmentsResults = new DevelopmentsSearchResultItem
            {
                DevelopmentId = ID.NewID,
                DynamicsDevelopmentId = devId.ToShortID().ToString()
            };
            _substituteSessionManagerService.GetSessionValue<ContactInformation>(
                Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey).ReturnsForAnyArgs(contactInformation);
            _substituteDevelopmentsSearchService.SearchDevelopments(new DevelopmentsSearchQuery())
                .ReturnsForAnyArgs(new List<DevelopmentsSearchResultItem> { developmentsResults });

            _substituteMhpPropertiesSearchService.SearchDevelopmentProperties(new PropertiesQuery(), out Arg.Any<int>())
                .ReturnsForAnyArgs(x =>
                {
                    x[1] = 1;
                    return new List<PropertySearchResultItem>();
                });

            var result = _mhpDevelopmentsSearchController.Developments();

            Assert.NotNull(result);
            Assert.Equal(Success, ((JsonResponseModel<DevelopmentsResults>)result.Data).Status);
        }

        [Fact]
        public void Developments_NoValidDevelopmentId_ReturnsValue()
        {
            var contactInformation = MhpHelper.SetModel(true);

            _substituteSessionManagerService.GetSessionValue<ContactInformation>(
                Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey).ReturnsForAnyArgs(contactInformation);

            var result = _mhpDevelopmentsSearchController.Developments();

            Assert.NotNull(result);
            Assert.Equal(Success, ((JsonResponseModel<DevelopmentsResults>)result.Data).Status);
        }

        [Fact]
        public void Developments_NoDevelopmentsFromSearch_ReturnsValue()
        {
            var contactInformation = MhpHelper.SetModel();

            _substituteSessionManagerService.GetSessionValue<ContactInformation>(
                Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey).ReturnsForAnyArgs(contactInformation);

            var result = _mhpDevelopmentsSearchController.Developments();

            Assert.NotNull(result);
            Assert.Equal(Success, ((JsonResponseModel<DevelopmentsResults>)result.Data).Status);
        }

        [Fact]
        public void Developments_NoValidDevelopmentIdFromSearch_ReturnsValue()
        {
            var contactInformation = MhpHelper.SetModel();

            var developmentsResults = new DevelopmentsSearchResultItem
            {
                DevelopmentId = ID.NewID,
                DynamicsDevelopmentId = "wrongId"
            };
            _substituteSessionManagerService.GetSessionValue<ContactInformation>(
                Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey).ReturnsForAnyArgs(contactInformation);
            _substituteDevelopmentsSearchService.SearchDevelopments(new DevelopmentsSearchQuery())
                .ReturnsForAnyArgs(new List<DevelopmentsSearchResultItem> { developmentsResults });

            _substituteMhpPropertiesSearchService.SearchDevelopmentProperties(new PropertiesQuery(), out Arg.Any<int>())
                .ReturnsForAnyArgs(x =>
                {
                    x[1] = 1;
                    return new List<PropertySearchResultItem>();
                });

            var result = _mhpDevelopmentsSearchController.Developments();

            Assert.NotNull(result);
            Assert.Equal(Success, ((JsonResponseModel<DevelopmentsResults>)result.Data).Status);
        }

        [Fact]
        public void Developments_NoUserProperties_NoValue()
        {
            _substituteSessionManagerService.GetSessionValue<ContactInformation>(
                Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey).ReturnsForAnyArgs(new ContactInformation());

            var siteContext = MhpHelper.SetFakeContext();
            MhpHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _mhpDevelopmentsSearchController.Developments();

                Assert.NotNull(result);
                Assert.Equal(Failure, ((JsonResponseModel<object>)result.Data).Status);
            }
        }

        [Fact]
        public void Developments_ThrowsException_NoValue()
        {
            _substituteSessionManagerService.GetSessionValue<ContactInformation>(
                Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey).ThrowsForAnyArgs(new Exception());

            var siteContext = MhpHelper.SetFakeContext();
            MhpHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _mhpDevelopmentsSearchController.Developments();

                Assert.NotNull(result);
                Assert.Equal(Failure, ((JsonResponseModel<object>)result.Data).Status);
            }
        }

        [Fact]
        public void Development_Default_ReturnsValue()
        {
            _substituteDevelopmentsService.GetDevelopmentById(string.Empty).ReturnsForAnyArgs(new DevelopmentItem());

            var result = _mhpDevelopmentsSearchController.Development(ID.NewID.ToShortID().ToString());

            Assert.NotNull(result);
            Assert.Equal(Success, ((JsonResponseModel<DevelopmentItem>)result.Data).Status);
        }

        [Fact]
        public void Development_ThrowsException_NoValue()
        {
            _substituteDevelopmentsService.GetDevelopmentById(string.Empty).ThrowsForAnyArgs(new Exception());

            var siteContext = MhpHelper.SetFakeContext();
            MhpHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _mhpDevelopmentsSearchController.Development(ID.NewID.ToShortID().ToString());

                Assert.NotNull(result);
                Assert.Equal(Failure, ((JsonResponseModel<object>)result.Data).Status);
            }
        }
    }
}
