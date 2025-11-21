using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data.Items;
using Sitecore.Links;
using Sitecore.Sites;

namespace BG.Foundation.AzureSearch.Infrastructure.Fields
{
    public class GetItemFullUrl : AbstractComputedIndexField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            Item item = (indexable as SitecoreIndexableItem);

            if (item == null)
            {
                return null;
            }

            var site = Sitecore.Configuration.Factory.GetSite(LinkManager.GetPreviewSiteContext(item).Name);

            using (new SiteContextSwitcher(site))
            {
                return BumbleBeeScSettings.Extensions.ItemExtensions.GetItemRelativePath(item);
            }
        }
    }
}