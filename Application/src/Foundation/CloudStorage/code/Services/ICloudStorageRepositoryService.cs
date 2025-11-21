using Azure.Storage.Blobs.Models;
using System.IO;

namespace BG.Foundation.CloudStorage.Services
{
    public interface ICloudStorageRepositoryService
    {
        bool ConnectContainer(string containerName, bool useSecuredStorage = true);
        bool IsConnected();
        bool AddBlob(string blobStorageName, string fileLocation);
        bool AddBlob(string blobStorageName, Stream fileLocation);
        bool AddBlob(string blobStorageName, Stream fileStream, BlobUploadOptions optionsBlobUploadOptions);
        bool SetBlobAccessTier(string blobStorageName, AccessTier tier);
    }
}
