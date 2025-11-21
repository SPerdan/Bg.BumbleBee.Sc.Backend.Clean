using System;
using System.Net;
using System.Text.RegularExpressions;
using System.Web;

namespace BG.Foundation.Utilities.Extensions
{
    public static class SiteHtmlHelper
    {
        public static string ConditionalClass(bool condition, string cssClass)
        {
            return condition ? cssClass : string.Empty;
        }

        public static HtmlString RenderHtmlConditional(bool condition, string tag,
            string attributeName, string attributeValue, bool isEnclosingTag)
        {
            string formattedHtml;
            if (isEnclosingTag)
            {
                formattedHtml = $"</{tag}>";
            }
            else
            {
                formattedHtml = $"<{tag} {attributeName}='{attributeValue}'>";
            }

            return condition ? new HtmlString(formattedHtml) : null;
        }

        public static HtmlString RenderHtmlConditionalAttribute(string attribute, string attributeValue)
        {
            return new HtmlString(!string.IsNullOrWhiteSpace(attributeValue) ? $"{attribute}=\"{attributeValue}\"" : string.Empty);
        }

        public static int GetNoOfItemsPerColumn(int total, int splitter)
        {
            decimal finalNoOp = Math.Ceiling(decimal.Divide(total, splitter));
            int.TryParse(finalNoOp.ToString(), out int finalNo);
            return finalNo;
        }

        /// <summary>
        /// used for saving nullable data in db or the actual int value
        /// </summary>
        /// <param name="selectedNo"></param>
        /// <returns></returns>
        public static int? ConvertNumberFromString(string selectedNo)
        {
            if (string.IsNullOrWhiteSpace(selectedNo))
            {
                return null;
            }

            int.TryParse(selectedNo, out var noRequired);

            return noRequired;

        }

        public static double ConvertDoubleFromDecimal(decimal selectedNo)
        {
            return decimal.ToDouble(selectedNo);
        }

        public static string InputEscapedText(string textToBeEscaped, string regexPattern = "", string replaceWith = "")
        {
            if (string.IsNullOrWhiteSpace(regexPattern))
            {
                regexPattern = @"[^+0-9a-zA-Z\s,\']";
            }

            return !string.IsNullOrWhiteSpace(textToBeEscaped)
                      ? Regex.Replace(WebUtility.HtmlDecode(textToBeEscaped), regexPattern, replaceWith)
                      : string.Empty;
        }

        public static string InputEscapedUrl(string urlToBeEscaped, string regexPattern)
        {
            return !string.IsNullOrWhiteSpace(urlToBeEscaped)
                ? Regex.Replace(WebUtility.UrlDecode(urlToBeEscaped), regexPattern, string.Empty)
                : string.Empty;
        }

        /// <summary>
        /// This method will convert a file size from Bytes to a readable size.
        /// If size is lower than 1MB, the size will be returned in KB (e.g. 234KB without digits or 1.2MB with 1 digit)
        /// </summary>
        public static string ConvertBytesToReadableSize(string size)
        {
            var multiplier = Math.Pow(10, 0);
            double.TryParse(size, out var bytes);
            var kilobytes = Math.Ceiling(bytes / 1024f * multiplier) / multiplier;

            if (kilobytes < 1024f)
            {
                return kilobytes + Constants.FileType.Kilobytes;
            }

            multiplier = Math.Pow(10, 1);
            var megabytes = Math.Ceiling(kilobytes / 1024f * multiplier) / multiplier;

            return megabytes + Constants.FileType.Megabytes;
        }
    }
}