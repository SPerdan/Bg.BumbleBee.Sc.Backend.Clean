using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Feature.Redirect;
using Sitecore;
using Sitecore.Configuration;
using Sitecore.Pipelines.HttpRequest;
using Sitecore.Web;
using System.Linq;

namespace BG.Project.BGWebsite.Pipelines
{
    public class HandleRequestError : HttpRequestProcessor
    {
        public override void Process(HttpRequestArgs args)
        {
            if (Context.Site == null ||
                Context.Database == null ||
                Context.Database.Name != Constants.SitecoreData.WebDatabase &&
                Context.Database.Name != Foundation.BumbleBeeScSettings.Constants.SitecoreTerms.Master)
            {
                return;
            }

            if (Context.Database.Name == Foundation.BumbleBeeScSettings.Constants.SitecoreTerms.Master && !Context.PageMode.IsNormal)
            {
                return;
            }

            //Skip the registered urls in IgnoreUrlPrefixes if they have search_api/ in route, as they are not managed by Sitecore
            var url = Context.HttpContext.Request.CurrentExecutionFilePath.Replace(Constants.ApiPaths.SearchApi, string.Empty);
            var accountsUrl = Context.HttpContext.Request.CurrentExecutionFilePath.Replace(Constants.ApiPaths.Api, string.Empty);

            if (Settings.IgnoreUrlPrefixes.Any(t => t.Equals(url.ToLower()) || t.Equals(accountsUrl.ToLower())))
            {
                return;
            }

            if (args.LocalPath == Constants.ApiPaths.FormBuilder
                || args.LocalPath.Contains(Constants.ApiPaths.SitecoreApi)
                || args.LocalPath.Contains(Constants.ApiPaths.ApiSitecore)
                || args.LocalPath.ToLower().Contains(Constants.ApiPaths.LayoutsSystem))
            {
                return;
            }

            if (Context.Item != null ||
                Context.Item == null &&
                !Context.User.IsAuthenticated &&
                args.PermissionDenied)
            {
                return;
            }

            // Redirect my-home attempted access
            var settingsPath = Settings.GetSetting(Constants.Redirect.GlobalSettings.Settings, Constants.Redirect.GlobalSettings.DefaultSettings);
            var globalSettingsItem = ItemExtensions.GetItemByPath(settingsPath, false);
            if (globalSettingsItem != null)
            {
                var domains = globalSettingsItem[Feature.Redirect.Templates.GlobalSettings.Fields.PortalDomains];
                if (domains != null && domains.Split(',').Contains(args.RequestUrl.Host))
                {
                    MyHomeAccessAttemptRedirect(args);
                }
            }

            var pageNotFound = ItemExtensions.GetItemByPath(
                                    Settings.GetSetting(Constants.SitecoreData.ItemNotFoundUrl,
                                    Constants.SitecoreData.DefaultPageNotFoundUrl)
                                );

            if (pageNotFound == null)
            {
                return;
            }

            args.ProcessorItem = pageNotFound;
            Context.Item = pageNotFound;
        }

        private static void MyHomeAccessAttemptRedirect(HttpRequestArgs args)
        {
            var myHomeLoginUrl = ItemExtensions.GetPageUrlFromReferencedItem(
                                    Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.MyHome,
                                    Foundation.BumbleBeeScSettings.Constants.Paths.SitePageUrlSettingsItem
                                );

            if (!string.IsNullOrEmpty(args.LocalPath) && args.LocalPath.Contains(myHomeLoginUrl) && args.LocalPath != myHomeLoginUrl)
            {
                if (Context.User.IsAuthenticated)
                {
                    var mhpRedirectAfterSignInUrl = ItemExtensions.GetPageUrlFromReferencedItem(
                                                        Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.MhpRedirectAfterSignIn,
                                                        Foundation.BumbleBeeScSettings.Constants.Paths.SitePageUrlSettingsItem
                                                    );

                    WebUtil.Redirect(mhpRedirectAfterSignInUrl, false);
                }
                else
                {
                    WebUtil.Redirect(myHomeLoginUrl, false);
                }
            }
        }
    }
}