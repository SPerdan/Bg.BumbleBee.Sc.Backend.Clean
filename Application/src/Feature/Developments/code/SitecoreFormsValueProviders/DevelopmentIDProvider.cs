using BG.Foundation.QueryStringsManager.Utils;
using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.ExperienceForms.ValueProviders;

namespace BG.Feature.Developments.SitecoreFormsValueProviders
{
    public class DevelopmentIDProvider : IFieldValueProvider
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

            if (currentPage.Template.ID.Equals(Templates.Pages.DevelopmentPage.ID))
            {
                return GetDevelopmentId(currentPage);
            }

            if (currentPage.Template.ID.Equals(Templates.Pages.PhasePage.ID)|| currentPage.TemplateID.Equals(Templates.Pages.DevelopmentLandingPage.ID))
            {
                return GetDevelopmentId(currentPage.Parent);
            }

            if (currentPage.Template.ID.Equals(Templates.Pages.PropertyPage.ID))
            {
                var developmentShortId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.DevelopmentId);
                if (!string.IsNullOrWhiteSpace(developmentShortId) && ShortID.TryParse(developmentShortId, out var devShortId))
                {
                    var developmentPageId = devShortId.ToID();
                    var developmentPage = Context.Database.GetItem(developmentPageId);
                    if (developmentPage != null)
                    {
                        return GetDevelopmentId(developmentPage);
                    }
                }
            }

            return string.Empty;
        }

        private static string GetDevelopmentId(Item developmentItem)
        {
            var developmentDynamicImportedDevelopment =
                developmentItem.Fields[Templates.Pages.DevelopmentPage.Fields.RelatedDevelopment]?.Value;
            if (ID.TryParse(developmentDynamicImportedDevelopment, out var dynamicsDevelopmentId))
            {
                var importedDevelopment = Context.Database.GetItem(dynamicsDevelopmentId);
                if (importedDevelopment != null)
                {
                    return importedDevelopment.Fields[Templates.DynamicsData.Development.Fields.DevelopmentID]?.Value;
                }
            }
            return string.Empty;
        }
    }
}