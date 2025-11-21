using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.Mvc.Helpers;
using System;
using System.Web;

namespace BG.Foundation.Forms.Extensions
{
    public static class HtmlHelpers
    {
        public static bool IsExperienceFormsEditMode(this SitecoreHelper helper)
        {
            return IsExperienceFormsEditMode();
        }

        public static bool IsExperienceFormsEditMode()
        {
            return Context.Request.QueryString[BumbleBeeScSettings.Constants.QueryStrings.FormMode] != null;
        }

        public static Item GetCurrentItemFromAjaxFormCall()
        {
            if (string.IsNullOrEmpty(HttpContext.Current.Request.Headers["Referer"]) ||
                string.IsNullOrEmpty(HttpContext.Current.Request.Headers["X-Requested-With"]) ||
                !HttpContext.Current.Request.Headers["X-Requested-With"].Equals("XMLHttpRequest"))
            {
                return null;
            }

            if (!string.IsNullOrEmpty(HttpContext.Current.Request.Params[Constants.SetParametersConstants.ContextItem]))
            {
                return Context.Site.Database.GetItem(new ShortID(HttpContext.Current.Request.Params[Constants.SetParametersConstants.ContextItem]).ToID());
            }

            var url = new Uri(HttpContext.Current.Request.Headers["Referer"]);
            var homePath = Context.Site.StartPath;

            if (!homePath.EndsWith("/"))
            {
                homePath += "/";
            }

            var item = GetItem(url.AbsolutePath, homePath); // get item based on the original URL
            if (item == null)
            {
                var itemPath = MainUtil.DecodeName(url.AbsolutePath);
                item = GetItem(itemPath, homePath); // get item based on Decoded URL 
            }

            return item;
        }

        private static Item GetItem(string url, string homePath)
        {
            string itemPath = Uri.UnescapeDataString(url);

            if (itemPath.StartsWith(Context.Site.VirtualFolder))
            {
                itemPath = itemPath.Remove(0, Context.Site.VirtualFolder.Length);
            }

            return Context.Site.Database.GetItem(homePath + itemPath);
        }
    }
}