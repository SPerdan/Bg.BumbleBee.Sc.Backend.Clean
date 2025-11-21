using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;

namespace BG.Foundation.BumbleBeeScSettings.Extensions
{
    public interface IMediaItemExtensions
    {
        string GetImageUrl(Item currentItem, ID fieldId);

        string GetImageAlt(Item currentItem, ID fieldId);

        MediaItem GetMediaItemForImageField(Item mediaItem, ID imageFieldId);
    }

    public class MediaItemExtensions : IMediaItemExtensions
    {
        public string GetImageUrl(Item currentItem, ID fieldId)
        {
            ImageField image = currentItem.Fields[fieldId];

            return image != null ? MediaItemHelper.GetMediaUrl(image.MediaItem) : null;
        }

        public string GetImageAlt(Item currentItem, ID fieldId)
        {
            ImageField image = currentItem.Fields[fieldId];

            return image?.Alt;
        }

        public MediaItem GetMediaItemForImageField(Item mediaItem, ID imageFieldId)
        {
            ImageField imageField = mediaItem.Fields[imageFieldId];

            return imageField?.MediaItem != null ? new MediaItem(imageField.MediaItem) : null;
        }
    }
}