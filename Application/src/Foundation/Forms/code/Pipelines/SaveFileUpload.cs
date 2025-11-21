using Azure.Storage.Blobs.Models;
using BG.Foundation.CloudStorage.Services;
using BG.Foundation.Forms.CustomFields;
using BG.Foundation.Forms.Utils;
using Sitecore.Configuration;
using Sitecore.Diagnostics;
using Sitecore.ExperienceForms.Models;
using Sitecore.ExperienceForms.Mvc.Pipelines.ExecuteSubmit;
using Sitecore.Mvc.Pipelines;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web;

namespace BG.Foundation.Forms.Pipelines
{
    public class SaveFileUpload : MvcPipelineProcessor<ExecuteSubmitActionsEventArgs>
    {
        private readonly IDirectoryManager _directoryManager;
        private readonly string _blockedExtensions;
        private readonly ICloudStorageRepositoryService _cloudStorageRepositoryService;

        public SaveFileUpload(IDirectoryManager directoryManager, ICloudStorageRepositoryService cloudStorageRepositoryService)
        {
            _directoryManager = directoryManager;
            _blockedExtensions = Settings.GetSetting(Constants.FileTypes.BlockedExtensions);
            _cloudStorageRepositoryService = cloudStorageRepositoryService;
        }

        public override void Process(ExecuteSubmitActionsEventArgs args)
        {
            if (args == null)
            {
                return;
            }

            foreach (var field in (IEnumerable<IViewModel>)args.FormSubmitContext.Fields)
            {
                if (!(field is FileUpload uploadField)) continue;

                try
                {
                    var file = uploadField?.File;
                    if (file == null) continue;

                    var fileExtension = Path.GetExtension(file.FileName).Replace(".", "");
                    if (_blockedExtensions.Contains(fileExtension)) continue;

                    var targetFolder = HttpContext.Current.Server.MapPath("~/attachments");

                    var folderExists = _directoryManager.Exists(HttpContext.Current.Server.MapPath("~/attachments"));
                    if (!folderExists)
                    {
                        _directoryManager.Create(HttpContext.Current.Server.MapPath("~/attachments"));
                    }

                    var targetPath = _directoryManager.GetPathCombined(targetFolder, uploadField.File.FileName);
                    uploadField.File.SaveAs(targetPath);
                    uploadField.FileName = uploadField.File.FileName;
                    uploadField.Value = targetPath;

                    // Rename file for uniqueness
                    var fileNameAlt = string.Concat(
                                            Path.GetFileNameWithoutExtension(uploadField.File.FileName),
                                            DateTime.Now.ToString("_HHmmss"),
                                            Path.GetExtension(uploadField.File.FileName)
                                        );

                    // Generate virtual folder storage name
                    var blobStorageName = string.Concat(DateTime.Now.ToString("yyyyMMdd"), @"\", fileNameAlt);

                    // Save attachment file to Cloud Storage
                    if (_cloudStorageRepositoryService.ConnectContainer(Constants.SetParametersConstants.CloudStorageContainerName) && _cloudStorageRepositoryService.AddBlob(blobStorageName, file.InputStream))
                    {
                        _cloudStorageRepositoryService.SetBlobAccessTier(blobStorageName, AccessTier.Cool);
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex.Message, ex, this);
                }
            }
        }

    }
}