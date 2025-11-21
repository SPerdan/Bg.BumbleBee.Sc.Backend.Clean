using BG.Feature.Sitemap.Models;
using Sitecore.Data.Items;
using System.Collections.Generic;

namespace BG.Feature.Sitemap.Services
{
    public interface ISitemapSearchService
    {
        IEnumerable<SitemapResult> SearchSitemapItems(Item sourceItem = null);
    }
}
