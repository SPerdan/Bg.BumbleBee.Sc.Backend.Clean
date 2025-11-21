using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.BumbleBeeScSettings.Models;
using Sitecore.Diagnostics;
using Sitecore.IO;
using Sitecore.Pipelines.GetMediaCreatorOptions;
using Sitecore.Resources.Media;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

namespace BG.Foundation.BumbleBeeScSettings.Processors
{
    public class CustomMediaUploader : MediaUploader
    {
        public List<CustomMediaUploadResult> SafeUpload()
        {
            List<CustomMediaUploadResult> list = new List<CustomMediaUploadResult>();

            if (string.Compare(Path.GetExtension(this.File.FileName), ".zip", StringComparison.InvariantCultureIgnoreCase) == 0 && this.Unpack)
            {
                this.UnpackToDatabase(list);
            }
            else
            {
                this.UploadToDatabase(list);
            }

            return list;
        }

        private void UploadToDatabase(List<CustomMediaUploadResult> list)
        {
            Assert.ArgumentNotNull(list, nameof(list));
            CustomMediaUploadResult mediaUploadResult = new CustomMediaUploadResult();
            list.Add(mediaUploadResult);
            mediaUploadResult.Path = FileUtil.MakePath(this.Folder, Path.GetFileName(this.File.FileName), '/');
            mediaUploadResult.ValidMediaPath = MediaPathManager.ProposeValidMediaPath(mediaUploadResult.Path);
            var options = new MediaCreatorOptions
            {
                Versioned = this.Versioned,
                Language = this.Language,
                OverwriteExisting = this.Overwrite,
                Destination = mediaUploadResult.ValidMediaPath,
                FileBased = this.FileBased,
                AlternateText = this.AlternateText,
                Database = this.Database
            };
            options.Build(GetMediaCreatorOptionsArgs.UploadContext);

            mediaUploadResult.Item = MediaManager.Creator.CreateFromStream(this.File.InputStream, mediaUploadResult.Path, options);
        }

        private void UnpackToDatabase(List<CustomMediaUploadResult> list)
        {
            Assert.ArgumentNotNull(list, nameof(list));
            string str = FileUtil.MapPath(TempFolder.GetFilename("temp.zip"));
            string tempFolderPath = str.Substring(0, str.LastIndexOf("\\", StringComparison.OrdinalIgnoreCase));
            this.File.SaveAs(str);
            ZipArchiveEntry lastEntry = null;

            try
            {
                using (ZipArchive archive = ZipFile.OpenRead(str))
                {
                    foreach (ZipArchiveEntry entry in archive.GetEntriesWithoutMacOsXDirectoryItems())
                    {
                        lastEntry = entry;

                        if (!entry.GetIsDirectory())
                        {
                            string filePath = FileUtil.MakePath(tempFolderPath, entry.Name, '/');

                            try
                            {
                                entry.ExtractToFile(filePath, true);
                                var mediaUploadResult = new CustomMediaUploadResult();
                                list.Add(mediaUploadResult);
                                mediaUploadResult.Path = FileUtil.MakePath(this.Folder, entry.FullName, '/');
                                mediaUploadResult.ValidMediaPath = MediaPathManager.ProposeValidMediaPath(mediaUploadResult.Path);
                                var options = new MediaCreatorOptions
                                {
                                    Language = this.Language,
                                    Versioned = this.Versioned,
                                    OverwriteExisting = this.Overwrite,
                                    Destination = mediaUploadResult.ValidMediaPath,
                                    FileBased = this.FileBased,
                                    Database = this.Database
                                };
                                options.Build(GetMediaCreatorOptionsArgs.UploadContext);

                                mediaUploadResult.Item = MediaManager.Creator.CreateFromFile(filePath, options);
                            }
                            finally
                            {
                                if (System.IO.File.Exists(filePath))
                                {
                                    System.IO.File.Delete(filePath);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error($"[CustomMediaUploader] Error trying to save {lastEntry?.FullName} from {this.File.FileName}", ex, this);
            }
            finally
            {
                FileUtil.Delete(str);
            }
        }
    }
}