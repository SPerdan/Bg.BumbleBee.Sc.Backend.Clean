using BG.Feature.Redirect.Enums;
using BG.Feature.Redirect.Models;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore;
using Sitecore.Configuration;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.Pipelines.HttpRequest;
using Sitecore.Text;
using Sitecore.Web;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Caching;
using BG.Feature.Redirect.Helpers;

namespace BG.Feature.Redirect.Services
{
    [ExcludeFromCodeCoverage]
    public class RedirectMapResolverService : HttpRequestProcessor
    {
        private string AllMappingsPrefix => string.Format("{0}AllMappings-{1}-{2}-{3}", "Scientist-Redirect-", Context.Database.Name, GetRedirectSiteName(), Context.Language.Name);

        public int CacheExpiration { get; set; }

        protected virtual List<RedirectMapping> MappingsMap
        {
            get
            {
                if (!(HttpRuntime.Cache[AllMappingsPrefix] is List<RedirectMapping> mappingsMap))
                {
                    mappingsMap = new List<RedirectMapping>();
                    string property = Constants.Redirect.RedirectSettingsId;
                    Item obj1 = string.IsNullOrEmpty(property) ? null : Context.Database.GetItem(property);
                    if (obj1 != null)
                    {
                        Item[] array = ((IEnumerable<Item>)obj1.Axes.GetDescendants()).Where(i => MediaItemHelper.InheritsFrom(i, Templates.RedirectMap.ID)).ToArray();
                        Array.Sort(array, new TreeComparerService());
                        foreach (Item obj2 in array)
                        {
                            RedirectType result;
                            if (Enum.TryParse(obj2[Templates.RedirectMap.Fields.RedirectType], out result))
                            {
                                bool flag1 = MainUtil.GetBool(obj2[Templates.RedirectMap.Fields.PreserveQueryString], false);
                                var domain = obj2[Templates.RedirectMap.Fields.Domain];
                                UrlString urlString = new UrlString()
                                {
                                    Query = obj2[Templates.RedirectMap.Fields.UrlMapping]
                                };
                                foreach (string key in urlString.Parameters.Keys)
                                {
                                    if (!string.IsNullOrEmpty(key))
                                    {
                                        string parameter = urlString.Parameters[key];
                                        if (!string.IsNullOrEmpty(parameter))
                                        {
                                            string text = HttpUtility.UrlDecode(key.ToLower(), Encoding.UTF8);
                                            bool flag2 = text.StartsWith("^") && text.EndsWith("$");
                                            if (!flag2)
                                            {
                                                text = EnsureSlashes(text);
                                            }
                                            string str = (HttpUtility.UrlDecode(HttpUtility.UrlDecode(parameter.ToLower(), Encoding.UTF8).ToLower(), Encoding.UTF8).ToLower() ?? string.Empty).TrimStart('^').TrimEnd('$');
                                            mappingsMap.Add(new RedirectMapping()
                                            {
                                                RedirectType = result,
                                                PreserveQueryString = flag1,
                                                Pattern = text,
                                                Target = str,
                                                Domain = domain,
                                                IsRegex = flag2
                                            });
                                        }
                                    }
                                }
                            }
                            else
                                Log.Info(string.Format("Redirect map {0} does not specify redirect type.", obj2.Paths.FullPath), this);
                        }
                    }
                    if (CacheExpiration > 0)
                    {
                        Cache cache = HttpRuntime.Cache;
                        string allMappingsPrefix = AllMappingsPrefix;
                        DateTime utcNow = DateTime.UtcNow;
                        cache.Add(allMappingsPrefix, mappingsMap, null, utcNow.AddMinutes(CacheExpiration), TimeSpan.Zero, CacheItemPriority.Normal, null);
                    }
                }
                return GetRedirectForDomain(mappingsMap);
            }
        }

        private string ResolvedMappingsPrefix => string.Format("{0}ResolvedMappings-{1}-{2}-{3}", "Scientist-Redirect-", Context.Database.Name, Context.Site.Name, Context.Language.Name);

        private string EnsureSlashes(string text) => StringUtil.EnsurePostfix('/', StringUtil.EnsurePrefix('/', text));

        protected virtual RedirectMapping FindMapping(string filePath)
        {
            RedirectMapping mapping = null;
            using (List<RedirectMapping>.Enumerator enumerator = MappingsMap.GetEnumerator())
            {
                try
                {
                    while (enumerator.MoveNext())
                    {
                        RedirectMapping current = enumerator.Current;
                        if (!current.IsRegex && current.Pattern == filePath || current.IsRegex && current.Regex.IsMatch(filePath))
                        {
                            mapping = current;
                            return mapping;
                        }
                    }
                    return null;
                }
                catch (Exception ex)
                {
                    Log.Error(ex.Message, ex, this);
                }
            }
            return mapping;
        }

        protected virtual RedirectMapping GetResolvedMapping(string filePath) => !(HttpRuntime.Cache[ResolvedMappingsPrefix] is Dictionary<string, RedirectMapping> dictionary) || !dictionary.ContainsKey(filePath) || IsRegexMatch(filePath, dictionary) ? null : dictionary[filePath];

