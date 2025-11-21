using BG.Feature.Developments.Utils;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Common.Services;
using BG.Foundation.CookiesManager.Repositories;
using BG.Foundation.CookiesManager.Services;
using BG.Foundation.QueryStringsManager.Utils;
using Sitecore.Configuration;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.Pipelines.HttpRequest;
using Sitecore.Web;
using System;
using System.Web;
using System.Web.Mvc;

namespace BG.Project.BGWebsite.Pipelines
{
    public class PerformOperationsPerRequest : HttpRequestProcessor
    {
        ITrackingDetailsCookieService _trackingDetailsCookieService;
        public override void Process(HttpRequestArgs args)
        {
            if (Sitecore.Context.Site == null)
            {
                return;
            }

            var websiteName = Sitecore.Context.Site.Name;
            var db = Sitecore.Context.Database;

            if (string.IsNullOrEmpty(websiteName)
                || (!websiteName.Equals(Foundation.BumbleBeeScSettings.Constants.SiteData.SiteName)
                && !websiteName.Equals(Foundation.BumbleBeeScSettings.Constants.SiteData.PreviewSiteName))
                || db == null
                || !db.Name.Equals(Constants.SitecoreData.WebDatabase))
            {
                return;
            }

            var queryString = HttpContext.Current.Request.QueryString;

            if (queryString.Count <= 0 || Sitecore.Context.Item == null || !Sitecore.Context.Item.HasLayout())
            {
                return;
            }

            var cookieService = new CookiesService(new CookiesRepository(args.HttpContext.Request, args.HttpContext.Response));
            var setTrackingTag = CheckOneTrustCookie(cookieService);
            var externalQueryStrings = QueryStringsHelper.ExcludeWebsiteQueryString(queryString);

            if (setTrackingTag && !string.IsNullOrWhiteSpace(externalQueryStrings))
            {
                if (_trackingDetailsCookieService == null)
                {
                    _trackingDetailsCookieService = DependencyResolver.Current.GetService<ITrackingDetailsCookieService>();
                }
                if (_trackingDetailsCookieService != null && _trackingDetailsCookieService.IgnoreTrackingUtm(externalQueryStrings))
                {
                    var expiryDate = DateTime.Now.AddDays(Foundation.CookiesManager.Constants.CookieSettings.TrackingDetailsCookie.ExpireDays);
                    cookieService.SetCookie(Foundation.CookiesManager.Constants.CookieSettings.TrackingDetailsCookie.Name, externalQueryStrings, expiryDate, false, false, false);
                }
            }

            if (!Sitecore.Context.Item.Template.ID.Equals(Feature.Developments.Templates.Pages.PropertyPage.ID))
            {
                return;
            }

            if (PropertyIsReleasedToInternetAndHasCorrectData())
            {
                return;
            }

            if (!Settings.RequestErrors.UseServerSideRedirect)
            {
                HttpContext.Current.Server.TransferRequest(Settings.GetSetting(Constants.SitecoreData.PropertyNotReleasedNotFoundPage));
            }
            else
            {
                WebUtil.Redirect(Settings.GetSetting(Constants.SitecoreData.PropertyNotReleasedNotFoundPage), false);
            }
        }

        private bool CheckOneTrustCookie(ICookiesService cookiesService)
        {
            var setTrackingTag = false;
            var optanonConsentCookieValue = cookiesService.GetCookieValue(Foundation.CookiesManager.Constants.CookieSettings.OneTrust.OptanonConsent.Name);

            if (!string.IsNullOrWhiteSpace(optanonConsentCookieValue))
            {
                var groupsParameterValue = HttpUtility.ParseQueryString(optanonConsentCookieValue)[Foundation.CookiesManager.Constants.CookieSettings.OneTrust.OptanonConsent.Params.Groups];
                if (groupsParameterValue != null)
                {
                    setTrackingTag = CheckOneTrustCookie(cookiesService, groupsParameterValue);
                }
            }
            return setTrackingTag;
        }

