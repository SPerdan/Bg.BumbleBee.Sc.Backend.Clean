using Sitecore.Data.Items;

namespace BG.Foundation.BumbleBeeScSettings.Models
{
    public class CustomMediaUploadResult
    {
        public Item Item { get; internal set; }
        public string Path { get; internal set; }
        public string ValidMediaPath { get; internal set; }
    }
}