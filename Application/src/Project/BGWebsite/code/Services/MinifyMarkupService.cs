using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace BG.Project.BGWebsite.Services
{
    public static class MinifyMarkupService
    {
        public static string Minify(string markup, bool removeWhitespaces = true, bool removeLineBreaks = true, bool removeHtmlComments = true)
        {
            if (removeWhitespaces)
            {
                markup = RemoveWhiteSpaces(markup);
            }

            if (removeLineBreaks)
            {
                markup = RemoveLineBreaks(markup);
            }

            if (removeHtmlComments)
            {
                markup = RemoveHtmlComments(markup);
            }

            return markup;
        }

        public static string RemoveWhiteSpaces(string markup)
        {
            return Regex.Replace(markup, "^\\s*", string.Empty, RegexOptions.Compiled | RegexOptions.Multiline);
        }

        public static string RemoveLineBreaks(string markup)
        {
            return Regex.Replace(markup, "\\n", " ", RegexOptions.Compiled | RegexOptions.Multiline);
        }

        public static string RemoveHtmlComments(string markup)
        {
            return Regex.Replace(markup, "<!--*.*?-->", string.Empty, RegexOptions.Compiled | RegexOptions.Multiline);
        }

        public static bool GetShouldMinificationProceed()
        {
            return Repositories.MinifyMarkupRepository.GetShouldMinificationProceed();
        }

        public static List<string> GetMinificationExcludedUrlPaths()
        {
            return Repositories.MinifyMarkupRepository.GetMinificationExcludedUrlPaths();
        }
    }
}