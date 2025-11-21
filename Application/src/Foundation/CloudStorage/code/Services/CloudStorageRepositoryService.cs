using Azure.Storage.Blobs.Models;
using BG.Foundation.CloudStorage.Repositories;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;
using System.IO;

namespace BG.Foundation.CloudStorage.Services
{
    public class CloudStorageRepositoryService : ICloudStorageRepositoryService
    {
        private readonly ICloudStorageRepository _cloudStorageRepository;

        public CloudStorageRepositoryService(ICloudStorageRepository blobStorageRepository)
        {
            _cloudStorageRepository = blobStorageRepository;
        }

        public bool ConnectContainer(string containerName, bool useSecuredStorage = true)
        {
            var containerNameClean = containerName.Trim();

            if (string.IsNullOrWhiteSpace(containerNameClean))
            {
                return false;
            }

            return _cloudStorageRepository.ConnectContainer(containerNameClean, useSecuredStorage);
        }

        public List<BlobContainerItem> ListContainers(int? segmentSize, string prefix = null)
        {
            return _cloudStorageRepository.ListContainers(segmentSize, prefix).Result;
        }

        public bool IsConnected()
        {
            return _cloudStorageRepository.IsConnected();
        }

        public bool AddBlob(string blobStorageName, string fileLocation)
        {
            var returnValue = false;

            if (!string.IsNullOrWhiteSpace(blobStorageName) && !string.IsNullOrWhiteSpace(fileLocation) && IsConnected())
            {
                using (MemoryStream stream = new MemoryStream(File.ReadAllBytes(fileLocation)))
                {
                    try
                    {
                        _cloudStorageRepository.AddBlob(blobStorageName, stream);
                        returnValue = true;
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex.Message, ex, this);
                    }
                }
            }

            return returnValue;
        }

        public bool AddBlob(string blobStorageName, Stream fileLocation)
        {
            var returnValue = false;

            if (!string.IsNullOrWhiteSpace(blobStorageName) && fileLocation != null && IsConnected())
            {
                using (Stream stream = fileLocation)
                {
                    try
                    {
                        _cloudStorageRepository.AddBlob(blobStorageName, stream);
                        returnValue = true;
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex.Message, ex, this);
                    }
                }
            }

            return returnValue;
        }

        public bool AddBlob(string blobStorageName, Stream fileStream, BlobUploadOptions optionsBlobUploadOptions)
        {
            var returnValue = false;

            if (!string.IsNullOrWhiteSpace(blobStorageName) && fileStream != null && IsConnected())
            {
                using (Stream stream = fileStream)
                {
                    try
                    {
                        _cloudStorageRepository.AddBlob(blobStorageName, stream, optionsBlobUploadOptions);
                        returnValue = true;
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex.Message, ex, this);
                    }
                }
            }

            return returnValue;
        }

        public bool SetBlobAccessTier(string blobStorageName, AccessTier tier)
        {
            var returnValue = false;

            if (!string.IsNullOrWhiteSpace(blobStorageName) && IsConnected())
            {
                try
                {
                    _cloudStorageRepository.SetBlobAccessTier(blobStorageName, tier);
                    returnValue = true;
                }
                catch (Exception ex)
                {
                    Log.Error(ex.Message, ex, this);
                }
            }

            return returnValue;
        }

    }
}