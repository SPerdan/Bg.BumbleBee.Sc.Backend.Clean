using Azure.Storage.Blobs.Models;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace BG.Foundation.CloudStorage.Repositories
{
    public interface ICloudStorageRepository
    {
        bool ConnectContainer(string containerName, bool useSecuredStorage = true);
        bool IsConnected();
        Task<Azure.Response<BlobContentInfo>> AddBlobAsync(string storageFilePath, Stream blobInputStream);

        Task<Azure.Response<BlobContentInfo>> AddBlobAsync(string storageFilePath, Stream blobInputStream,
            BlobUploadOptions optionsBlobUploadOptions);
        Azure.Response<BlobContentInfo> AddBlob(string storageFilePath, Stream blobInputStream);
        Azure.Response<BlobContentInfo> AddBlob(string blobStorageName, Stream blobInputStream, BlobUploadOptions optionsBlobUploadOptions);
        Task<Azure.Response> SetBlobAccessTierAsync(string blobStorageName, AccessTier tier);
        Azure.Response SetBlobAccessTier(string blobStorageName, AccessTier tier);
        Task<bool> DeleteBlob(string blobName);
        Task<List<BlobContainerItem>> ListContainers(int? segmentSize, string prefix = null, bool useSecuredStorage = true);
        Task<List<BlobItem>> ListBlobs(int segmentSize = 0, string prefix = null);
    }
}
