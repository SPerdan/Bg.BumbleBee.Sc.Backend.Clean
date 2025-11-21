using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.BumbleBeeScSettings.Models
{
    [ExcludeFromCodeCoverage]
    public class ImageMetaData : Image
    {
        public string MimeType { get; set; }
        public string Extension { get; set; }
        public string Size { get; set; }
    }
}