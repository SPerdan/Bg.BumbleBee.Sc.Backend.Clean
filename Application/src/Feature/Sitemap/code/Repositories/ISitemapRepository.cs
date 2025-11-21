using Sitecore.Data.Items;
using System.Collections.Generic;

namespace BG.Feature.Sitemap.Repositories
{
    public interface ISitemapRepository
    {
        Item GetSitemapRootItem(Item currentRenderingItem);

        IEnumerable<Item> GetIndexSitemapItems(Item sitemaps);
    }
}
