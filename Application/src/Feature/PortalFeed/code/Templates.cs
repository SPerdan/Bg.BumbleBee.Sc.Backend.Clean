using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.PortalFeed
{
    [ExcludeFromCodeCoverage]
    public static class Templates
    {
        public static class FtpClientItem
        {
            public static readonly ID ID = new ID("{A3B730DF-A5A2-4787-863A-EB4FE49178D5}");

            public static class Fields
            {
                public static readonly ID Host = new ID("{A5AE5DA1-573C-4D13-86A2-B6D568776261}");

                public static readonly ID UserName = new ID("{C0938072-C674-47AC-A0B3-01F9BB645E5F}");

                public static readonly ID Password = new ID("{D9373815-FC78-47AE-8E54-A8C06C0406EE}");

                public static readonly ID UploadPath = new ID("{916036F7-2976-4432-9146-D820EA793A7D}");

                public static readonly ID Secured = new ID("{67007B50-1F43-4D05-81F3-BCEC6D1D58C9}");

                public static readonly ID DebugMode = new ID("{0D7920DB-639A-45DF-B92A-A10B3E0F8351}");
            }
        }
    }
}