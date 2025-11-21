using BG.Feature.MyHomePlus.Controllers.ApiControllers;
using BG.Feature.MyHomePlus.Models.ApiModels;
using BG.Feature.MyHomePlus.Services.ApiServices;
using BG.Foundation.AzureSearch.Models.ApiModels;
using BG.Foundation.AzureSearch.Models.PropertiesSearch;
using BG.Foundation.JsonResults.Models;
using Newtonsoft.Json;
using NSubstitute;
using Sitecore.FakeDb;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using Xunit;

namespace BG.Feature.MyHomePlus.Tests.ControllersTests.ApiControllerTests
{
    public class MhpApiPropertiesControllerTests : IDisposable
    {
        private readonly Db _db;
        private readonly MhpApiPropertiesController _mhpApiPropertiesController;
        private readonly string _securityToken;
        private readonly string _propertyName = "Property-01";
        private readonly string _propertySiteCode = "Q001";
        private readonly string _propertyPlotCode = "01";
        private readonly string _securityTokenSetting = "apiToken";
        private readonly string _securityTokenHeader = "Authorization";
        private readonly string _failureStatus = "failure";
        private readonly string _successStatus = "success";
        private readonly string _modelStateRequiredKey = "Error";
        private readonly string _modelStateRequiredErrorMessage = "Field is Required";
        private readonly string _language = "en";

