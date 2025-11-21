using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.PortalFeed.Models
{
    [ExcludeFromCodeCoverage]
    public class FtpClientInfo
    {
        public string HostName { get; set; }
        
        public string Password { get; set; }
        
        public string UserName { get; set; }

        public string UploadPath { get; set; } = string.Empty;
        
        public bool Secured { get; set; }

        public bool DebugMode { get; set; } = false;
        public string ItemName { get; set; }
    }
}