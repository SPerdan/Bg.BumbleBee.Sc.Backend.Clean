using BG.Foundation.CookiesManager.Repositories;
using BG.Foundation.CookiesManager.Services;
using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.Pipelines.HttpRequest;
using System;
using System.Collections.Generic;
using System.Linq;


namespace BG.Project.BGWebsite.Pipelines
{
    public class SetRecentlyViewedCookieProcessor : HttpRequestProcessor
    {
        public override void Process(HttpRequestArgs args)
        {
            ICookiesService cookieService = new CookiesService(new CookiesRepository(args.HttpContext.Request, args.HttpContext.Response));
            var currentSite = Context.Site;

            if (currentSite == null || !currentSite.Name.Equals(Foundation.BumbleBeeScSettings.Constants.SiteData.SiteName)
            && !currentSite.Name.Equals(Foundation.BumbleBeeScSettings.Constants.SiteData.PreviewSiteName))
            {
                return;
            }
            var db = Context.Database;
            if (db == null)
            {
                return;
            }
            if (string.IsNullOrEmpty(db.Name) || !db.Name.Equals(Constants.SitecoreData.WebDatabase))
            {
                return;
            }
            var currentItem = Context.Item;
            if (currentItem == null)
            {
                return;
            }

            if (!IsDevelopment(currentItem))
            {
                return;
            }

            var cookieValue =
                cookieService.GetCookieValue(Feature.Developments.Constants.Cookies
                    .RecentlyViewedDevelopments);
            if (string.IsNullOrEmpty(cookieValue))
            {
                if (!IsDevelopmentComplete(currentItem))
                {
                    cookieService.SetCookie(
                        Feature.Developments.Constants.Cookies.RecentlyViewedDevelopments,
                        currentItem.ID.ToString(),
                        DateTime.MinValue);
                }
            }
            else
            {
                var cookieValueToSave = GetCookieValueToSave(cookieValue, currentItem);

                cookieService.SetCookie(
                    Feature.Developments.Constants.Cookies.RecentlyViewedDevelopments,
                    cookieValueToSave, DateTime.MinValue);
            }
        }

        private string GetCookieValueToSave(string cookieValue, Item currentItem)
        {

            var developmentIDs = cookieValue?.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries)
                .Where(id => !id.Equals(currentItem.ID.ToString())).ToList() ?? new List<string>();

            if (!IsDevelopmentComplete(currentItem))
            {
                developmentIDs.Insert(0, currentItem.ID.ToString());
            }

            if (developmentIDs.Any())
            {
                var filterOutCompletedDevelopments = FilterDevelopments(developmentIDs);
                if (filterOutCompletedDevelopments.Any())
                {
                    if (filterOutCompletedDevelopments.Count >
                        Feature.Developments.Constants.Cookies.MaxNbForStoredDevelopmentsInCookie)
                    {
                        return String.Join("|",
                            filterOutCompletedDevelopments.Take(Feature.Developments.Constants.Cookies
                                .MaxNbForStoredDevelopmentsInCookie));

                    }
                    else
                    {
                        return String.Join("|", filterOutCompletedDevelopments);
                    }
                }
            }

            return string.Empty;
        }

        private List<string> FilterDevelopments(List<string> developmentIdList)
        {
            var filterOutCompletedDevelopments = new List<string>();
            foreach (string id in developmentIdList)
            {
                var item = Context.Database.GetItem(new ID(id));
                if (item != null && !IsDevelopmentComplete(item))
                {
                    filterOutCompletedDevelopments.Add(id);
                }
            }
            return filterOutCompletedDevelopments;
        }

        private bool IsDevelopment(Item itm)
        {
            return itm.TemplateID.Equals(Feature.Developments.Templates.Pages.DevelopmentPage.ID);
        }

        private bool IsDevelopmentComplete(Item development)
        {
            CheckboxField fld =
                development.Fields[Feature.Developments.Templates.Pages.DevelopmentPage.Fields.Completed];

            return fld?.Checked ?? false;
        }
    }
}