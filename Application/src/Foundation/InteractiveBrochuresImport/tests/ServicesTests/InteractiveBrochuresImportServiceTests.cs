using Azure.Storage.Blobs.Models;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.CloudStorage.Services;
using BG.Foundation.InteractiveBrochuresImport.Models;
using BG.Foundation.InteractiveBrochuresImport.Services;
using NSubstitute;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Globalization;
using Sitecore.Sites;
using System;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Web;
using Xunit;

namespace BG.Foundation.InteractiveBrochuresImport.Tests.ServicesTests
{
    public class InteractiveBrochuresImportServiceTests : IDisposable
    {
        private readonly Db _db;
        private readonly InteractiveBrochuresImportService _interactiveBrochuresImportService;
        private readonly ICloudStorageRepositoryService _substituteCloudStorageRepositoryService;
        private readonly IInteractiveBrochuresDataService _substituteInteractiveBrochuresDataService;

        private readonly string _invalidZipFilename = "InvalidInteractiveStructure.zip";
        private readonly string _validZipFilename = "ValidInteractiveStructure.zip";
        private readonly string _embeddedResourcesNamespace = "BG.Foundation.InteractiveBrochuresImport.Tests.EmbeddedResources";
        private string _invalidZipFilepath => $"{_embeddedResourcesNamespace}.{_invalidZipFilename}";
        private string _validZipFilepath => $"{_embeddedResourcesNamespace}.{_validZipFilename}";
        private string _validZipIteractiveBrochureName => $"GWL";

