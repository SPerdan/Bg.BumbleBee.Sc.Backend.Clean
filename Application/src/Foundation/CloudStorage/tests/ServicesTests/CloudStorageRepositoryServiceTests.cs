using Azure;
using Azure.Storage.Blobs.Models;
using BG.Foundation.CloudStorage.Repositories;
using BG.Foundation.CloudStorage.Services;
using NSubstitute;
using System;
using System.Dynamic;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace BG.Foundation.AzureSearch.Tests.ServicesTests
{
    public class CloudStorageRepositoryServiceTests
    {
        private readonly ICloudStorageRepositoryService _cloudStorageRepositoryService;
        private readonly ICloudStorageRepository _substituteCloudStorageRepository;

        private readonly string _fileName = "dummyFile.txt";
        private readonly string _blobStorageName = @"20220202\dummyFile.txt";
        private readonly string _embeddedResourcesNamespace = "BG.Foundation.CloudStorage.Tests.EmbeddedResources";
        private string ResourceName => $"{_embeddedResourcesNamespace}.{_fileName}";


        public CloudStorageRepositoryServiceTests()
        {
            _substituteCloudStorageRepository = Substitute.For<ICloudStorageRepository>();
            _cloudStorageRepositoryService = new CloudStorageRepositoryService(_substituteCloudStorageRepository);
        }

        [Fact]
        public void ConnectContainer_EmptyContainerName_ReturnsFalseConnectionState()
        {
            // Arrange

            // Act
            _cloudStorageRepositoryService.ConnectContainer(" ", true);

            // Assert
            Assert.False(_substituteCloudStorageRepository.IsConnected());
        }

        [Fact]
        public void AddBlob_Default_SuccessfulUpload()
        {
            // Arrange
            Response<BlobContentInfo> returnObject = GetDummyResponseBlobContentInfo();

            _substituteCloudStorageRepository.IsConnected().Returns(true);
            _substituteCloudStorageRepository.AddBlob(default, default).ReturnsForAnyArgs(returnObject);
            var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ResourceName);

            // Act
            var result = _cloudStorageRepositoryService.AddBlob(_blobStorageName, stream);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void AddBlob_ErrorOccurs_FailedUpload()
        {
            // Arrange
            _substituteCloudStorageRepository.IsConnected().Returns(true);
            _substituteCloudStorageRepository.AddBlob(default, default).ReturnsForAnyArgs(x => throw new Exception());

            var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ResourceName);

            // Act
            var result = _cloudStorageRepositoryService.AddBlob(_blobStorageName, stream);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void AddBlob_EmptyValues_ReturnsFalse()
        {
            // Arrange
            var blobStorageObjectName = " ";
            var fileLocation = " ";
            _substituteCloudStorageRepository.IsConnected().Returns(false);

            // Act
            var result = _cloudStorageRepositoryService.AddBlob(blobStorageObjectName, fileLocation);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void AddBlob_NoConnection_ReturnsFalse()
        {
            // Arrange
            var blobStorageObjectName = "blobStorageObjectName";
            var fileLocation = "fileLocation";
            _substituteCloudStorageRepository.IsConnected().Returns(false);

            // Act
            var result = _cloudStorageRepositoryService.AddBlob(blobStorageObjectName, fileLocation);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void SetBlobAccessTier_Default_SuccessfulAction()
        {
            // Arrange
            Response returnObject = GetDummyResponse();
            _substituteCloudStorageRepository.IsConnected().Returns(true);
            _substituteCloudStorageRepository.SetBlobAccessTier(default, default).ReturnsForAnyArgs(returnObject);
            var blobStorageObjectName = "blobStorageObjectName";

            // Act
            var result = _cloudStorageRepositoryService.SetBlobAccessTier(blobStorageObjectName, AccessTier.Cool);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void SetBlobAccessTier_EmptyValues_ReturnsFalse()
        {
            // Arrange
            Response returnObject = GetDummyResponse();
            _substituteCloudStorageRepository.IsConnected().Returns(true);
            _substituteCloudStorageRepository.SetBlobAccessTier(default, default).ReturnsForAnyArgs(returnObject);

            // Act
            var result = _cloudStorageRepositoryService.SetBlobAccessTier(" ", " ");

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void SetBlobAccessTier_NoConnection_ReturnsFalse()
        {
            // Arrange
            _substituteCloudStorageRepository.IsConnected().Returns(false);
            var blobStorageObjectName = "blobStorageObjectName";

            // Act
            var result = _cloudStorageRepositoryService.SetBlobAccessTier(blobStorageObjectName, AccessTier.Cool);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void SetBlobAccessTier_ErrorOccurs_ReturnsFalse()
        {
            // Arrange
            _substituteCloudStorageRepository.IsConnected().Returns(true);
            _substituteCloudStorageRepository.SetBlobAccessTier(default, default).ReturnsForAnyArgs(x => throw new Exception());
            var blobStorageObjectName = "blobStorageObjectName";

            // Act
            var result = _cloudStorageRepositoryService.SetBlobAccessTier(blobStorageObjectName, AccessTier.Cool);

            // Assert
            Assert.False(result);
        }


        /*
            Supporting functions
        */
        private static Response<BlobContentInfo> GetDummyResponseBlobContentInfo()
        {
            var rep = Substitute.For<Response>();
            var response = Response.FromValue<BlobContentInfo>(Substitute.For<BlobContentInfo>(), rep);
            return response;
        }

        private static Response GetDummyResponse()
        {
            var response = Substitute.For<Response>();
            return response;
        }

    }
}
