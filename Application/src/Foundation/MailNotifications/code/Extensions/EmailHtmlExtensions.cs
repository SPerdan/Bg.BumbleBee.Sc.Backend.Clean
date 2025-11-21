using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore;
using Sitecore.Links;
using System;

namespace BG.Foundation.MailNotifications.Extensions
{
    public static class EmailHtmlExtensions
    {
        public static void IncludeFullPathUrl(this string emailContent, out string resultEmailContent)
        {
            var sitecoreHostName = ItemExtensions.GetDomainUrlFromRoot();
            var contextSiteHostName = Context.Site.SiteInfo.Scheme + BumbleBeeScSettings.Constants.Paths.UrlSchemeSlashes + Context.Site.HostName;
            resultEmailContent = ExpandDynamicLinks(emailContent);

            if (!sitecoreHostName.Equals(contextSiteHostName, StringComparison.CurrentCultureIgnoreCase))
            {
                resultEmailContent = resultEmailContent.Replace(contextSiteHostName, sitecoreHostName);
            }
        }

        private static string ExpandDynamicLinks(string text)
        {
            LinkProvider.LinkParser linkParser = new LinkProvider.LinkParser();
            UrlOptions defaultUrlOptions = Sitecore.Links.LinkManager.GetDefaultUrlOptions();
            defaultUrlOptions.AlwaysIncludeServerUrl = true;
            return linkParser.ExpandDynamicLinks(text, defaultUrlOptions);
        }
    }
}