        public InteractiveBrochuresImportServiceTests()
        {
            _db = new Db();
            _db.Configuration.Settings["InteractiveBrochuresRootPath"] = Constants.Settings.InteractiveBrochuresImportSettings.InteractiveBrochuresRootPath;
            _substituteCloudStorageRepositoryService = Substitute.For<ICloudStorageRepositoryService>();
            _substituteInteractiveBrochuresDataService = Substitute.For<IInteractiveBrochuresDataService>();
            _interactiveBrochuresImportService = new InteractiveBrochuresImportService(_substituteCloudStorageRepositoryService, _substituteInteractiveBrochuresDataService);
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
        public void ImportItem_NoBlobStorageConnection_FailedState()
        {
            // Arrange
            _substituteCloudStorageRepositoryService.ConnectContainer(Constants.Settings.InteractiveBrochuresImportSettings.InteractiveBrochuresBlobStorageContainer, false).Returns(false);

            // Act
            var uploadState = _interactiveBrochuresImportService.ImportItem(new ImportModel());
            var expectedFeedback = Constants.FeedbackMessages.CloudStorageConnectionFailure.Replace(
                                Constants.FeedbackMessages.SwapToken
                                , Constants.Settings.InteractiveBrochuresImportSettings.InteractiveBrochuresBlobStorageContainer
                            );

            // Assert
            Assert.True(!uploadState.brochureUploadSuccessful);
            Assert.True(expectedFeedback == uploadState.feedbackMessaging);
        }

        [Fact]
        public void ImportItem_InvalidInteractiveStructZip_NoTriggerFileFound_FailedState()
        {
            // Arrange
            _substituteCloudStorageRepositoryService.ConnectContainer(Constants.Settings.InteractiveBrochuresImportSettings.InteractiveBrochuresBlobStorageContainer, false).Returns(true);

            // Act
            var uploadState = _interactiveBrochuresImportService.ImportItem(GetDummyImportModelZip(_invalidZipFilename, _invalidZipFilepath));
            var expectedFeedback = Constants.FeedbackMessages.FileNotFound.Replace(
                                Constants.FeedbackMessages.SwapToken
                                , Constants.Settings.InteractiveBrochuresImportSettings.InteractiveBrochuresDefaultPage
                            );

            // Assert
            Assert.True(!uploadState.brochureUploadSuccessful);
            Assert.True(expectedFeedback == uploadState.feedbackMessaging);
        }

        [Fact]
        public void ImportItem_ValidInteractiveStructZip_FileUploadBlobStorageFailed_FailedState()
        {
            // Arrange
            _substituteCloudStorageRepositoryService.ConnectContainer(Constants.Settings.InteractiveBrochuresImportSettings.InteractiveBrochuresBlobStorageContainer, false).Returns(true);
            _substituteCloudStorageRepositoryService.AddBlob(Arg.Any<string>(), Arg.Any<Stream>(), Arg.Any<BlobUploadOptions>()).Returns(false);

            // Act
            var uploadState = _interactiveBrochuresImportService.ImportItem(GetDummyImportModelZip(_validZipFilename, _validZipFilepath));
            var expectedFeedback = Constants.FeedbackMessages.CloudStorageUploadFailure.Replace(
                                                                                Constants.FeedbackMessages.SwapToken
                                                                                , Constants.Settings.InteractiveBrochuresImportSettings.InteractiveBrochuresBlobStorageContainer
                                                                            );

            // Assert
            Assert.True(!uploadState.brochureUploadSuccessful);
            Assert.True(expectedFeedback == uploadState.feedbackMessaging);
        }

        [Fact]
        public void ImportItem_ValidInteractiveStructZip_SitecoreItemCreationFailed_FailedState()
        {
            var siteContext = SetFakeContext();
            SetInteractiveBrochuresStructure();

            using (new SiteContextSwitcher(siteContext))
            {
                // Arrange
                _substituteCloudStorageRepositoryService.ConnectContainer(Constants.Settings.InteractiveBrochuresImportSettings.InteractiveBrochuresBlobStorageContainer, false).Returns(true);
                _substituteCloudStorageRepositoryService.AddBlob(Arg.Any<string>(), Arg.Any<Stream>(), Arg.Any<BlobUploadOptions>()).Returns(true);

                var dummyUploadStatus = new ImportStatus();
                dummyUploadStatus.cloudUploadSuccessful = true;

                var interactiveBrochuresImportService = Substitute.ForPartsOf<InteractiveBrochuresImportService>(_substituteCloudStorageRepositoryService, _substituteInteractiveBrochuresDataService);
                interactiveBrochuresImportService.UploadFileToBlobStorage(Arg.Any<ZipArchiveEntry>(), Arg.Any<ImportStatus>()).Returns(dummyUploadStatus);

                var interactivesPathParent = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.Settings.InteractiveBrochuresImportSettings.InteractiveBrochuresRootPath));
                var dbInteractiveItem = new InteractiveBrochuresItem
                {
                    ParentId = interactivesPathParent.ID
                };

                var emptyReturnItem = new InteractiveBrochuresItem
                {
                    ItemName = "",
                    ParentId = null,
                    InteractiveBrochuresUrl = "",
                };
                _substituteInteractiveBrochuresDataService.CreateItem(dbInteractiveItem, Arg.Any<Language>()).ReturnsForAnyArgs(emptyReturnItem);


                // Act
                var uploadState = interactiveBrochuresImportService.ImportItem(GetDummyImportModelZip(_validZipFilename, _validZipFilepath));
                var expectedFeedback = Constants.FeedbackMessages.SitecoreItemCreationFailure.Replace(
                                            Constants.FeedbackMessages.SwapToken,
                                            string.Concat(Constants.Settings.InteractiveBrochuresImportSettings.InteractiveBrochuresRootPath, "/", _validZipIteractiveBrochureName)
                                        );

                // Assert
                Assert.True(!uploadState.sitecoreItemCreationSuccessful);
                Assert.True(expectedFeedback == uploadState.feedbackMessaging);
            }
        }

        [Fact]
        public void ImportItem_ValidInteractiveStructZip_SuccessfulState()
        {
            var siteContext = SetFakeContext();
            SetInteractiveBrochuresStructure();

            using (new SiteContextSwitcher(siteContext))
            {
                // Arrange
                _substituteCloudStorageRepositoryService.ConnectContainer(Constants.Settings.InteractiveBrochuresImportSettings.InteractiveBrochuresBlobStorageContainer, false).Returns(true);
                _substituteCloudStorageRepositoryService.AddBlob(Arg.Any<string>(), Arg.Any<Stream>(), Arg.Any<BlobUploadOptions>()).Returns(true);

                var dummyUploadStatus = new ImportStatus();
                dummyUploadStatus.cloudUploadSuccessful = true;

                var interactiveBrochuresImportService = Substitute.ForPartsOf<InteractiveBrochuresImportService>(_substituteCloudStorageRepositoryService, _substituteInteractiveBrochuresDataService);
                interactiveBrochuresImportService.UploadFileToBlobStorage(Arg.Any<ZipArchiveEntry>(), Arg.Any<ImportStatus>()).Returns(dummyUploadStatus);

                var interactivesRootParent = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.Settings.InteractiveBrochuresImportSettings.InteractiveBrochuresRootPath));
                var dbInteractiveItem = new InteractiveBrochuresItem
                {
                    ParentId = interactivesRootParent.ID
                };

