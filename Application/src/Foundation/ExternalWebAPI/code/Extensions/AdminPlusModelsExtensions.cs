using BG.Foundation.ExternalWebAPI.Models.Attributes;
using Sitecore.Diagnostics;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using Settings = Sitecore.Configuration.Settings;

namespace BG.Foundation.ExternalWebAPI.Extensions
{
    public static class AdminPlusExtensions
    {
        private const string ImageRegexPattern = "<img.+?src=[\"'](.+?)[\"'].*?>";
        private const string AbsoluteUrlPattern = "^(?:[a-z]+:)?//";
        private static readonly string DefaultUriScheme = Uri.UriSchemeHttps;
        private static readonly string EnableProxy = Settings.GetSetting(Constants.MhpSettings.MhpEnableProxy);

        public static void UpdateHostName<T>(this T model, string host)
        {
           var props = model.GetType().GetProperties().Where(
                prop => Attribute.IsDefined(prop, typeof(AdminPlusUrlAttribute)));

            foreach (var propertyInfo in props)
            {
                var value = propertyInfo.GetValue(model);

                if (value is string link)
                {
                    propertyInfo.SetValue(model, link.SwitchHost(host));
                }
            }
        }

        public static string UpdateImagesWithCustomHostName(this string text, string host)
        {
            foreach (Match match in Regex.Matches(text, ImageRegexPattern, RegexOptions.IgnoreCase))
            {
                var src = match.Groups[1].Value;

                if (string.IsNullOrEmpty(src))
                {
                    continue;
                }

                var updatedSrc = src.SwitchHost(host);
                var imageElement = match.Value.Replace(src, updatedSrc);

                text = text.Replace(match.Value, imageElement);
            }

            return text;
        }

        public static string SwitchHost(this string link, string host)
        {
            try
            {
                var isAbsoluteUrl = new Regex(AbsoluteUrlPattern, RegexOptions.IgnoreCase);

                var url = isAbsoluteUrl.IsMatch(link) ? new UriBuilder(link) { Host = host, Scheme = DefaultUriScheme } : new UriBuilder() { Host = host, Path = link, Scheme = DefaultUriScheme };

                return url.Uri.ToString();
            }
            catch (Exception ex)
            {
                Log.Error($"Unable to convert admin+ asset url: {link}", ex, typeof(AdminPlusExtensions));
                return link;
            }
        }

        public static bool IsProxyEnabled()
        {
            bool.TryParse(EnableProxy, out var enabledResult);
            return enabledResult;
        }
    }
}