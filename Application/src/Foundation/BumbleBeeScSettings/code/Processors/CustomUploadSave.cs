using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.BumbleBeeScSettings.Models;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.IO;
using Sitecore.Pipelines.Upload;
using Sitecore.SecurityModel;
using Sitecore.Web;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.IO.Compression;
using System.Web;

namespace BG.Foundation.BumbleBeeScSettings.Processors
{
    [ExcludeFromCodeCoverage]
    public class CustomUploadSave : UploadProcessor
    {
        /// <summary>
        /// Runs the processor.
        /// </summary>
        /// <param name="args">The arguments.</param>
        /// <exception cref="T:System.Exception"><c>Exception</c>.</exception>
        public void Process(UploadArgs args)
        {
            Assert.ArgumentNotNull(args, nameof(args));

            for (int i = 0; i < args.Files.Count; i++)
            {
                HttpPostedFile item = args.Files[i];

                if (!string.IsNullOrEmpty(item.FileName))
                {
                    try
                    {
                        bool flag = IsUnpack(args, item);

                        if (!args.FileOnly)
                        {
                            UploadMedia(item, flag, args);
                        }
                        else if (!flag)
                        {
                            string file = this.UploadToFile(args, item);

                            if (i == 0)
                            {
                                args.Properties["filename"] = FileHandle.GetFileHandle(file);
                            }
                        }
                        else
                        {
                            UnpackToFile(args, item);
                        }
                    }
                    catch (Exception exception1)
                    {
                        Exception exception = exception1;
                        Log.Error(string.Concat("Could not save posted file: ", item.FileName), exception, this);
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Processes the item.
        /// </summary>
        /// <param name="args">The arguments.</param>
        /// <param name="mediaItem">The media item.</param>
        /// <param name="path">The path.</param>
        private void ProcessItem(UploadArgs args, MediaItem mediaItem, string path)
        {
            Assert.ArgumentNotNull(args, nameof(args));
            Assert.ArgumentNotNull(mediaItem, nameof(mediaItem));
            Assert.ArgumentNotNull(path, nameof(path));

            if (args.Destination != UploadDestination.Database)
            {
                Log.Info(string.Concat("Media Item has been uploaded to file system: ", path), this);
            }
            else
            {
                Log.Info(string.Concat("Media Item has been uploaded to database: ", path), this);
            }

            args.UploadedItems.Add(mediaItem.InnerItem);
        }

        /// <summary>
        /// Unpacks to file.
        /// </summary>
        /// <param name="args">The arguments.</param>
        /// <param name="file">The file.</param>
        private static void UnpackToFile(UploadArgs args, HttpPostedFile file)
        {
            Assert.ArgumentNotNull(args, nameof(args));
            Assert.ArgumentNotNull(file, nameof(file));
            string str = FileUtil.MapPath(TempFolder.GetFilename("temp.zip"));
            file.SaveAs(str);

            using (var archive = new ZipArchive(file.InputStream, ZipArchiveMode.Read))
            {
                foreach (ZipArchiveEntry entry in archive.GetEntriesWithoutMacOsXDirectoryItems())
                {
                    string uniqueFilename = FileUtil.MakePath(args.Folder, entry.Name, '\\');

                    if (entry.GetIsDirectory())
                    {
                        Directory.CreateDirectory(uniqueFilename);
                    }
                    else
                    {
                        if (!args.Overwrite)
                        {
                            uniqueFilename = FileUtil.GetUniqueFilename(uniqueFilename);
                        }

                        Directory.CreateDirectory(Path.GetDirectoryName(uniqueFilename));

                        lock (FileUtil.GetFileLock(uniqueFilename))
                        {
                            FileUtil.CreateFile(uniqueFilename, entry.Open(), true);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Uploads to file.
        /// </summary>
        /// <param name="args">The arguments.</param>
        /// <param name="file">The file.</param>
        /// <returns>The name of the uploaded file</returns>
        private string UploadToFile(UploadArgs args, HttpPostedFile file)
        {
            Assert.ArgumentNotNull(args, nameof(args));
            Assert.ArgumentNotNull(file, nameof(file));
            string uniqueFilename = FileUtil.MakePath(args.Folder, Path.GetFileName(file.FileName), '\\');

            if (!args.Overwrite)
            {
                uniqueFilename = FileUtil.GetUniqueFilename(uniqueFilename);
            }

            file.SaveAs(uniqueFilename);
            Log.Info(string.Concat("File has been uploaded: ", uniqueFilename), this);

            return Assert.ResultNotNull(uniqueFilename);
        }

        private void UploadMedia(HttpPostedFile item, bool flag, UploadArgs args)
        {
            List<CustomMediaUploadResult> mediaUploadResults;

            var mediaUploader = new CustomMediaUploader
            {
                File = item,
                Unpack = flag,
                Folder = args.Folder,
                Versioned = args.Versioned,
                Language = args.Language,
                AlternateText = args.GetFileParameter(item.FileName, "alt"),
                Overwrite = args.Overwrite,
                FileBased = args.Destination == UploadDestination.File
            };

            using (new SecurityDisabler())
            {
                mediaUploadResults = mediaUploader.SafeUpload();
            }

            string[] fileName = { item.FileName };
            Log.Audit(this, "Upload: {0}", fileName);

            foreach (CustomMediaUploadResult mediaUploadResult in mediaUploadResults)
            {
                this.ProcessItem(args, mediaUploadResult.Item, mediaUploadResult.Path);
            }
        }
    }
}