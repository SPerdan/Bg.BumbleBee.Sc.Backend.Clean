using BG.Foundation.QueryStringsManager.Utils;
using Sitecore;
using Sitecore.Data.Items;
using Sitecore.ExperienceForms.ValueProviders;
using System.Web;

namespace BG.Feature.Developments.SitecoreFormsValueProviders
{
    public class CurrentPageUrlProvider : IFieldValueProvider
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

            return HttpContext.Current.Request.RawUrl;

        }
    }
}