using Azure.Storage.Blobs.Models;
using BG.Foundation.CloudStorage.Services;
using BG.Foundation.InteractiveBrochuresImport.Models;
using Sitecore.Configuration;
using Sitecore.Diagnostics;
using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Web;

namespace BG.Foundation.InteractiveBrochuresImport.Services
{
    public class InteractiveBrochuresImportService : IInteractiveBrochuresImportService
    {
        private readonly IInteractiveBrochuresDataService _interactiveBrochuresDataService;
        private readonly ICloudStorageRepositoryService _cloudStorageRepositoryService;

        public InteractiveBrochuresImportService(ICloudStorageRepositoryService cloudStorageRepositoryService, IInteractiveBrochuresDataService interactiveBrochuresDataService)
        {
            Sitecore.Context.Database = Factory.GetDatabase(Constants.Settings.InteractiveBrochuresImportSettings.DefaultImportInteractiveBrochuresDatabase);
            _cloudStorageRepositoryService = cloudStorageRepositoryService;
            _interactiveBrochuresDataService = interactiveBrochuresDataService;
        }

        public ImportStatus ImportItem(ImportModel importModel)
        {
            var uploadState = new ImportStatus();

            if (_cloudStorageRepositoryService.ConnectContainer(Constants.Settings.InteractiveBrochuresImportSettings.InteractiveBrochuresBlobStorageContainer, false))
            {
                using (ZipArchive zipContents = new ZipArchive(importModel.File.InputStream))
                {
                    try
                    {
                        var interactiveContents = ProcessInteractiveContents(zipContents);

                        if (interactiveContents.TriggerFilePresent)
                        {
                            foreach (var file in interactiveContents.files)
                            {
                                uploadState = UploadFileToBlobStorage(file, uploadState);
                            }

                            if (uploadState.cloudUploadSuccessful)
                            {
                                uploadState.brochureUploadSuccessful = true;
                                AddDataItemEntry(interactiveContents, importModel, uploadState);
                            }
                            else
                            {
                                uploadState.feedbackMessaging = Constants.FeedbackMessages.CloudStorageUploadFailure.Replace(
                                                                    Constants.FeedbackMessages.SwapToken,
                                                                    Constants.Settings.InteractiveBrochuresImportSettings.InteractiveBrochuresBlobStorageContainer
                                                                );
                            }

                        }
                        else
                        {
                            uploadState.feedbackMessaging = Constants.FeedbackMessages.FileNotFound.Replace(
                                                                Constants.FeedbackMessages.SwapToken,
                                                                Constants.Settings.InteractiveBrochuresImportSettings.InteractiveBrochuresDefaultPage
                                                            );
                        }

                    }
                    catch (Exception ex)
                    {
                        uploadState.feedbackMessaging = ex.Message;
                        Log.Error(ex.Message, ex, this);
                    }

                }

                return uploadState;
            }

            uploadState.feedbackMessaging = Constants.FeedbackMessages.CloudStorageConnectionFailure.Replace(
                                                Constants.FeedbackMessages.SwapToken,
                                                Constants.Settings.InteractiveBrochuresImportSettings.InteractiveBrochuresBlobStorageContainer
                                            );
            return uploadState;
        }

        public virtual InteractiveContents ProcessInteractiveContents(ZipArchive zip)
        {
            var contents = new InteractiveContents
            {
                files = zip.Entries
                                    .Where(
                                        file => file.Name != string.Empty
                                        && !file.FullName.StartsWith("__")
                                        && !file.FullName.Contains(".DS_")
                                    )
                                    .ToArray()
            };

            if (contents.files.Length > 0)
            {
                var pathValues = contents.files
                                    .Where(
                                        f => f.FullName.Split('/').Length == 2
                                        && f.Name == Constants.Settings.InteractiveBrochuresImportSettings.InteractiveBrochuresDefaultPage
                                    )
                                    .Select(
                                        t => t.FullName.ToString()
                                    );

                if (pathValues.Count() == 1)
                {
                    contents.TriggerFilePresent = true;
                    contents.indexPath = pathValues.First();
                }
            }

            return contents;
        }

        public virtual ImportStatus UploadFileToBlobStorage(ZipArchiveEntry fileData, ImportStatus uploadState)
        {
            if (fileData != null && uploadState != null)
            {
                BlobUploadOptions options = new BlobUploadOptions()
                {
                    HttpHeaders = new BlobHttpHeaders
                    {
                        ContentType = MimeMapping.GetMimeMapping(fileData.Name)
                    }
                };

                using (Stream stream = fileData.Open())
                {
                    uploadState.cloudUploadSuccessful = uploadState.cloudUploadSuccessful
                                                        && _cloudStorageRepositoryService.AddBlob(fileData.FullName, stream, options);
                }

                return uploadState;
            }
            else
            {
                return new ImportStatus()
                {
                    cloudUploadSuccessful = false
                };
            }

        }

        public virtual ImportStatus AddDataItemEntry(InteractiveContents interactiveContents, ImportModel importModel, ImportStatus uploadState)
        {
            var interactiveName = interactiveContents.indexPath.Split('/')[0];
            var existingItem = Sitecore.Context.Database.GetItem(
                    string.Concat(Constants.Settings.InteractiveBrochuresImportSettings.InteractiveBrochuresRootPath, "/", interactiveName)
                );

            if (existingItem == null)
            {
                var parentItem = Sitecore.Context.Database.GetItem(Constants.Settings.InteractiveBrochuresImportSettings.InteractiveBrochuresRootPath);
                var item = new InteractiveBrochuresItem
                {
                    ItemName = interactiveName,
                    ParentId = parentItem.ID,
                    InteractiveBrochuresUrl = $"{Constants.Settings.InteractiveBrochuresImportSettings.InteractiveBrochuresBlobStorageUrl}{interactiveContents.indexPath}",
                };
                var outputItem = _interactiveBrochuresDataService.CreateItem(item, item.Language);
                if (!string.IsNullOrWhiteSpace(outputItem.ItemName))
                {
                    importModel.ImportedSitecoreItemPath = $"{parentItem.Paths.FullPath}/{outputItem.ItemName}";
                    importModel.InteractiveBrochuresUrl = item.InteractiveBrochuresUrl;
                    uploadState.sitecoreItemCreationSuccessful = true;
                }
                else
                {
                    uploadState.feedbackMessaging = Constants.FeedbackMessages.SitecoreItemCreationFailure.Replace(
                                                        Constants.FeedbackMessages.SwapToken,
                                                        string.Concat(Constants.Settings.InteractiveBrochuresImportSettings.InteractiveBrochuresRootPath, "/", item.ItemName)
                                                    );
                }
            }
            else
            {
                importModel.ImportedSitecoreItemPath = $"{existingItem.Paths.FullPath}";
                importModel.InteractiveBrochuresUrl = $"{Constants.Settings.InteractiveBrochuresImportSettings.InteractiveBrochuresBlobStorageUrl}{interactiveContents.indexPath}";
                uploadState.sitecoreItemCreationSuccessful = true;
            }

            return uploadState;
        }

    }
}