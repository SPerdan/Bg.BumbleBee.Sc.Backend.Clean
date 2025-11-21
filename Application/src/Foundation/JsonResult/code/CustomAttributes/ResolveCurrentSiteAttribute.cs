using BG.Foundation.BumbleBeeScSettings;
using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BG.Foundation.JsonResults.CustomAttributes
{
    public class ResolveCurrentSiteAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var siteInfoList = Sitecore.Configuration.Factory.GetSiteInfoList();
            if (filterContext.HttpContext.Request.UrlReferrer == null)
            {
                return;
            }

            var queryParams = HttpUtility.ParseQueryString(filterContext.HttpContext.Request.UrlReferrer.Query);
            var siteName = queryParams[Constants.SitecoreTerms.SiteNameQueryString];
            if (string.IsNullOrWhiteSpace(siteName))
            {
                return;
            }

            var siteInfo = siteInfoList.FirstOrDefault(si => string.Equals(si.Name, siteName, StringComparison.CurrentCultureIgnoreCase));
            if (siteInfo != null)
            {
                Sitecore.Context.SetActiveSite(siteInfo.Name);
            }
        }
    }
};