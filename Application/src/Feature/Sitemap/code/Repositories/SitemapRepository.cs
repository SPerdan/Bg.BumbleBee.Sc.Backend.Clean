using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.Sitemap.Repositories
{
    public class SitemapRepository : ISitemapRepository
    {
        public Item GetSitemapRootItem(Item currentRenderingItem)
        {
            var rootSource = currentRenderingItem.Fields[Templates.SitemapItem.Fields.SitemapRoot].Value;

            return string.IsNullOrWhiteSpace(rootSource) ? null : Context.Database.GetItem(rootSource);
        }

        public IEnumerable<Item> GetIndexSitemapItems(Item sitemaps)
        {
            LinkField generalSitemap = sitemaps.Fields[Templates.Sitemaps.Fields.GeneralSitemap];

            if (generalSitemap != null && generalSitemap.TargetID != ID.Null)
            {
                return sitemaps?.GetChildren().Where(i => i.TemplateID == Templates.SitemapItem.ID && i.ID != generalSitemap.TargetID);
            }

            return sitemaps?.GetChildren().Where(i => i.TemplateID == Templates.SitemapItem.ID);
        }
    }
}