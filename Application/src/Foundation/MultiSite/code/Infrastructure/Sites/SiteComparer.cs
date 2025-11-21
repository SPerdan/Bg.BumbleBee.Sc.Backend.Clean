using Sitecore.Diagnostics;
using Sitecore.Web;
using System.Collections.Generic;

namespace BG.Foundation.Multisite.Infrastructure.Sites
{
    public class SiteComparer : IComparer<SiteInfo>
    {
        public int Compare(SiteInfo x, SiteInfo y)
        {
            var compareValue = (x != null && MultiSitesManager.SitesOrders[x.Name] != null 
                ? (int)MultiSitesManager.SitesOrders[x.Name] 
                : int.MaxValue) - (y != null && MultiSitesManager.SitesOrders[y.Name] != null 
                    ? (int)MultiSitesManager.SitesOrders[y.Name] 
                    : int.MaxValue);
            
            return compareValue;
        }
    }
}