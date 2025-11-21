using BG.Feature.Redirect.Models;
using Sitecore;

namespace BG.Feature.Redirect.Helpers
{
    public static class RedirectHelper
    {
        public static string GetTargetUrl(RedirectMapping mapping, string input, string query, string virtualFolder)
        {
            string replacement = mapping.Target;
            if (mapping.IsRegex)
                replacement = mapping.Regex.Replace(input.TrimEnd('/'), replacement);
            if (mapping.PreserveQueryString)
                replacement = replacement.TrimEnd('/') + query;
            if (!string.IsNullOrEmpty(virtualFolder))
                replacement = StringUtil.EnsurePostfix('/', virtualFolder) + replacement.TrimStart('/');
            return replacement;
        }
    }
}