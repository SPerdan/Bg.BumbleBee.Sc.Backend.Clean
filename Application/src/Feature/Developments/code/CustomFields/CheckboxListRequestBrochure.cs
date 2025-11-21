using BG.Foundation.QueryStringsManager.Utils;
using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.ExperienceForms.Mvc.Models;
using Sitecore.ExperienceForms.Mvc.Models.Fields;
using Sitecore.Layouts;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.Developments.CustomFields
{
    [Serializable]
    public class CheckboxListRequestBrochure : CheckBoxListViewModel
    {
        protected override void InitializeDataSourceSettings(Item item)
        {
            Item currentPage = null;
            Assert.ArgumentNotNull((object)item, nameof(item));

            currentPage = Context.Item ?? Foundation.Forms.Extensions.HtmlHelpers.GetCurrentItemFromAjaxFormCall();

            if (!string.IsNullOrWhiteSpace(QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.FormMode)) || currentPage == null)
            {
                return;
            }

            var developmentPage = GetDevelopmentPage(currentPage);
            if (developmentPage == null)
            {
                return;
            }

            var settings = GetBrochuresFromDevelopmentPage(developmentPage);
            if (settings == null || !settings.Any())
            {
                return;
            }

            Items.Clear();
            Items.AddRange((IEnumerable<ListFieldItem>)settings);

        }

        protected override ListFieldItemCollection UpdateDataSourceSettings(Item item)
        {
            Assert.ArgumentNotNull((object)item, nameof(item));
            var settings = new ListFieldItemCollection();
            settings.AddRange((IEnumerable<ListFieldItem>)Items);
            DataSourceSettingsManager.SaveSettings(item, settings);
            return settings;
        }

        private List<ListFieldItem> GetBrochuresFromDevelopmentPage(Item devPage)
        {
            var brochureList = new List<ListFieldItem>();

            var renderings = GetListOfSublayouts(devPage);

            foreach (var rendering in renderings)
            {
                if (!string.IsNullOrWhiteSpace(rendering.Settings.DataSource))
                {
                    var dataSourceItem = Context.Database.GetItem(rendering.Settings.DataSource);
                    if (dataSourceItem != null &&
                        dataSourceItem.Template.ID.Equals(SitecoreItems.DownloadContentCard.ID))
                    {
                        var elemItem = new ListFieldItem
                        {
                            ItemId = dataSourceItem.ID.ToString(),
                            Text = dataSourceItem.Fields[BG.Foundation.BaseTemplates.Templates.Base.SingleText]?.Value,
                            Value = dataSourceItem.Fields[BG.Foundation.BaseTemplates.Templates.Base.SingleText]?.Value,
                            Selected = false
                        };
                        brochureList.Add(elemItem);
                    }
                }
            }

            return brochureList;
        }

        private RenderingReference[] GetListOfSublayouts(Item targetItem)
        {
            RenderingReference[] renderings = null;

            if (targetItem != null)
            {
                renderings = targetItem.Visualization.GetRenderings(Context.Device,
                        true)
                    .Where(rendering => rendering.Placeholder.Contains(Constants.PlaceholderKeys.SimpleCarousel))
                    .ToArray();
            }

            return renderings;
        }

        private Item GetDevelopmentPage(Item currentPage)
        {
            if (currentPage.TemplateID.Equals(Templates.Pages.DevelopmentPage.ID))
            {
                return currentPage;
            }

            if (currentPage.TemplateID.Equals(Templates.Pages.PhasePage.ID)|| currentPage.TemplateID.Equals(Templates.Pages.DevelopmentLandingPage.ID))
            {
                var parent = currentPage.Parent;
                return parent;
            }

            if (currentPage.TemplateID.Equals(Templates.Pages.PropertyPage.ID))
            {
                var developmentId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.DevelopmentId);

                if (string.IsNullOrWhiteSpace(developmentId) ||
                    !ShortID.TryParse(developmentId, out var developmentShortId))
                {
                    return null;
                }
                var developmentPageId = developmentShortId.ToID();
                var developmentPage = Context.Database.GetItem(developmentPageId);
                if (developmentPage != null)
                {
                    return developmentPage;
                }
            }

            return null;
        }

    }
}