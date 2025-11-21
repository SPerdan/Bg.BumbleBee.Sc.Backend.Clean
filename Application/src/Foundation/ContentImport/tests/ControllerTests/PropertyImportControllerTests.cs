using BG.Foundation.ContentImport.Controllers;
using BG.Foundation.ContentImport.Enums;
using BG.Foundation.ContentImport.Models;
using BG.Foundation.ContentImport.Services;
using NSubstitute;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using Xunit;

namespace BG.Foundation.ContentImport.Tests.ControllerTests
{
    public class PropertyImportControllerTests : IDisposable
    {
        private readonly string _user = "test_user";
        private readonly string _excelImportTestFileName = "property-import-test-file.xlsx";
        private readonly string _embeddedResourcesNamespace = "BG.Foundation.ContentImport.Tests.EmbeddedResources";
        private string ExcelResourceName => $"{_embeddedResourcesNamespace}.{_excelImportTestFileName}";
        private readonly ImportModel _importModel;
        private readonly PropertyImportController _propertyImportController;
        private readonly FakeSiteContext _siteContext;

        public PropertyImportControllerTests()
        {
            var propertyImportService = Substitute.For<PropertyImportService>();
            var propertyFileReaderService = Substitute.For<PropertyFileReaderService>();

            _importModel = Substitute.For<ImportModel>();
            _propertyImportController = new PropertyImportController(propertyImportService, propertyFileReaderService);
            _siteContext = new FakeSiteContext(string.Empty);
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
                _propertyImportController.Dispose();
            }
        }

        [Fact]
        public void PropertyImportController_ImportFromEmptyFile()
        {
            using (new SiteContextSwitcher(_siteContext))
            {
                using (new Sitecore.Security.Accounts.UserSwitcher(_user, true))
                {
                    var result = _propertyImportController.ImportFromFile(_importModel) as ViewResult;
                    Assert.NotNull(result);
                    var model = result.Model as ImportModel;
                    Assert.NotNull(model);
                    Assert.True(model.ImportStatus.PropertyImportStatuses.Count == 0);
                    Assert.True(model.ImportStatus.Status == Status.Error);
                }
            }
        }

        [Fact]
        public void PropertyImportController_ImportFromEmptyFile_NotLoggedInUser()
        {
            var result = _propertyImportController.ImportFromFile(_importModel) as EmptyResult;
            Assert.NotNull(result);
        }

        [Fact]
        public void PropertyImportController_ImportItems()
        {
            var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ExcelResourceName);
            _importModel.File = Substitute.For<HttpPostedFileBase>();
            _importModel.File.InputStream.Returns(stream);

            using (new SiteContextSwitcher(_siteContext))
            {
                using (new Sitecore.Security.Accounts.UserSwitcher(_user, true))
                {
                    var result = _propertyImportController.ImportFromFile(_importModel) as ViewResult;
                    Assert.NotNull(result);
                    var model = result.Model as ImportModel;
                    Assert.NotNull(model);
                    Assert.True(model.ImportStatus.Status == Status.Success);
                    Assert.True(string.IsNullOrEmpty(model.ImportStatus.ErrorMessage));
                    Assert.True(model.ImportStatus.PropertyImportStatuses.Count > 0);
                }
            }
        }

        [Fact]
        public void PropertyImportController_ImportItems_NotValidProperties()
        {
            _propertyImportController.ModelState.AddModelError("File", "File is not an excel file.");

            using (new SiteContextSwitcher(_siteContext))
            {
                using (new Sitecore.Security.Accounts.UserSwitcher(_user, true))
                {
                    var result = _propertyImportController.ImportFromFile(null) as ViewResult;

                    Assert.False(_propertyImportController.ModelState.IsValid);
                    Assert.NotNull(result);
                    Assert.Null(result.Model);
                }
            }
        }

        [Fact]
        public void PropertyImportController_ImportItems_GetMethod_LoggedUser()
        {
            using (new SiteContextSwitcher(_siteContext))
            {
                using (new Sitecore.Security.Accounts.UserSwitcher(_user, true))
                {
                    var result = _propertyImportController.ImportFromFile();

                    Assert.NotNull(result);
                    Assert.True(result is ViewResult);
                }
            }
        }

        [Fact]
        public void PropertyImportController_ImportItems_GetMethod_NotLoggedUser()
        {
            var result = _propertyImportController.ImportFromFile();

            Assert.NotNull(result);
            Assert.True(result is EmptyResult);
        }
    }
}