        private bool CheckOneTrustCookie(ICookiesService cookiesService, string groupsParameterValue)
        {
            var setTrackingTag = false;
            foreach (var preferences in groupsParameterValue.Split(','))
            {
                var preference = preferences.Split(':');
                if (preference != null && preference.Length == 2)
                {
                    var preferenceType = preference[0];
                    var preferenceTypeValue = preference[1];
                    if (preferenceType == Foundation.CookiesManager.Constants.CookieSettings.OneTrust.OptanonConsent.FunctionalCookies)
                    {
                        switch (preferenceTypeValue)
                        {
                            case "0":
                                RemoveTrackingDetailsCookie(cookiesService);
                                setTrackingTag = false;
                                break;
                            case "1":
                                setTrackingTag = true;
                                break;
                        }
                        break;
                    }
                }
            }
            return setTrackingTag;
        }

        private void RemoveTrackingDetailsCookie(ICookiesService cookiesService)
        {
            var cookieExists = cookiesService.CheckIfCookieExists(Foundation.CookiesManager.Constants.CookieSettings.TrackingDetailsCookie.Name);
            if (cookieExists)
            {
                cookiesService.DeleteCookie(Foundation.CookiesManager.Constants.CookieSettings.TrackingDetailsCookie.Name);
            }
        }

        private static bool PropertyIsReleasedToInternetAndHasCorrectData()
        {
            var propertyItem = GetItem(QueryStringsHelper.RequestQueryString(WebsiteQueryStrings.PropertyId.Description()));
            var developmentItem = GetItem(QueryStringsHelper.RequestQueryString(WebsiteQueryStrings.DevelopmentId.Description()));
            var siteCode = QueryStringsHelper.RequestQueryString(WebsiteQueryStrings.SiteCode.Description()).RemoveSpecialCharacters(true);
            var plotCode = QueryStringsHelper.RequestQueryString(WebsiteQueryStrings.PlotCode.Description()).RemoveSpecialCharacters(true);
            var plotNumber = QueryStringsHelper.RequestQueryString(WebsiteQueryStrings.PlotNumber.Description()).RemoveSpecialCharacters(true);
            var developmentName = QueryStringsHelper.RequestQueryString(WebsiteQueryStrings.DevelopmentName.Description()).RemoveSpecialCharacters(false);

            return propertyItem != null &&
                developmentItem != null &&
                propertyItem.TemplateID == Feature.Developments.Templates.DynamicsData.Property.ID &&
                developmentItem.TemplateID == Feature.Developments.Templates.Pages.DevelopmentPage.ID &&
                !string.IsNullOrWhiteSpace(siteCode) &&
                !string.IsNullOrWhiteSpace(plotCode) &&
                !string.IsNullOrWhiteSpace(plotNumber) &&
                !string.IsNullOrWhiteSpace(developmentName) &&
                propertyItem.Fields[Feature.Developments.Templates.DynamicsData.Property.Fields.SiteCode].Value.RemoveSpecialCharacters(true).Equals(siteCode, StringComparison.InvariantCultureIgnoreCase) &&
                propertyItem.Fields[Feature.Developments.Templates.DynamicsData.Property.Fields.PlotCode].Value.RemoveSpecialCharacters(true).Equals(plotCode, StringComparison.InvariantCultureIgnoreCase) &&
                propertyItem.Fields[Feature.Developments.Templates.DynamicsData.Property.Fields.Number].Value.RemoveSpecialCharacters(true).Equals(plotNumber, StringComparison.InvariantCultureIgnoreCase) &&
                developmentItem.Name.Replace(Constants.CharactersSettings.WhitespaceCharacter, Constants.CharactersSettings.DashCharacter).RemoveSpecialCharacters(false).Equals(developmentName, StringComparison.InvariantCultureIgnoreCase) &&
                Helper.IsPropertyReleased(propertyItem);
        }

        private static Item GetItem(string queryStringItemId)
        {
            var db = Sitecore.Context.Database;
            if (string.IsNullOrEmpty(queryStringItemId) || db == null)
            {
                return null;
            }

            Item item = null;
            if (ID.TryParse(queryStringItemId, out var itemId))
            {
                item = db.GetItem(itemId);
            }

            if (!ShortID.TryParse(queryStringItemId, out var shortItemId))
            {
                return item;
            }

            itemId = shortItemId.ToID();
            item = db.GetItem(itemId);

            return item;
        }
    }
}