using BG.Foundation.QueryStringsManager.Utils;
using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.ExperienceForms.ValueProviders;

namespace BG.Feature.Developments.SitecoreFormsValueProviders
{
    public class DevelopmentMarketingEmailProvider : IFieldValueProvider
    {
        public FieldValueProviderContext ValueProviderContext { get; set; }

        public object GetValue(string parameters)
        {
            Item currentPage = null;
            currentPage = Context.Item ?? Foundation.Forms.Extensions.HtmlHelpers.GetCurrentItemFromAjaxFormCall();

            if (!string.IsNullOrWhiteSpace(QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.FormMode)) || currentPage == null)
            {
                return string.Empty;
            }

            if (currentPage.TemplateID.Equals(Templates.Pages.DevelopmentPage.ID))
            {
                return currentPage.Fields[Templates.Pages.DevelopmentPage.Fields.DevelopmentMarketingEmail]?.Value;
            }

            if (currentPage.TemplateID.Equals(Templates.Pages.PhasePage.ID)|| currentPage.TemplateID.Equals(Templates.Pages.DevelopmentLandingPage.ID))
            {
                return currentPage.Parent.Fields[Templates.Pages.DevelopmentPage.Fields.DevelopmentMarketingEmail]?.Value;
            }

            if (currentPage.TemplateID.Equals(Templates.Pages.PropertyPage.ID))
            {
                var developmentShortId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.DevelopmentId);
                if (!string.IsNullOrWhiteSpace(developmentShortId) &&
                    ShortID.TryParse(developmentShortId, out var devShortId))
                {
                    var developmentPageId = devShortId.ToID();
                    var developmentPage = Context.Database.GetItem(developmentPageId);
                    if (developmentPage != null)
                    {
                        return developmentPage.Fields[Templates.Pages.DevelopmentPage.Fields.DevelopmentMarketingEmail]?.Value;
                    }
                }
            }

            return string.Empty;
        }
    }
}