using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.QueryStringsManager.Utils;
using Sitecore;
using Sitecore.Data.Fields;
using Sitecore.Pipelines.HttpRequest;
using Sitecore.Text;
using Sitecore.Web;
using System.Web;

namespace BG.Project.BGWebsite.Pipelines
{
    public class MyHomeMyHomePlusAuthentication : HttpRequestProcessor
    {
        public override void Process(HttpRequestArgs args)
        {
            if (Context.Site == null || Context.Database == null)
            {
                return;
            }

            // If C360 not available, log users out if they try to access "my-home"
            CheckC360Availability();

            var previewQs = QueryStringsHelper.RequestQueryString(WebsiteQueryStrings.PreviewDevice.Description());
            if (!string.IsNullOrWhiteSpace(previewQs))
            {
                if (MachineHelper.MachineIsContentManagement())
                {
                    //if we are here, it means that an Admin Plus Preview page was called from ContentManagement machine.
                    return;
                }

                var homePageUrl = ItemExtensions.GetHomeItemByPath()?.Url();
                WebUtil.Redirect(homePageUrl, false);
            }

            if ((Context.Site.Name.Equals(Foundation.BumbleBeeScSettings.Constants.SiteData.SiteName) ||
                 Context.Site.Name.Equals(Foundation.BumbleBeeScSettings.Constants.SiteData.PreviewSiteName))
                 && args.PermissionDenied)
            {
                if (Context.User.IsAuthenticated)
                {
                    var dashboardPageUrl = ItemExtensions.GetPageUrlFromReferencedItem(
                                                    Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterAccessRestriction,
                                                    Foundation.BumbleBeeScSettings.Constants.Paths.SitePageUrlSettingsItem
                                                );

                    WebUtil.Redirect(dashboardPageUrl, false);
                }
                else
                {
                    var urlString = new UrlString(Context.Site.LoginPage);

                    var absolutePath = HttpContext.Current.Request.Url.PathAndQuery;
                    if (!string.IsNullOrEmpty(absolutePath))
                    {
                        urlString[WebsiteQueryStrings.ReturnUrl.Description()] = absolutePath;
                    }

                    WebUtil.Redirect(urlString.ToString(), false);
                }
            }
        }

        private static void CheckC360Availability()
        {
            if (Context.Database.Name == Foundation.BumbleBeeScSettings.Constants.SitecoreTerms.Web && Context.User.IsAuthenticated)
            {
                var myHomePage = Context.Database.GetItem(Sitecore.Configuration.Settings.GetSetting(BG.Feature.MyHomePlus.Constants.SettingsItems.MyHomeItemPath));
                var C360Available = ((CheckboxField)myHomePage?.Fields[BG.Foundation.BaseTemplates.Templates.MyHomePage.Fields.C360Available])?.Checked;

                if (myHomePage != null && (!C360Available ?? false)
                    && HttpContext.Current.Request.RawUrl.Contains(BG.Feature.MyHome.Constants.MyHomePage.MyHomePageNode))
                {
                    WebUtil.Redirect(BG.Feature.Accounts.Constants.LogOut.LogOutUrl, false);
                }
            }
        }

    }
}