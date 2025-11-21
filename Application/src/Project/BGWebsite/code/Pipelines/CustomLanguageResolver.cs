using Sitecore;
using Sitecore.Globalization;
using Sitecore.Pipelines.HttpRequest;

namespace BG.Project.BGWebsite.Pipelines
{
    public class CustomLanguageResolver : LanguageResolver
    {
        public override void Process(HttpRequestArgs args)
        {
            if (args == null)
            {
                return;
            }

            var currentSite = Context.Site;
            var db = Context.Database;

            if (currentSite == null || db == null || !currentSite.Name.Equals(Foundation.BumbleBeeScSettings.Constants.SiteData.SiteName) &&
                !currentSite.Name.Equals(Foundation.BumbleBeeScSettings.Constants.SiteData.PreviewSiteName) ||
                args.LocalPath.Contains(Foundation.BumbleBeeScSettings.Constants.HttpStatusCode.NotFound))
            {
                return;
            }

            var defaultLangValue = Context.Site.SiteInfo.Language;

            if (string.IsNullOrWhiteSpace(defaultLangValue))
            {
                return;
            }

            SetContextLanguage(args, defaultLangValue);
        }

        private void SetContextLanguage(HttpRequestArgs args, string defaultLangValue)
        {
            var requestUrl = args.Url?.ItemPath;
            if (string.IsNullOrEmpty(requestUrl) || requestUrl.ToLower().Contains(Constants.ApiPaths.Api) || requestUrl.ToLower().Contains(Constants.ApiPaths.SearchApi))
            {
                return;
            }

            if (requestUrl.ToLower().Contains(Constants.SitecoreData.MhpPath))
            {
                var langCookie =
                    args.HttpContext.Request
                        .Cookies[Foundation.CookiesManager.Constants.CookieSettings.MhpLanguageCookieName]?.Value ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(langCookie))
                {
                    if (langCookie == Context.Language.Name)
                    {
                        return;
                    }

                    var prefLanguage = Language.Parse(langCookie);
                    Context.SetLanguage(prefLanguage, true);
                }
            }
            else
            {
                if (Context.Language.Name != defaultLangValue)
                {
                    var defaultLanguage = Language.Parse(defaultLangValue);
                    Context.SetLanguage(defaultLanguage, true);
                }
            }


        }
    }
}