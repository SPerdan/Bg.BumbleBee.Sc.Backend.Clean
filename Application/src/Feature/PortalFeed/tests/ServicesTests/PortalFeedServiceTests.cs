using BG.Feature.PortalFeed.Models;
using BG.Feature.PortalFeed.Repositories;
using BG.Feature.PortalFeed.Services;
using NSubstitute;
using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using System;
using System.Collections.Generic;
using System.IO;
using Xunit;
using Assert = Xunit.Assert;

namespace BG.Feature.PortalFeed.Tests.ServicesTests
{
    public class PortalFeedServiceTests : IDisposable
    {
        private readonly Db _db;
        private readonly PortalFeedService _portalFeedService;
        private readonly IPortalFeedRepository _substitutePortalFeedRepository;
        private const string MediaZipFullPath = "../../upload/test.zip";
        private readonly FileToUpload _fileToUpload;

        public PortalFeedServiceTests()
        {
            _db = new Db();
            _substitutePortalFeedRepository = Substitute.For<IPortalFeedRepository>();
            _portalFeedService = new PortalFeedService(_substitutePortalFeedRepository);
            _fileToUpload = new FileToUpload()
            {
                FileName = "test",
                LocalFilePath = "c:/test"
            };
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            // clean up code
            if (!disposing || _db == null)
            {
                return;
            }
            _db.Dispose();
        }

        [Fact]
        public void UploadFiles_Default_NoClients()
        {
            var clients = new List<FtpClientInfo>();
            _substitutePortalFeedRepository.GetFtpClients().Returns(clients);
            var result = _portalFeedService.UploadFiles(new List<FileToUpload>());

            Assert.False(result);
        }

        [Fact]
        public void UploadFiles_Default_SecuredClient()
        {
            var clients = new List<FtpClientInfo>()
            {
                new FtpClientInfo()
                {
                    HostName = "test",
                    Password = "test",
                    Secured = true,
                    UploadPath = "",
                    UserName = "test"
                }
            };
            _substitutePortalFeedRepository.GetFtpClients().Returns(clients);
            var result = _portalFeedService.UploadFiles(new List<FileToUpload>() { _fileToUpload });

            Assert.False(result);
        }

        [Fact]
        public void UploadFiles_Default_NotSecuredClient()
        {
            var clients = new List<FtpClientInfo>()
            {
                new FtpClientInfo()
                {
                    HostName = "test",
                    Password = "test",
                    Secured = false,
                    UploadPath = "",
                    UserName = "test"
                }
            };
            _substitutePortalFeedRepository.GetFtpClients().Returns(clients);
            var result = _portalFeedService.UploadFiles(new List<FileToUpload>() { _fileToUpload });

            Assert.False(result);
        }

        [Fact]
        public void CreateMediaZipFile_Default_NoMediaItems()
        {
            var mediaFiles = new List<PortalFeedMedia>();
            var result = _portalFeedService.CreateMediaZipFile(mediaFiles, _db.Database, MediaZipFullPath);

            Assert.False(result);
        }

        [Fact]
        public void CreateMediaZipFile_Default_CreatesZip()
        {
            var dbItem = new DbItem("mediaItem", ID.NewID, TemplateIDs.Image);

            _db.Add(new DbItem("media library", new ID(), TemplateIDs.MediaFolder)
            {
                dbItem
            });

            var mediaItem = new MediaItem(_db.GetItem(dbItem.ID));

            var mediaFile = new PortalFeedMedia
            {
                MediaItem = mediaItem,
                Filename = "test.jpg"
            };

            var mediaFiles = new List<PortalFeedMedia> { mediaFile };
            var result = _portalFeedService.CreateMediaZipFile(mediaFiles, _db.Database, MediaZipFullPath);

            Assert.True(File.Exists(MediaZipFullPath));
            Assert.True(result);
        }
    }
}
