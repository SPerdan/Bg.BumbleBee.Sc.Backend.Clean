using BG.Feature.PortalFeed.Models;
using BG.Feature.PortalFeed.Repositories;
using BG.Foundation.Forms.Utils;
using Renci.SshNet;
using Sitecore.Configuration;
using Sitecore.Data;
using Sitecore.Diagnostics;
using Sitecore.IO;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Xml.Serialization;

namespace BG.Feature.PortalFeed.Services
{
    public class PortalFeedService : IPortalFeedService
    {
        private static readonly string PortalFeedLocalDebugFolderName = Settings.GetSetting(Feature.PortalFeed.Constants.SettingsItems.PortalFeedLocalDebugFolderName);
        private static readonly string PortalFeedLocalFolderName = Settings.GetSetting(Feature.PortalFeed.Constants.SettingsItems.PortalFeedLocalFolderName);

        private static string PortalFeedLocalFolder { get; } = FileUtil.MapPath(PortalFeedLocalFolderName);
        private static string AppDataDebugFolder { get; } = PortalFeedLocalFolder + PortalFeedLocalDebugFolderName;

        private readonly IPortalFeedRepository _portalFeedRepository;

        public PortalFeedService(IPortalFeedRepository portalFeedRepository)
        {
            _portalFeedRepository = portalFeedRepository;
        }       

        public bool UploadFiles(List<FileToUpload> files)
        {
            var clients = _portalFeedRepository.GetFtpClients();

            if (!clients.Any())
            {
                Log.Warn("Missing ftp clients!", this);
                return false;
            }

            var filesUploaded = false;

            foreach (var clientInfo in clients)
            {
                if (clientInfo.DebugMode)
                {
                    filesUploaded = CreatingXmlFile(AppDataDebugFolder, files);
                }
                else
                {
                    filesUploaded = clientInfo.Secured ? UploadWithSftp(clientInfo, files) : UploadWithFtp(clientInfo, files);
                    Log.Info($"Files are uploaded to: {clientInfo.ItemName}", this);
                }
            }

            return filesUploaded;
        }

        public bool CreateMediaZipFile(IList<PortalFeedMedia> mediaItems, Database db, string mediaZipFileFullPath)
        {
            if (!mediaItems.Any())
            {
                Log.Warn("No items to create zip archive!", this);
                return false;
            }

            if (File.Exists(mediaZipFileFullPath))
            {
                File.Delete(mediaZipFileFullPath);
            }

            using (var archive = ZipFile.Open(mediaZipFileFullPath, ZipArchiveMode.Create))
            {
                foreach (var feedItem in mediaItems)
                {
                    if (feedItem.MediaItem != null)
                    {
                        var mediaStream = feedItem.MediaItem.GetMediaStream();

                        var entry = archive.CreateEntry(feedItem.Filename, CompressionLevel.NoCompression);
                        using (var entryStream = entry.Open())
                        {
                            mediaStream?.CopyTo(entryStream);
                        }
                    }
                }
            }

            return true;
        }

        private bool UploadWithSftp(FtpClientInfo clientInfo, IEnumerable<FileToUpload> files)
        {
            var uploaded = false;

            using (var client = new SftpClient(clientInfo.HostName, clientInfo.UserName, clientInfo.Password))
            {
                try
                {
                    client.Connect();
                    foreach (var file in files)
                    {
                        var fileStream = File.ReadAllBytes(file.LocalFilePath);
                        var pathToUpload = clientInfo.UploadPath + Constants.SettingsItems.PathSeparator + file.FileName;
                        client.UploadFile(new MemoryStream(fileStream),
                            path: pathToUpload, canOverride: true, uploadCallback: null);
                    }

                    uploaded = true;
                }
                catch (Exception ex)
                {
                    Log.Error("There was an error uploading files for client " + clientInfo.HostName, ex, this);
                }
                finally
                {
                    client.Disconnect();
                }
            }

            return uploaded;
        }

        private bool UploadWithFtp(FtpClientInfo clientInfo, IEnumerable<FileToUpload> files)
        {
            var uploaded = false;
            using (var client = new WebClient())
            {
                try
                {
                    client.Credentials = new NetworkCredential(clientInfo.UserName, clientInfo.Password);
                    var address = Constants.SettingsItems.FtpHostPrefix + clientInfo.HostName;
                    if (!string.IsNullOrWhiteSpace(clientInfo.UploadPath))
                    {
                        address = address + Constants.SettingsItems.PathSeparator + clientInfo.UploadPath;
                    }
                    foreach (var file in files)
                    {
                        client.UploadFile(address + Constants.SettingsItems.PathSeparator + file.FileName, file.LocalFilePath);
                    }
                    uploaded = true;
                }
                catch (Exception ex)
                {
                    Log.Error("There was an error uploading files for client " + clientInfo.HostName, ex, this);
                }
            }

            return uploaded;
        }               

        public bool CreatingXmlFile(string fileToCopyPath, IEnumerable<FileToUpload> files)
        {
            foreach (var file in files)
            {
                if (File.Exists(file.LocalFilePath))
                {
                    if (!Directory.Exists(fileToCopyPath))
                    {
                        Directory.CreateDirectory(fileToCopyPath);
                    }
                    File.Copy(file.LocalFilePath, fileToCopyPath + file.FileName, true);
                }
            }

            return true;
        }
    }
}