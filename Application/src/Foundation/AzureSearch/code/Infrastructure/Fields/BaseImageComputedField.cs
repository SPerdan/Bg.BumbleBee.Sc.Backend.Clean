using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.Links;
using Sitecore.Resources.Media;
using Sitecore.Sites;

namespace BG.Foundation.AzureSearch.Infrastructure.Fields
{
    public class BaseImageComputedField : AbstractComputedIndexField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            Item item = (indexable as SitecoreIndexableItem);

            if (item != null && item.TemplateID == Templates.InspirationArticle.ID)
            {
                ImageField singleImage = item.Fields[BG.Foundation.BaseTemplates.Templates.Base.SingleImage];

                if (singleImage != null && singleImage.MediaItem != null)
                {
                    var imageSize = singleImage.MediaItem.Fields["Size"].Value;
                    var imageType = singleImage.MediaItem.Fields["Mime Type"].Value;

                    var site = Sitecore.Configuration.Factory.GetSite(LinkManager.GetPreviewSiteContext(item).Name);

                    using (new SiteContextSwitcher(site))
                    {
                        var imageUrl = MediaItemHelper
                                                        .GetMediaUrl(singleImage.MediaItem, new MediaUrlOptions { AlwaysIncludeServerUrl = false })
                                                        ?.Replace(" ", "-");

                        var finalValue = imageUrl + "|" + imageType + "|" + imageSize;
                        return finalValue;
                    }
                }
            }

            return null;
        }
    }
}