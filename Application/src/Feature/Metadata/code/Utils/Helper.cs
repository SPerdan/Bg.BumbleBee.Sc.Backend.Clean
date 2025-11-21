
using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.Metadata.Utils
{
    public static class Helper
    {
        public static Item GetRelatedPageForItem(Item item, ID relatedItemTemplate)
        {
            var linkedItems = GetItemReferralItems(item).ToList();

            return linkedItems.Any() ? linkedItems.FirstOrDefault(i => i.TemplateID == relatedItemTemplate) : null;
        }

        public static IEnumerable<Item> GetItemReferralItems(Item item)
        {
            if (item == null)
            {
                return new List<Item>();
            }

            // Get all items referring to the item
            var links = Globals.LinkDatabase.GetReferrers(item);

            // and filter the referrers - we don't need to include masters
            var result = links?.Where(link => link.SourceDatabaseName == Context.Database.Name)
                .Select(link => Context.Database.Items[link.SourceItemID])
                .Where(i => i != null && item.Name != Foundation.BumbleBeeScSettings.Constants.SitecoreTerms.StandardValue);

            return result;
        }
    }
}