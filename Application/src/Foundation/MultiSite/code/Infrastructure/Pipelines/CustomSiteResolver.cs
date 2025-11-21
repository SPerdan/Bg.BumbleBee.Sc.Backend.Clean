using BG.Foundation.BumbleBeeScSettings;
using Sitecore.Abstractions;
using Sitecore.Data.Items;
using Sitecore.Pipelines.HttpRequest;
using Sitecore.Web;
using System;
using System.Linq;
using Sitecore.Diagnostics;

namespace BG.Foundation.Multisite.Infrastructure.Pipelines
{
    public class CustomSiteResolver : Sitecore.Pipelines.PreAuthenticateRequest.SiteResolver
    {
        public CustomSiteResolver(BaseSiteContextFactory siteContextFactory, BaseSettings settings) : base(siteContextFactory, settings)
        {
        }

        public override void Process(HttpRequestArgs args)
        {
            var currentSiteContext = ResolveSiteContext(args);

            if (Sitecore.Context.PageMode.IsPreview || Sitecore.Context.PageMode.IsExperienceEditor)
            {
                if (HttpContext.Request.QueryString[Constants.SitecoreTerms.ItemIdQueryString] == null)
                {
                    return;
                }

                var db = Sitecore.Context.Database;
                var item = db?.SelectSingleItem(HttpContext.Request.QueryString[Constants.SitecoreTerms.ItemIdQueryString]);
                if (item != null)
                {
                    var siteInfo = GetSiteInfo(item);
                    if (string.Equals(currentSiteContext.Name, siteInfo.Name,
                        StringComparison.CurrentCultureIgnoreCase))
                    {
                        return;
                    }

                    var siteContext = SiteContextFactory.GetSiteContext(siteInfo.Name);
                    Sitecore.Context.Site = siteContext;

                    // Update url path
                    var url = HttpContext.Request.Url.PathAndQuery;
                    var currentSiteValue = HttpContext.Request.QueryString[Constants.SitecoreTerms.SiteNameQueryString];
                    var newUrl = url.Replace(Constants.SitecoreTerms.SiteNameQueryString + "=" + currentSiteValue, Constants.SitecoreTerms.SiteNameQueryString + "=" + siteInfo.Name);
                    HttpContext.Response.Redirect(newUrl);
                }
            }
        }

        private static SiteInfo GetSiteInfo(Item item)
        {
            var siteInfoList = Sitecore.Configuration.Factory.GetSiteInfoList();

            return siteInfoList.FirstOrDefault(info => !info.Name.Equals(Constants.SiteData.PreviewSiteName) && item.Paths.FullPath.StartsWith(info.RootPath + info.StartItem, StringComparison.InvariantCultureIgnoreCase) && !string.IsNullOrWhiteSpace(info.RootPath) && !string.IsNullOrWhiteSpace(info.StartItem));
        }
    }
}