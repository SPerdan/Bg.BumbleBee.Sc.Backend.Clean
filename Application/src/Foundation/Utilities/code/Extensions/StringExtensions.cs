
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace BG.Foundation.Utilities.Extensions
{
    public static class StringExtensions
    {
        /// <summary>
        /// Compresses a string and returns a deflate compressed, Base64 encoded string.
        /// </summary>
        /// <param name="uncompressedString">String to compress</param>
        public static string Compress(this string uncompressedString)
        {
            byte[] compressedBytes;

            using (var uncompressedStream = new MemoryStream(Encoding.UTF8.GetBytes(uncompressedString)))
            {
                using (var compressedStream = new MemoryStream())
                {
                    // setting the leaveOpen parameter to true to ensure that compressedStream will not be closed when compressorStream is disposed
                    // this allows compressorStream to close and flush its buffers to compressedStream and guarantees that compressedStream.ToArray() can be called afterward
                    // although MSDN documentation states that ToArray() can be called on a closed MemoryStream, I don't want to rely on that very odd behavior should it ever change
                    using (var compressorStream = new DeflateStream(compressedStream, CompressionLevel.Fastest, true))
                    {
                        uncompressedStream.CopyTo(compressorStream);
                    }

                    // call compressedStream.ToArray() after the enclosing DeflateStream has closed and flushed its buffer to compressedStream
                    compressedBytes = compressedStream.ToArray();
                }
            }

            return Convert.ToBase64String(compressedBytes);
        }

        /// <summary>
        /// Decompresses a deflate compressed, Base64 encoded string and returns an uncompressed string.
        /// </summary>
        /// <param name="compressedString">String to decompress.</param>
        public static string Decompress(this string compressedString)
        {
            byte[] decompressedBytes;

            var compressedStream = new MemoryStream(Convert.FromBase64String(compressedString));

            using (var decompressorStream = new DeflateStream(compressedStream, CompressionMode.Decompress))
            {
                using (var decompressedStream = new MemoryStream())
                {
                    decompressorStream.CopyTo(decompressedStream);

                    decompressedBytes = decompressedStream.ToArray();
                }
            }

            return Encoding.UTF8.GetString(decompressedBytes);
        }

        public static string ReplaceSubString(string input, string pattern, string replacement)
        {
            var match = Regex.Match(input, pattern);

            return match.Success ? Regex.Replace(input, pattern, replacement) : input;
        }

        public static string ReplaceAll(this string str, string remove, string replaceWith)
        {
            return WebUtility.HtmlDecode(Regex.Replace(str, remove, replaceWith));
        }

        public static string CollapseSpaces(this string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return string.Empty;
            }
            else
            {
                return str.ReplaceAll(" ", string.Empty);
            }
        }

        public static string EscapeItemNamesWithDashes(this string queryPath)
        {
            if (!queryPath.Contains("-"))
                return queryPath;

            var strArray = queryPath.Split(new char[] { '/' });
            for (int i = 0; i < strArray.Length; i++)
            {
                if (strArray[i].IndexOf('-') >= 0)
                    strArray[i] = "#" + strArray[i] + "#";
            }
            return string.Join("/", strArray);
        }

        public static string ExpandDynamicLinks(this string input)
        {
            return string.IsNullOrWhiteSpace(input) 
                ? null : 
                Sitecore.Links.LinkManager.ExpandDynamicLinks(input, Sitecore.Configuration.Settings.Rendering.SiteResolving);
        }

        public static string ReplaceKeywords(this string src, IDictionary<string, string> replacements)
        {
            var finalString = new StringBuilder(src);

            foreach (var replacement in replacements)
            {
                finalString.Replace(replacement.Key, replacement.Value);
            }

            return finalString.ToString();
        }

        public static string RemoveHtmlTags(this string strHtml)
        {
            string strText = Regex.Replace(strHtml, "<(.|\n)*?>", String.Empty);
            strText = HttpUtility.HtmlDecode(strText);
            strText = Regex.Replace(strText, @"\s+", " ");
            return strText;
        }

        public static string RemoveNonAlphaNumerics(this string src)
        {
            Regex regex = new Regex("[^a-zA-Z0-9]");
            return regex.Replace(src, String.Empty);
        }

        /// <summary>
        /// Capitalizing the first letter of each word.
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static string CapitalizeWords(this string input)
        {
            return CultureInfo.InvariantCulture.TextInfo.ToTitleCase(input);
        }

        /// <summary>
        /// Convert string to an array of strings. Optional count parameter specifies the maximum number of substrings to return.
        /// </summary>
        /// <param name="str"></param>
        /// <param name="delemeter"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public static string[] ConvertStringToArray(string str, char delemeter = ',', int count = 0)
        {
            /**
             * separator: A character array that delimits the substrings in this string, an empty array that contains no delimiters, or null.
             * count: It is the maximum number of substring to return.
             */
            string[] returnArr = { };
            char[] spearator = { delemeter };
            if (count == 0)
            {
                returnArr = str.Split(spearator, StringSplitOptions.None);
            }
            else
            {
                returnArr = str.Split(spearator, count, StringSplitOptions.None);
            }

            return returnArr;
        }

        /// <summary>
        /// Extension method uses a dictionary to replace values within a string.
        /// </summary>
        /// <param name="str"></param>
        /// <param name="replacements"></param>
        /// <returns></returns>
        public static string ReplaceStringKeyValuePairs(this string str, Dictionary<string, string> replacements)
        {
            if (string.IsNullOrWhiteSpace(str))
            {
                return string.Empty;
            }
            foreach (var item in replacements)
            {
                str = str.Replace(item.Key, item.Value);
            }
            return str;
        }
    }
}