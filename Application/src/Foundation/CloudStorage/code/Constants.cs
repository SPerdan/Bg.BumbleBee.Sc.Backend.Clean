using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.CloudStorage
{
    [ExcludeFromCodeCoverage]
    public static class Constants
    {
        public static class CloudStorageSettings
        {
            public const string CloudStorageConnectionStringName = "azure.storage";
            public const string NonSecureCloudStorageConnectionStringName = "azure.storage.nonsecure";
        }
    }
}