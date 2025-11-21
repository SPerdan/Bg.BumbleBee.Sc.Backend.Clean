using System;
using BG.Feature.Developments.Extension;
using BG.Foundation.QueryStringsManager.Utils;
using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.ExperienceForms.Mvc.Models.Fields;

namespace BG.Feature.Developments.CustomFields
{
    [Serializable]
    public class BaseCheckboxField : InputViewModel<bool>
    {
        public override bool Value { get; set; }

        protected override void InitItemProperties(Item item)
        {
            Assert.ArgumentNotNull(item, nameof(item));
            base.InitItemProperties(item);
            Value = MainUtil.GetBool(item.Fields["Default Value"]?.Value, false);
        }

        protected override void UpdateItemFields(Item item)
        {
            Assert.ArgumentNotNull(item, nameof(item));
            base.UpdateItemFields(item);
            item.Fields["Default Value"]?.SetValue(Value ? "1" : string.Empty, false);
        }

        protected override void InitializeValue(object value)
        {
            Value = MainUtil.GetBool(value, false);
        }

        public bool SetShowCheckbox(ID fieldId)
        {
            var page = Context.Item ?? Foundation.Forms.Extensions.HtmlHelpers.GetCurrentItemFromAjaxFormCall();

            if (!string.IsNullOrWhiteSpace(QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.FormMode)) || page == null)
            {
                return false;
            }

            if (page.TemplateID.Equals(Templates.Pages.DevelopmentPage.ID))
            {
                return page.CheckIfCheckboxFieldSet(fieldId);
            }

            if (page.TemplateID.Equals(Templates.Pages.PhasePage.ID)|| page.TemplateID.Equals(Templates.Pages.DevelopmentLandingPage.ID))
            {
                var parent = page.Parent;
                return parent.CheckIfCheckboxFieldSet(fieldId);
            }

            if (page.TemplateID.Equals(Templates.Pages.PropertyPage.ID))
            {
                var developmentId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.DevelopmentId);
                if (string.IsNullOrWhiteSpace(developmentId) ||
                    !ShortID.TryParse(developmentId, out var developmentShortId))
                {
                    return false;
                }

                var developmentPageId = developmentShortId.ToID();
                var developmentPage = Context.Database.GetItem(developmentPageId);

                return developmentPage != null &&
                       developmentPage.CheckIfCheckboxFieldSet(fieldId);
            }

            if (page.TemplateID.Equals(Foundation.BaseTemplates.Templates.BgWebsite.Page.ID))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}