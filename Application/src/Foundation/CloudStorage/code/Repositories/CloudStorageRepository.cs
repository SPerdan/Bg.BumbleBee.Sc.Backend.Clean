using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Sitecore.Diagnostics;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Threading.Tasks;

namespace BG.Foundation.CloudStorage.Repositories
{
    public class CloudStorageRepository : ICloudStorageRepository
    {
        private BlobContainerClient _containerClient;
        private string _containerName;
        private bool _connected { get; set; }

        private string GetConnectionString(bool useSecuredStorage)
        {
            if (useSecuredStorage)
            {
                return ConfigurationManager.ConnectionStrings[Constants.CloudStorageSettings.CloudStorageConnectionStringName].ConnectionString.Trim();
            }
            else
            {
                return ConfigurationManager.ConnectionStrings[Constants.CloudStorageSettings.NonSecureCloudStorageConnectionStringName].ConnectionString.Trim();
            }
        }

        public bool ConnectContainer(string containerName, bool useSecuredStorage = true)
        {
            _containerName = containerName.Trim();

            try
            {
                _containerClient = new BlobServiceClient(GetConnectionString(useSecuredStorage)).GetBlobContainerClient(_containerName);
                if (_containerClient.Exists())
                {
                    _connected = true;
                    Log.Info($"CloudStorageRepository.ConnectContainer() - Connected to container {_containerName}", this);
                }
                else
                {
                    _connected = false;
                    Log.Info($"CloudStorageRepository.ConnectContainer() - Container {_containerName} does not exist", this);
                }
            }
            catch (RequestFailedException ex)
            {
                _connected = false;
                Log.Error(ex.Message, ex, this);
            }

            return _connected;
        }

        public bool IsConnected()
        {
            return _connected;
        }

        public async Task<Response<BlobContentInfo>> AddBlobAsync(string storageFilePath, Stream blobInputStream)
        {
            using (blobInputStream)
            {
                Log.Info($"CloudStorageRepository.AddBlob() - Uploading file {storageFilePath}", this);
                return await _containerClient.UploadBlobAsync(storageFilePath, blobInputStream);
            }
        }

        public async Task<Response<BlobContentInfo>> AddBlobAsync(string storageFilePath, Stream blobInputStream,
            BlobUploadOptions optionsBlobUploadOptions)
        {
            using (blobInputStream)
            {
                Log.Info($"CloudStorageRepository.AddBlob() - Uploading file {storageFilePath}", this);
                BlobClient blobClient = _containerClient.GetBlobClient(storageFilePath);
                return await blobClient.UploadAsync(blobInputStream, optionsBlobUploadOptions);
            }
        }

        public Response<BlobContentInfo> AddBlob(string storageFilePath, Stream blobInputStream)
        {
            using (blobInputStream)
            {
                Log.Info($"CloudStorageRepository.AddBlob() - Uploading file {storageFilePath}", this);
                return _containerClient.UploadBlob(storageFilePath, blobInputStream);
            }
        }

        public Response<BlobContentInfo> AddBlob(string blobStorageName, Stream blobInputStream, BlobUploadOptions optionsBlobUploadOptions)
        {
            Log.Info($"CloudStorageRepository.AddBlobWithOptions() - Uploading file {blobStorageName}", this);
            BlobClient blobClient = _containerClient.GetBlobClient(blobStorageName);
            return blobClient.Upload(blobInputStream, optionsBlobUploadOptions);
        }

        public async Task<Azure.Response> SetBlobAccessTierAsync(string blobStorageName, AccessTier tier)
        {
            Log.Info($"CloudStorageRepository.SetBlobAccessTier() - Altering Access Tier for file {blobStorageName}", this);
            BlobClient blobUploadClient = _containerClient.GetBlobClient(blobStorageName);
            return await blobUploadClient.SetAccessTierAsync(tier);
        }

        public Azure.Response SetBlobAccessTier(string blobStorageName, AccessTier tier)
        {
            Log.Info($"CloudStorageRepository.SetBlobAccessTier() - Altering Access Tier for file {blobStorageName}", this);
            BlobClient blobUploadClient = _containerClient.GetBlobClient(blobStorageName);
            return blobUploadClient.SetAccessTier(tier);
        }

        public async Task<bool> DeleteBlob(string blobName)
        {
            Log.Info($"CloudStorageRepository.DeleteBlob() - Deleting file {blobName}", this);
            var blobClient = _containerClient.GetBlobClient(blobName);
            return await blobClient.DeleteIfExistsAsync();
        }

        public async Task<List<BlobContainerItem>> ListContainers(int? segmentSize, string prefix = null, bool useSecuredStorage = true)
        {
            var containerList = new List<BlobContainerItem>();

            try
            {

                var resultSegment = new BlobServiceClient(GetConnectionString(useSecuredStorage))
                    .GetBlobContainersAsync(BlobContainerTraits.Metadata, prefix, default)
                    .AsPages(default, segmentSize);

                var enumerator = resultSegment.GetAsyncEnumerator();

                while (await enumerator.MoveNextAsync())
                {
                    Page<BlobContainerItem> containerPage = enumerator.Current;

                    foreach (BlobContainerItem containerItem in containerPage.Values)
                    {
                        containerList.Add(containerItem);
                    }
                }

            }
            catch (RequestFailedException ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return containerList;
        }

        public async Task<List<BlobItem>> ListBlobs(int segmentSize = 0, string prefix = null)
        {
            List<BlobItem> returnData = new List<BlobItem>();

            try
            {
                // Call the listing operation and return pages of the specified size.
                var resultSegment = _containerClient.GetBlobsAsync(prefix: prefix).AsPages(default, segmentSize);
                var enumerator = resultSegment.GetAsyncEnumerator();

                // Enumerate the blobs returned for each page.
                while (await enumerator.MoveNextAsync())
                {
                    Page<BlobItem> blobPage = enumerator.Current;
                    foreach (BlobItem blobItem in blobPage.Values)
                    {
                        returnData.Add(blobItem);
                    }
                }
            }
            catch (RequestFailedException ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return returnData;
        }

    }
}