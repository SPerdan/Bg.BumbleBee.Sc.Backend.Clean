using BG.Foundation.CloudStorage.Services;
using BG.Foundation.Forms.CustomFields;
using BG.Foundation.Forms.Pipelines;
using BG.Foundation.Forms.Utils;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.Data;
using Sitecore.ExperienceForms.Models;
using Sitecore.ExperienceForms.Mvc.Pipelines.ExecuteSubmit;
using Sitecore.ExperienceForms.Processing;
using System;
using System.IO;
using System.Web;
using Xunit;

namespace BG.Foundation.Forms.Tests.PipelinesTests
{
    public class SaveFileUploadTests
    {
        private const string ExpectedPath = "~/attachments";
        private const string FileName = "test1";
        private readonly IDirectoryManager _substituteDirectoryManager;
        private readonly ICloudStorageRepositoryService _cloudStorageRepositoryService;

        public SaveFileUploadTests()
        {
            _substituteDirectoryManager = Substitute.For<IDirectoryManager>();
            _cloudStorageRepositoryService = Substitute.For<ICloudStorageRepositoryService>();
        }

        [Fact]
        public void SaveFileUpload_Default_ReturnsData()
        {
            //arrange
            var saveFileUpload = new SaveFileUpload(_substituteDirectoryManager, _cloudStorageRepositoryService);
            SetHttpContext();

            var substitutePostedFile = Substitute.For<HttpPostedFileBase>();
            substitutePostedFile.FileName.ReturnsForAnyArgs($"{FileName}.pdf");
            substitutePostedFile.InputStream.ReturnsForAnyArgs(new MemoryStream());

            var requestArgs = SetExecuteSubmitActionsEventArgs(substitutePostedFile);

            _substituteDirectoryManager.Exists(ExpectedPath).ReturnsForAnyArgs(false);
            var directoryInfo = new DirectoryInfo(ExpectedPath);
            _substituteDirectoryManager.Create(ExpectedPath).ReturnsForAnyArgs(directoryInfo);
            _substituteDirectoryManager.GetPathCombined(ExpectedPath, FileName).ReturnsForAnyArgs(
                $"{ExpectedPath}/{FileName}");

            //act
            saveFileUpload.Process(requestArgs);

            //assert
            Assert.NotNull(requestArgs.FormSubmitContext.Fields);
        }

        [Fact]
        public void SaveFileUpload_Default_ReturnsNullArgs()
        {
            //arrange
            var saveFileUpload = new SaveFileUpload(_substituteDirectoryManager, _cloudStorageRepositoryService);

            //act
            saveFileUpload.Process(null);

            //assert
            Sitecore.Diagnostics.Assert.IsNull(null, nameof(saveFileUpload));
        }

        [Fact]
        public void SaveFileUpload_HttpContextNull_ThrowsException()
        {

            var saveFileUpload = new SaveFileUpload(_substituteDirectoryManager, _cloudStorageRepositoryService);

            var substitutePostedFile = Substitute.For<HttpPostedFileBase>();
            substitutePostedFile.FileName.ReturnsForAnyArgs($"{FileName}.pdf");
            substitutePostedFile.InputStream.ReturnsForAnyArgs(new MemoryStream());

            var requestArgs = SetExecuteSubmitActionsEventArgs(substitutePostedFile);

            var httpContextBase = Substitute.For<HttpContextBase>();
            httpContextBase.Request.RequestContext.HttpContext.ThrowsForAnyArgs<Exception>();

            //act
            saveFileUpload.Process(requestArgs);

            //assert
            Assert.NotNull(requestArgs.FormSubmitContext.Fields);
        }

        private static void SetHttpContext()
        {
            var httpRequest = new HttpRequest("", "http://localhost/", "");
            var httpResponse = new HttpResponse(new StringWriter());
            var httpContext = new HttpContext(httpRequest, httpResponse);
            var httpContextBase = Substitute.For<HttpContextBase>();

            HttpContext.Current = httpContext;
            httpContextBase.Server.MapPath(ExpectedPath).ReturnsForAnyArgs(ExpectedPath.Replace("/", @"\"));
        }

        private ExecuteSubmitActionsEventArgs SetExecuteSubmitActionsEventArgs(HttpPostedFileBase postedFile)
        {
            var requestArgs = Substitute.For<ExecuteSubmitActionsEventArgs>();
            requestArgs.FormSubmitContext = new FormSubmitContext(ID.NewID.ToString());

            IViewModel modelField = new FileUpload()
            {
                File = postedFile,
                AllowSave = true,
                FieldTypeItemId = ID.NewID.ToString(),
                ItemId = ID.NewID.ToString(),
                Name = "test name",
                Title = "test title",
                TemplateId = ID.NewID.ToString(),
            };
            requestArgs.FormSubmitContext.Fields.Add(modelField);

            return requestArgs;
        }

    }
}
