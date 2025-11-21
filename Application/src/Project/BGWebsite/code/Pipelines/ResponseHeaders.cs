using System;
using System.Web;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore;
using Sitecore.Data;
using Sitecore.Pipelines.HttpRequest;

namespace BG.Project.BGWebsite.Pipelines
{
    public class ResponseHeaders: HttpRequestProcessor
    {
        private static readonly ID CoepFieldId = new ID("{CC227C18-84E5-45C1-ADF8-C65D9F2B1C1D}");
        private static readonly ID CorpFieldId = new ID("{6D1154FF-7416-4BB8-BC80-512A77BEA6AF}");
        private static string CoepHeader = "Cross-Origin-Embedder-Policy";
        private static string CorpHeader = "Cross-Origin-Opener-Policy";

        public override void Process(HttpRequestArgs args)
        {
            if (Context.Item == null || Context.Database == null ||
                (!Context.Site.Name.Equals(Foundation.BumbleBeeScSettings.Constants.SiteData.SiteName, StringComparison.InvariantCultureIgnoreCase) &&
                !Context.Site.Name.Equals(Foundation.BumbleBeeScSettings.Constants.SiteData.PreviewSiteName, StringComparison.InvariantCultureIgnoreCase)))
            {
                return;
            }
            var coepValue = string.IsNullOrWhiteSpace(Context.Item[CoepFieldId])
                ? string.Empty
                : Context.Item[CoepFieldId];
            if (!string.IsNullOrWhiteSpace(coepValue))
            {
                HttpContext.Current.Response.Headers[CoepHeader] = coepValue;
            }

            var corpValue = string.IsNullOrWhiteSpace(Context.Item[CorpFieldId])
                ? string.Empty
                : Context.Item[CorpFieldId];
            if (!string.IsNullOrWhiteSpace(coepValue))
            {
                HttpContext.Current.Response.Headers[CorpHeader] = corpValue;
            }
        }
    }
}