                var dummyReturnItem = new InteractiveBrochuresItem
                {
                    ItemName = _validZipIteractiveBrochureName,
                    ParentId = interactivesRootParent.ID,
                    InteractiveBrochuresUrl = string.Concat(Constants.Settings.InteractiveBrochuresImportSettings.InteractiveBrochuresRootPath, "/", _validZipIteractiveBrochureName)
                };
                _substituteInteractiveBrochuresDataService.CreateItem(dbInteractiveItem, Arg.Any<Language>()).ReturnsForAnyArgs(dummyReturnItem);

                // Act
                var uploadState = interactiveBrochuresImportService.ImportItem(GetDummyImportModelZip(_validZipFilename, _validZipFilepath));

                // Assert
                Assert.True(uploadState.cloudUploadSuccessful);
                Assert.True(uploadState.sitecoreItemCreationSuccessful);
                Assert.True(uploadState.brochureUploadSuccessful);
                Assert.True(uploadState.feedbackMessaging == string.Empty);
            }
        }

        [Fact]
        public void ImportItem_ValidInteractiveStructZip_ExistingSitecoreItem_SuccessfulState()
        {
            var siteContext = SetFakeContext();
            SetInteractiveBrochuresStructure();

            using (new SiteContextSwitcher(siteContext))
            {
                // Arrange
                _substituteCloudStorageRepositoryService.ConnectContainer(Constants.Settings.InteractiveBrochuresImportSettings.InteractiveBrochuresBlobStorageContainer, false).Returns(true);
                _substituteCloudStorageRepositoryService.AddBlob(Arg.Any<string>(), Arg.Any<Stream>(), Arg.Any<BlobUploadOptions>()).Returns(true);

                var dummyUploadStatus = new ImportStatus();
                dummyUploadStatus.cloudUploadSuccessful = true;

                var interactiveBrochuresImportService = Substitute.ForPartsOf<InteractiveBrochuresImportService>(_substituteCloudStorageRepositoryService, _substituteInteractiveBrochuresDataService);
                interactiveBrochuresImportService.UploadFileToBlobStorage(Arg.Any<ZipArchiveEntry>(), Arg.Any<ImportStatus>()).Returns(dummyUploadStatus);

                var interactivesRootParent = _db.GetItem(Constants.Settings.InteractiveBrochuresImportSettings.InteractiveBrochuresRootPath);

                var dbInteractiveItem = new DbItem(_validZipIteractiveBrochureName, new ID(), Templates.InteractiveBrochures.Id)
                {
                    ParentID = interactivesRootParent.ID
                };
                dbInteractiveItem.Add("ItemName", _validZipIteractiveBrochureName);
                var tempItemURL = string.Concat(
                        Constants.Settings.InteractiveBrochuresImportSettings.InteractiveBrochuresBlobStorageUrl,
                        _validZipIteractiveBrochureName,
                        "/",
                        Constants.Settings.InteractiveBrochuresImportSettings.InteractiveBrochuresDefaultPage
                    );
                dbInteractiveItem.Add("InteractiveBrochuresUrl", tempItemURL);
                _db.Add(dbInteractiveItem);

                // Act
                var uploadState = interactiveBrochuresImportService.ImportItem(GetDummyImportModelZip(_validZipFilename, _validZipFilepath));

                // Assert
                Assert.True(uploadState.cloudUploadSuccessful);
                Assert.True(uploadState.sitecoreItemCreationSuccessful);
                Assert.True(uploadState.brochureUploadSuccessful);
                Assert.True(uploadState.feedbackMessaging == string.Empty);
            }
        }


        /*
            Supporting functions
        */
        private static ImportModel GetDummyImportModelZip(string filename, string filePath)
        {
            var importModel = Substitute.For<ImportModel>();
            var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(filePath);

            importModel.File = Substitute.For<HttpPostedFileBase>();
            importModel.File.FileName.Returns(filename);
            importModel.File.InputStream.Returns(stream);

            return importModel;
        }

        private FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary()
            {
                ["rootPath"] = "/sitecore/content",
                ["database"] = "master"
            });
        }

        private void SetInteractiveBrochuresStructure()
        {
            var dbStructure =
                new DbItem("BGTenant", new ID())
                {
                    new DbItem("GroupWebsite", new ID())
                    {
                        new DbItem("Home", new ID())
                        {
                            new DbItem("Data", new ID())
                            {
                                new DbItem("InteractiveBrochures", new ID())
                            }
                        }
                    }
                };

            _db.Add(dbStructure);
        }

    }
}
