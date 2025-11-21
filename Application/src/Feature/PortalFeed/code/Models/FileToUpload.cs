using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.PortalFeed.Models
{
    [ExcludeFromCodeCoverage]
    public class FileToUpload
    {
        public string FileName { get; set; }
        
        public string LocalFilePath { get; set; }
    }
}