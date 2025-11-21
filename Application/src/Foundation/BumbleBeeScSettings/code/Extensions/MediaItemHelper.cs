using BG.Foundation.BumbleBeeScSettings.Models;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.Resources.Media;
using System.IO;
using System.Text;
using System.Xml.Linq;

namespace BG.Foundation.BumbleBeeScSettings.Extensions
{
    public static class MediaItemHelper
    {
        public static string GetMediaUrl(MediaItem item, MediaUrlOptions options = null)
        {
            if (item == null)
            {
                return null;
            }

            var mediaUrl = options == null ? MediaManager.GetMediaUrl(item) : MediaManager.GetMediaUrl(item, options);

            if (mediaUrl != null)
            {
                return HashingUtils.ProtectAssetUrl(ReplaceSpaceWithHyphen(mediaUrl));
            }

            return null;
        }

        public static Image GetImageData(Item item, ID fieldId)
        {
            var mediaModel = new Image();
            ImageField image = item.Fields[fieldId];

            if (image != null)
            {
                mediaModel.Alt = image.Alt;
                mediaModel.Path = GetMediaUrl(image.MediaItem);
            }

            return mediaModel;
        }

        public static ImageMetaData GetImageMetaData(Item item, ID fieldId)
        {
            var mediaModel = new ImageMetaData();
            ImageField image = item.Fields[fieldId];

            if (image != null)
            {
                mediaModel.Alt = image.Alt.Trim();
                mediaModel.Path = GetMediaUrl(image.MediaItem).Trim();
                mediaModel.MimeType = image.MediaItem.Fields["Mime Type"]?.Value.Trim();
                mediaModel.Extension = image.MediaItem.Fields["Extension"]?.Value.Trim();
                mediaModel.Size = image.MediaItem.Fields["Size"]?.Value.Trim();
            }

            return mediaModel;
        }

        public static string GetImageFieldUrl(Field field, bool ensureUrlPrefix, MediaUrlOptions mediaOption = null)
        {
            ImageField imageField = field;

            if (imageField?.MediaItem == null)
            {
                return string.Empty;
            }

            var image = new MediaItem(imageField.MediaItem);

            if (ensureUrlPrefix)
            {
                string src = Sitecore.StringUtil.EnsurePrefix('/', MediaManager.GetMediaUrl(image, mediaOption));

                return src;
            }

            return MediaManager.GetMediaUrl(image, mediaOption);
        }

        public static string GetSVGImageData(Item item, ID fieldId)
        {
            var result = string.Empty;
            ImageField image = item.Fields[fieldId];

            using (StreamReader reader = new StreamReader(MediaManager.GetMedia(image.MediaItem).GetStream().Stream, Encoding.UTF8))
            {
                result = reader.ReadToEnd();
            }

            var svgImageDoc = XDocument.Parse(result);

            if (svgImageDoc.Document?.Root != null)
            {
                result = svgImageDoc.ToString();
            }

            return result;
        }

        public static bool InheritsFrom(Item item, ID templateId) => item.IsDerived(templateId);

        private static string ReplaceSpaceWithHyphen(string str)
        {
            if (str != null)
            {
                return str.Replace(" ", "-");
            }
            else
            {
                return string.Empty;
            }
        }
    }
}