        public MhpApiPropertiesControllerTests()
        {
            _db = new Db();
            _securityToken = Sitecore.Configuration.Settings.GetSetting(_securityTokenSetting);
            _db.Configuration.Settings[_securityTokenSetting] = _securityToken;
            _mhpApiPropertiesController = CreateMhpApiController();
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
        public void MhpApiPropertiesControllerTests_GetProperty_UnauthorizedRequest()
        {
            _mhpApiPropertiesController.ControllerContext.HttpContext.Request.Headers[_securityTokenHeader] = null;
            var propertyApiQueryModel = Substitute.For<PropertyApiQueryModel>();
            
            var jsonResult = _mhpApiPropertiesController.GetProperty(propertyApiQueryModel);
            Assert.NotNull(jsonResult);

            var responseModel = GetResponseModel<PropertyApiItem>(jsonResult);
            Assert.NotNull(responseModel);
            Assert.True(responseModel.Status == _failureStatus);
            Assert.True(responseModel.Message == Constants.ErrorMessages.UnauthorizedErrorMessage);
        }

        [Fact]
        public void MhpApiPropertiesControllerTests_GetProperty_ModelStateNotValid()
        {
            var propertyApiQueryModel = Substitute.For<PropertyApiQueryModel>();
            _mhpApiPropertiesController.ModelState.AddModelError(_modelStateRequiredKey, _modelStateRequiredErrorMessage);

            var jsonResult = _mhpApiPropertiesController.GetProperty(propertyApiQueryModel);
            Assert.NotNull(jsonResult);

            var responseModel = GetResponseModel<PropertyApiItem>(jsonResult);
            Assert.NotNull(responseModel);
            Assert.True(responseModel.Status == _failureStatus);
            Assert.Null(responseModel.Data);
            Assert.True(responseModel.Message == _modelStateRequiredErrorMessage);
        }

        [Fact]
        public void MhpApiPropertiesControllerTests_GetProperty_Default_ReturnsValue()
        {
            var propertyApiQueryModel = Substitute.For<PropertyApiQueryModel>();

            var jsonResult = _mhpApiPropertiesController.GetProperty(propertyApiQueryModel);
            Assert.NotNull(jsonResult);

            var responseModel = GetResponseModel<PropertyApiItem>(jsonResult);
            Assert.NotNull(responseModel);
            Assert.True(responseModel.Status == _successStatus);
            Assert.NotNull(responseModel.Data);
            Assert.False(string.IsNullOrEmpty(responseModel.Data.SiteCode));
            Assert.False(string.IsNullOrEmpty(responseModel.Data.PlotCode));
            Assert.False(string.IsNullOrEmpty(responseModel.Data.Title));
            Assert.True(responseModel.Message == string.Empty);
        }

        [Fact]
        public void MhpApiPropertiesControllerTests_GetProperty_ThrowsException()
        {
            var mhpApiPropertiesController = CreateMhpApiController(true);
            var propertyApiQueryModel = Substitute.For<PropertyApiQueryModel>();
            var jsonResult = mhpApiPropertiesController.GetProperty(propertyApiQueryModel);
            Assert.NotNull(jsonResult);

            var responseModel = GetResponseModel<PropertyApiItem>(jsonResult);
            Assert.NotNull(responseModel);
            Assert.True(responseModel.Status == _failureStatus);
            Assert.Null(responseModel.Data);
            Assert.True(responseModel.Message == Constants.ErrorMessages.InternalErrorMessage);
        }

        [Fact]
        public void MhpApiPropertiesControllerTests_GetProperties_UnauthorizedRequest()
        {
            _mhpApiPropertiesController.ControllerContext.HttpContext.Request.Headers[_securityTokenHeader] = null;

            var jsonResult = _mhpApiPropertiesController.GetProperties(string.Empty, _language);
            Assert.NotNull(jsonResult);

            var responseModel = GetResponseModel<PropertiesApiResultModel>(jsonResult);
            Assert.NotNull(responseModel);
            Assert.True(responseModel.Status == _failureStatus);
            Assert.True(responseModel.Message == Constants.ErrorMessages.UnauthorizedErrorMessage);
        }

        [Fact]
        public void MhpApiPropertiesControllerTests_GetProperties_Default_ReturnsValue()
        {
            var jsonResult = _mhpApiPropertiesController.GetProperties(string.Empty, _language);
            Assert.NotNull(jsonResult);

            var responseModel = GetResponseModel<PropertiesApiResultModel>(jsonResult);
            Assert.NotNull(responseModel);
            Assert.True(responseModel.Status == _successStatus);
            Assert.NotNull(responseModel.Data);
            Assert.True(responseModel.Data.Properties.Any());

            var property = responseModel.Data.Properties.FirstOrDefault();
            Assert.NotNull(property);
            Assert.False(string.IsNullOrEmpty(property.SiteCode));
            Assert.False(string.IsNullOrEmpty(property.PlotCode));
            Assert.False(string.IsNullOrEmpty(property.Title));
            Assert.True(responseModel.Message == string.Empty);
        }

        [Fact]
        public void MhpApiPropertiesControllerTests_GetProperties_ModelStateNotValid()
        {
            _mhpApiPropertiesController.ModelState.AddModelError(_modelStateRequiredKey, _modelStateRequiredErrorMessage);

            var jsonResult = _mhpApiPropertiesController.GetProperties(string.Empty, _language);
            Assert.NotNull(jsonResult);

            var responseModel = GetResponseModel<PropertiesApiResultModel>(jsonResult);

            Assert.NotNull(responseModel);
            Assert.True(responseModel.Status == _failureStatus);
            Assert.Null(responseModel.Data);
            Assert.True(responseModel.Message == _modelStateRequiredErrorMessage);
        }

        [Fact]
        public void MhpApiPropertiesControllerTests_GetProperties_ThrowsException()
        {
            var mhpApiPropertiesController = CreateMhpApiController(true);
            var jsonResult = mhpApiPropertiesController.GetProperties(string.Empty, _language);
            Assert.NotNull(jsonResult);

            var responseModel = GetResponseModel<PropertiesApiResultModel>(jsonResult);
            Assert.NotNull(responseModel);
            Assert.True(responseModel.Status == _failureStatus);
            Assert.Null(responseModel.Data);
            Assert.True(responseModel.Message == Constants.ErrorMessages.InternalErrorMessage);
        }

        private MhpApiPropertiesController CreateMhpApiController(bool throwsException = false)
        {
            var propertiesService = Substitute.For<IMhpApiPropertiesService>();

            if (throwsException)
            {
                propertiesService.GetProperty(Arg.Any<PropertiesQuery>()).ReturnsForAnyArgs(x => throw new Exception());
                propertiesService.GetProperties(Arg.Any<PropertiesQuery>(), out var hits)
                    .ReturnsForAnyArgs(x => throw new Exception());
            }
            else
            {
                propertiesService.GetProperty(Arg.Any<PropertiesQuery>()).ReturnsForAnyArgs(CreateProperty());
                propertiesService.GetProperties(Arg.Any<PropertiesQuery>(), out var hits)
                    .ReturnsForAnyArgs(new List<PropertyApiItem>() { CreateProperty() });
            }

            var mhpApiPropertiesController = new MhpApiPropertiesController(propertiesService)
            {
                ControllerContext = new ControllerContext { HttpContext = CreateContext() }
            };

            return mhpApiPropertiesController;
        }

        private PropertyApiItem CreateProperty()
        {
            return new ExtendedPropertyApiModel()
            {
                SiteCode = _propertySiteCode,
                PlotCode = _propertyPlotCode,
                Title = _propertyName
            };
        }

        private HttpContextBase CreateContext()
        {
            var httpRequest = Substitute.For<HttpRequestBase>();
            httpRequest.Headers.Returns(new WebHeaderCollection { { _securityTokenHeader, _securityToken } });
            var httpContext = Substitute.For<HttpContextBase>();
            httpContext.Request.Returns(httpRequest);

            return httpContext;
        }

        private static JsonResponseModel<T> GetResponseModel<T>(JsonResult jsonResult)
        {
            var stringJsonResult = new JavaScriptSerializer().Serialize(jsonResult.Data);
            return JsonConvert.DeserializeObject<JsonResponseModel<T>>(stringJsonResult);
        }
    }
}
