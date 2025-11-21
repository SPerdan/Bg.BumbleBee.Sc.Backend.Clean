using BG.Foundation.Utilities.Extensions;
using Sitecore;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Web;

namespace BG.Foundation.QueryStringsManager.Utils
{
    public static class QueryStringsHelper
    {
        public static string AppendQueryStrings(string url, WebsiteQueryStrings queryStringsKey,
            string queryStringValue, bool removeWhiteSpace = true)
        {
            var excludeDashCharacter = queryStringsKey != WebsiteQueryStrings.Language;

            if (!IsBingParameter(queryStringsKey))
            {
                queryStringValue = queryStringsKey == WebsiteQueryStrings.DevelopmentName
                    ? queryStringValue
                        .Replace(Constants.CharactersSettings.WhitespaceCharacter,
                            Constants.CharactersSettings.DashCharacter).RemoveSpecialCharacters(false)
                    : queryStringValue.RemoveSpecialCharacters(excludeDashCharacter, removeWhiteSpace);
            }

            var queryStringSeparator = url.Contains(Constants.UrlSeparators.StartQueryStringsMark) ? Constants.UrlSeparators.LinkQueryStringsMark : Constants.UrlSeparators.StartQueryStringsMark;
            url = $"{url}{queryStringSeparator}{queryStringsKey.Description()}={queryStringValue}";

            return url;
        }

        public static string AppendQueryStrings(string url,
            IEnumerable<KeyValuePair<WebsiteQueryStrings, string>> queryStrings, bool removeWhiteSpace = true)
        {
            foreach (var queryString in queryStrings)
            {
                url = AppendQueryStrings(url, queryString.Key, queryString.Value, removeWhiteSpace);
            }

            return url;
        }

        public static string ExcludeWebsiteQueryString(NameValueCollection queryStrings)
        {
            var websiteQueryStrings = ((WebsiteQueryStrings[])Enum.GetValues(typeof(WebsiteQueryStrings))).ToList();

            var externalQueryStrings =
                from key in queryStrings.Cast<string>()
                from value in queryStrings.GetValues(key)
                where !websiteQueryStrings.Any(x => x.Description().Equals(key))
                select (key, value);

            var externalValues = new StringBuilder();
            foreach (var (key, value) in externalQueryStrings)
            {
                var cleanValue = SiteHtmlHelper.InputEscapedUrl(value, Constants.RegexPatterns.ValuePattern);
                var cleanKey = SiteHtmlHelper.InputEscapedUrl(key, Constants.RegexPatterns.KeyPattern);

                if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(value))
                {
                    continue;
                }

                if (externalValues.Length == 0)
                {
                    externalValues.Append(cleanKey + Constants.UrlSeparators.EqualQueryStringsMark + cleanValue);
                }
                else
                {
                    externalValues.Append(Constants.UrlSeparators.LinkQueryStringsMark + cleanKey + Constants.UrlSeparators.EqualQueryStringsMark + cleanValue);
                }
            }
            return externalValues.ToString();
        }

        public static string RequestQueryString(string queryStringName)
        {
            var httpContextQueryString = HttpContext.Current?.Request.QueryString[queryStringName];

            if (string.IsNullOrWhiteSpace(httpContextQueryString))
            {
                httpContextQueryString = Context.Request?.QueryString[queryStringName];
            }

            return httpContextQueryString ?? string.Empty;
        }

        public static bool QueryStringContainsKey(string key)
        {
            var httpContextQueryString = HttpContext.Current?.Request.QueryString;

            var collection = httpContextQueryString ?? Context.Request?.QueryString;

            if (collection == null || collection.Count <= 0)
            {
                return false;
            }

            return collection.Get(key) != null || collection.AllKeys.Contains(key);
        }

        public static string RemoveSpecialCharacters(this string queryString, bool excludeDashCharacter, bool removeWhiteSpace = true)
        {
            var charactersToBeRemoved = new List<string> { " ", "&", "=", ":", "?", "@", "." };

            if (!removeWhiteSpace)
            {
                charactersToBeRemoved.Remove(" ");
            }

            foreach (var characterToBeRemoved in charactersToBeRemoved)
            {
                queryString = queryString.Replace(characterToBeRemoved, string.Empty);

                if (excludeDashCharacter)
                {
                    queryString = queryString.Replace(Constants.CharactersSettings.DashCharacter, string.Empty);
                }
            }

            return queryString;
        }

        private static bool IsBingParameter(WebsiteQueryStrings queryStringsKey)
        {
            switch (queryStringsKey)
            {
                case WebsiteQueryStrings.SearchBoundaryEntityType:
                case WebsiteQueryStrings.SearchLongitude:
                case WebsiteQueryStrings.SearchLatitude:
                    return true;
                default:
                    return false;
            }
        }
    }
}