using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.PortalFeed
{
    [ExcludeFromCodeCoverage]
    public static class Constants
    {
        public static class SettingsItems
        {
            public const string FtpClientsPath = "FtpClientsPath";
            public const string FtpHostPrefix = "ftp://";
            public const string PathSeparator = "/";

            public const string MediaZipFileName = "MediaZipFileName";
            public const string XmlFileName = "XmlFileName";
            public const string XmlFeedName = "XmlFeedName";
            public const string XmlFeedVersion = "XmlFeedVersion";
            public const string MaximumNumberOfImagesPerDevelopment = "MaximumNumberOfImagesPerDevelopment";
            public const string PortalFeedLocalFolderName = "PortalFeedLocalFolderName";
            public const string PortalFeedLocalDebugFolderName = "PortalFeedLocalDebugFolderName";
        }
    }
}