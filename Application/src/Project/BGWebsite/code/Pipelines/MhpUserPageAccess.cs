using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.QueryStringsManager.Utils;
using BG.Foundation.SessionManager.Services;
using Sitecore;
using Sitecore.ContentSearch.Utilities;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.Globalization;
using Sitecore.Pipelines.HttpRequest;
using Sitecore.Web;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BG.Project.BGWebsite.Pipelines
{
    public class MhpUserPageAccess : HttpRequestProcessor
    {
        private static ISessionManagerService SessionManagerService { get; set; }

        public override void Process(HttpRequestArgs args)
        {
            var previewQs = QueryStringsHelper.RequestQueryString(WebsiteQueryStrings.PreviewDevice.Description());
            if (Context.Site == null || !string.IsNullOrWhiteSpace(previewQs))
            {
                //if we are here, it means that an Admin Plus Preview page was called
                return;
            }

            var websiteName = Context.Site.Name;
            var db = Context.Database;

            if (string.IsNullOrEmpty(websiteName)
                || !websiteName.Equals(Foundation.BumbleBeeScSettings.Constants.SiteData.SiteName)
                && !websiteName.Equals(Foundation.BumbleBeeScSettings.Constants.SiteData.PreviewSiteName)
                || db == null
                || !db.Name.Equals(Constants.SitecoreData.WebDatabase)
                || HttpContext.Current.Session == null)
            {
                return;
            }

            // Redirect Authenticated User to default logged in page if accessing /my-home
            RedirectAuthenticatedUser(args);

            if (Context.Item != null &&
                ItemExtensions.IsMyHomePlusItem(Context.Item) &&
                Context.Item.TemplateID != Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentsPage &&
                Context.Item.ID != ItemExtensions.GetMyHomeItem()?.GetLinkFieldTargetItem(Foundation.BaseTemplates.Templates.MyHomePage.Fields.HelpLink)?.ID)
            {
                CheckIfMhpUserHasAccess();
            }
        }

        private static void CheckIfMhpUserHasAccess()
        {
            var sessionUserProfile = GetUserSessionProfile();

            if (sessionUserProfile == null)
            {
                var myHomePageUrl = ItemExtensions.GetPageUrlFromReferencedItem(
                                        Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.MyHome,
                                        Foundation.BumbleBeeScSettings.Constants.Paths.SitePageUrlSettingsItem
                                    );
                WebUtil.Redirect(myHomePageUrl, false);
                return;
            }

            var property = CheckDynamicPages(sessionUserProfile.UserProperties);
            property = CheckPropertyAndDevelopmentPages(property, sessionUserProfile.UserProperties);

            if (property != null)
            {
                return;
            }

            // User does not have this Development or Property assigned, we return them to Dashboard page.
            // Check if user still has properties and depending on that choose the correct dashboard to redirect
            var redirectUrl = sessionUserProfile.UserProperties != null && sessionUserProfile.UserProperties.Any()
                                ? ItemExtensions.GetPageUrlFromReferencedItem(
                                    Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.MhpRedirectAfterAccessRestriction,
                                    Foundation.BumbleBeeScSettings.Constants.Paths.SitePageUrlSettingsItem
                                )
                                : ItemExtensions.GetPageUrlFromReferencedItem(
                                    Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterAccessRestriction,
                                    Foundation.BumbleBeeScSettings.Constants.Paths.SitePageUrlSettingsItem
                                );

            WebUtil.Redirect(redirectUrl, false);
        }

        private static string GetRelatedDynamicsDevelopmentId(Item currentItem)
        {
            var relatedDynamicsItem = Feature.MyHomePlus.Helper.GetRelatedDynamicsItem(currentItem);
            var developmentId = relatedDynamicsItem?.Fields[Foundation.BaseTemplates.Templates.DynamicsData.Development.Fields.DevelopmentID]?.Value;

            if (!string.IsNullOrWhiteSpace(developmentId) || relatedDynamicsItem == null)
            {
                return developmentId;
            }

            var correctRelatedDynamicsItem = Context.Database.GetItem(relatedDynamicsItem.ID,
                Language.Parse(Context.Site.SiteInfo.Language));
            developmentId = correctRelatedDynamicsItem?.Fields[Foundation.BaseTemplates.Templates.DynamicsData.Development.Fields.DevelopmentID]?.Value;

            return developmentId;
        }

        private static UserProperty CheckDynamicPages(IEnumerable<UserProperty> userProperties)
        {
            UserProperty property = null;

            //check dynamic pages: Buying Guide, Living Guide, Options and choices and Upgrades
            if (!string.IsNullOrWhiteSpace(
                    QueryStringsHelper.RequestQueryString(WebsiteQueryStrings.SiteCode.Description())) &&
                !string.IsNullOrWhiteSpace(
                    QueryStringsHelper.RequestQueryString(WebsiteQueryStrings.PlotCode.Description())))
            {
                property = userProperties?
                    .FirstOrDefault(x =>
                        x.SiteCode.Equals(QueryStringsHelper.RequestQueryString(WebsiteQueryStrings.SiteCode.Description()), StringComparison.InvariantCultureIgnoreCase) &&
                        x.FinancePlotNumber.Equals(QueryStringsHelper.RequestQueryString(WebsiteQueryStrings.PlotCode.Description()), StringComparison.InvariantCultureIgnoreCase));
            }

            return property;
        }

        private static UserProperty CheckPropertyAndDevelopmentPages(UserProperty property, IEnumerable<UserProperty> userProperties)
        {
            //check Property pages
            if (Context.Item.Template.ID.Equals(Foundation.BaseTemplates.Templates.MyHomePlusPages
                .MyHomePlusPropertyPage))
            {
                property = userProperties?
                    .FirstOrDefault(x =>
                        x.SiteCode.Equals(Context.Item
                            .Fields[Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.SiteCode]?.Value) &&
                        x.FinancePlotNumber.Equals(Context.Item
                            .Fields[Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.PlotCode]?.Value));
            }
            else if (Context.Item.Template.ID.Equals(Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentPage) ||
                     ItemExtensions.GetAncestorItem(Context.Item, Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentPage) != null)
            {
                //check Development pages and its children
                var developmentItem = Context.Item.Template.ID.Equals(Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentPage)
                        ? Context.Item
                        : ItemExtensions.GetAncestorItem(Context.Item, Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentPage);

                if (developmentItem == null)
                {
                    return new UserProperty();
                }

                var dynamicsDevelopmentId = GetRelatedDynamicsDevelopmentId(developmentItem);

                if (!string.IsNullOrWhiteSpace(dynamicsDevelopmentId))
                {
                    property = userProperties?
                        .FirstOrDefault(x => ID.TryParse(x.DevelopmentId, out var devId) &&
                                    devId != ID.Null &&
                                    IdHelper.NormalizeGuid(devId) == dynamicsDevelopmentId);
                }
            }

            return property;
        }

        private static void RedirectAuthenticatedUser(HttpRequestArgs args)
        {
            var myHomeLoginUrl = ItemExtensions.GetPageUrlFromReferencedItem(
                                        Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.MyHome,
                                        Foundation.BumbleBeeScSettings.Constants.Paths.SitePageUrlSettingsItem
                                    );

            if (!string.IsNullOrEmpty(args.LocalPath) && args.LocalPath.Contains(myHomeLoginUrl))
            {
                var currentURL = args.LocalPath;

                if (args.LocalPath.EndsWith("/"))
                {
                    var lastSlash = args.LocalPath.LastIndexOf('/');
                    currentURL = args.LocalPath.Substring(0, lastSlash);
                }

                if (currentURL.Equals(myHomeLoginUrl) && Context.User.IsAuthenticated)
                {
                    var sessionUserProfile = GetUserSessionProfile();

                    if (sessionUserProfile != null)
                    {
                        var redirectUrl = sessionUserProfile.UserProperties != null && sessionUserProfile.UserProperties.Any()
                                            ? ItemExtensions.GetPageUrlFromReferencedItem(
                                                Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.MhpRedirectAfterSignIn,
                                                Foundation.BumbleBeeScSettings.Constants.Paths.SitePageUrlSettingsItem
                                            )
                                            : ItemExtensions.GetPageUrlFromReferencedItem(
                                                Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterSignIn,
                                                Foundation.BumbleBeeScSettings.Constants.Paths.SitePageUrlSettingsItem
                                            );

                        WebUtil.Redirect(redirectUrl, false);
                    }
                }
            }
        }

        private static ContactInformation GetUserSessionProfile()
        {
            SessionManagerService = DependencyResolver.Current.GetService<ISessionManagerService>();
            return SessionManagerService.GetSessionValue<ContactInformation>(
                        Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey
                    );
        }
    }
}