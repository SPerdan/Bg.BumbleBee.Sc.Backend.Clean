using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BG.Foundation.Utilities.Extensions
{
    public static class UriExtensions
    {
        public static Uri GetUriWithParameters(this Uri uri, Dictionary<string, string> queryParams = null)
        {
            var builder = new UriBuilder(uri);
            if (queryParams != null && queryParams.Count > 0)
            {
                var query = HttpUtility.ParseQueryString(builder.Query);
                foreach (var item in queryParams)
                {
                    query[item.Key] = item.Value;
                }
                builder.Query = query.ToString();
            }
            return builder.Uri;
        }
    }
}