        protected virtual string GetTargetUrl(RedirectMapping mapping, string input)
        {
            
            return RedirectHelper.GetTargetUrl(mapping, input, HttpContext.Current.Request.Url.Query, Context.Site.VirtualFolder);
        }

        protected virtual bool IsFile(string filePath) => string.IsNullOrEmpty(filePath) || WebUtil.IsExternalUrl(filePath) || File.Exists(HttpContext.Current.Server.MapPath(filePath));

        public override void Process(HttpRequestArgs args)
        {
            if (Context.Item != null || Context.Database == null || Context.Site == null || IsFile(Context.Request.FilePath) || Context.PageMode.IsExperienceEditor || Context.PageMode.IsPreview)
                return;
            string str = EnsureSlashes(Context.Request.FilePath.ToLower());
            RedirectMapping mapping = GetResolvedMapping(str);
            bool flag = mapping != null;
            if (mapping == null)
                mapping = FindMapping(str);
            if (mapping != null && !flag)
            {
                if (!(HttpRuntime.Cache[ResolvedMappingsPrefix] is Dictionary<string, RedirectMapping> dictionary1))
                    dictionary1 = new Dictionary<string, RedirectMapping>();
                Dictionary<string, RedirectMapping> dictionary2 = dictionary1;
                dictionary2[str] = mapping;
                Cache cache = HttpRuntime.Cache;
                string resolvedMappingsPrefix = ResolvedMappingsPrefix;
                DateTime utcNow = DateTime.UtcNow;
                cache.Add(resolvedMappingsPrefix, dictionary2, null, utcNow.AddMinutes(CacheExpiration), TimeSpan.Zero, CacheItemPriority.Normal, null);
            }
            if (mapping == null || HttpContext.Current == null)
                return;
            string targetUrl = GetTargetUrl(mapping, str);
            if (mapping.RedirectType == RedirectType.Redirect301)
            {
                Redirect301(HttpContext.Current.Response, targetUrl, mapping.Domain);
            }
            if (mapping.RedirectType == RedirectType.Redirect302)
                HttpContext.Current.Response.Redirect(string.IsNullOrEmpty(mapping.Domain) ? targetUrl : string.Concat(mapping.Domain, targetUrl), true);
            if (mapping.RedirectType == RedirectType.ServerTransfer)
                HttpContext.Current.Server.TransferRequest(string.IsNullOrEmpty(mapping.Domain) ? targetUrl : string.Concat(mapping.Domain, targetUrl));
        }

        protected virtual void Redirect301(HttpResponse response, string url, string domain)
        {
            HttpCookieCollection cookieCollection = new HttpCookieCollection();
            for (int index = 0; index < response.Cookies.Count; ++index)
            {
                HttpCookie cookie = response.Cookies[index];
                if (cookie != null)
                    cookieCollection.Add(cookie);
            }
            response.Clear();
            for (int index = 0; index < cookieCollection.Count; ++index)
            {
                HttpCookie cookie = cookieCollection[index];
                if (cookie != null)
                    response.Cookies.Add(cookie);
            }
            response.Status = "301 Moved Permanently";
            response.AddHeader("Location", string.IsNullOrEmpty(domain) ? url : string.Concat(domain, url));
            response.End();
        }

        private bool IsRegexMatch(string filePath, Dictionary<string, RedirectMapping> redirectMapping)
        {
            foreach (var item in redirectMapping)
            {
                var regex = item.Value.Pattern;

                var match = Regex.Match(filePath, regex);
                if (match.Success && match.Value.Length == filePath.Length)
                {
                    return true;
                }
            }
            return false;
        }

        private string GetRedirectSiteName()
        {
            var redirectSiteNameItem = ItemExtensions.GetItemByPath(Settings.GetSetting(Constants.Redirect.RedirectSiteName), false);
            if (redirectSiteNameItem != null)
            {
                var siteName = redirectSiteNameItem.Fields[Templates.Redirect.Fields.RedirectSiteName];

                return string.IsNullOrEmpty(siteName.Value) ? Constants.Redirect.DefaultRedirectSiteName : siteName.Value;
            }
            return Constants.Redirect.DefaultRedirectSiteName;
        }

        private List<RedirectMapping> GetRedirectForDomain(List<RedirectMapping> redirects)
        {
            var currentRequest = new Uri(HttpContext.Current.Request.Url.ToString()).GetLeftPart(UriPartial.Authority);
            var groupWebSite = Context.Database.GetItem(Templates.GroupWebSiteItem.ID);
            var domain = string.Empty;
            if (groupWebSite != null)
            {
                domain = groupWebSite[Templates.GroupWebSiteItem.Fields.Domain];
            }
            else
            {
                return new List<RedirectMapping>();
            }

            if (!string.IsNullOrEmpty(domain) && currentRequest.Contains(domain))
            {
                return redirects.Where(x => (string.IsNullOrEmpty(x.Domain) && currentRequest.Contains(domain)) || currentRequest.Contains(x.Domain)).ToList();
            }

            else
            {
                return redirects.Where(x => !string.IsNullOrEmpty(x.Domain) && currentRequest.Contains(x.Domain)).ToList();
            }
        }
    }
}