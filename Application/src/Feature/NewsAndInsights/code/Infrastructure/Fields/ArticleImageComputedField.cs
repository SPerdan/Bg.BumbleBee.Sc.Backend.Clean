using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.Links;
using Sitecore.Resources.Media;
using Sitecore.Sites;

namespace BG.Feature.NewsAndInsights.Infrastructure.Fields
{
    public class ArticleImageComputedField : AbstractComputedIndexField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            Item item = (indexable as SitecoreIndexableItem);

            if (item != null && item.TemplateID == Templates.NewsArticle.ID)
            {
                ImageField image = item.Fields[Templates.NewsArticle.Fields.ImageRequired];

                if (image != null && image.MediaItem != null)
                {
                    var imageSize = image.MediaItem.Fields["Size"].Value;
                    var imageType = image.MediaItem.Fields["Mime Type"].Value;

                    var site = Sitecore.Configuration.Factory.GetSite(LinkManager.GetPreviewSiteContext(item).Name);

                    using (new SiteContextSwitcher(site))
                    {
                        var imageUrl = MediaItemHelper
                            .GetMediaUrl(image.MediaItem, new MediaUrlOptions { AlwaysIncludeServerUrl = false })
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