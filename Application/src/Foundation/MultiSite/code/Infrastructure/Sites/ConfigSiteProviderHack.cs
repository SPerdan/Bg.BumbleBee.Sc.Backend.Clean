using Sitecore.Configuration;
using Sitecore.Sites;

namespace BG.Foundation.Multisite.Infrastructure.Sites
{
    public class ConfigSiteProviderHack : ConfigSiteProvider
    {
        public override Site GetSite(string siteName)
        {
            var site = base.GetSite(siteName);
            if (site == null && Factory.GetSite(siteName) != null)
                site = new Site(siteName);
            return site;
        }
    }
}