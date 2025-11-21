using Sitecore;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.Links;
using Sitecore.Pipelines.HttpRequest;
using Sitecore.Sites;
using Sitecore.Web;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Caching;
using BG.Feature.Redirect.Models;
using System.Linq;
using Sitecore.StringExtensions;
using BG.Foundation.BumbleBeeScSettings.Extensions;

namespace BG.Feature.Redirect.Services
{
    public class RedirectItemService : HttpRequestProcessor
    {
        public int CacheExpiration { get; set; }

        private string AllMappingsPrefix => string.Format("{0}AllRedirectMappings-{1}-{2}-{3}", (object)"Scientist-Redirect-", (object)Context.Database.Name, (object)Context.Site.Name, (object)Context.Language.Name);

        protected virtual string GetRedirectUrl(Item redirectItem)
        {
            LinkField field = (LinkField)redirectItem.Fields[Templates.Redirect.Fields.RedirectUrl];
            string redirectUrl = (string)null;
            if (field != null)
            {
                if (!field.IsInternal || field.TargetItem == null)
                {
                    redirectUrl = !field.IsMediaLink || field.TargetItem == null ? field.Url : MediaItemHelper.GetMediaUrl(field.TargetItem);
                }
                else
                {
                    SiteInfo siteInfo = Context.Site.SiteInfo;
                    UrlOptions defaultOptions = UrlOptions.DefaultOptions;
                    defaultOptions.Site = SiteContextFactory.GetSiteContext(siteInfo.Name);
                    defaultOptions.AlwaysIncludeServerUrl = true;
                    redirectUrl = LinkManager.GetItemUrl(field.TargetItem, defaultOptions) + (string.IsNullOrEmpty(field.QueryString) ? "" : "?" + field.QueryString);
                }
            }
            return redirectUrl;
        }

        protected virtual string GetTargetItemId(Item targetItem)
        {
            LinkField field = (LinkField)targetItem.Fields[Templates.Redirect.Fields.TargetItem];
            string targetItemId = string.Empty;
            if (field != null && field.IsInternal && !string.IsNullOrEmpty(field.Value))
                targetItemId = RedirectItemService.GetItemIdByPath(field.Value);
            return targetItemId;
        }

        public static string GetItemIdByPath(string path)
        {
            Item obj = Context.Database.SelectSingleItem(path);
            return obj != null ? obj.ID.ToString() : string.Empty;
        }

        private string ResolvedRedirectPrefix => string.Format("{0}ResolvedRedirect-{1}-{2}-{3}", (object)"Scientist-Redirect-", (object)Context.Database.Name, (object)Context.Site.Name, (object)Context.Language.Name);

        protected virtual RedirectItem GetResolvedMapping(string ItemId) => !(HttpRuntime.Cache[this.ResolvedRedirectPrefix] is Dictionary<string, RedirectItem> dictionary) || !dictionary.ContainsKey(ItemId) ? (RedirectItem)null : dictionary[ItemId];

        protected virtual List<RedirectItem> MappingsMap
        {
            get
            {
                if (!(HttpRuntime.Cache[this.AllMappingsPrefix] is List<RedirectItem> mappingsMap))
                {
                    mappingsMap = new List<RedirectItem>();
                    string property = Context.Site.Properties["redirectSettingsId"];
                    Item obj1 = string.IsNullOrEmpty(property) ? (Item)null : Context.Database.GetItem(property);
                    if (obj1 != null)
                    {
                        Item[] array = ((IEnumerable<Item>)obj1.Axes.GetDescendants()).Where<Item>((Func<Item, bool>)(i => MediaItemHelper.InheritsFrom(i,Templates.Redirect.ID))).ToArray<Item>();
                        Array.Sort<Item>(array, (IComparer<Item>)new TreeComparerService());
                        foreach (Item obj2 in array)
                        {
                            string targetItemId = this.GetTargetItemId(obj2);
                            string redirectUrl = this.GetRedirectUrl(obj2);
                            if (!string.IsNullOrEmpty(targetItemId) && !string.IsNullOrEmpty(redirectUrl))
                                mappingsMap.Add(new RedirectItem()
                                {
                                    RedirectUrl = redirectUrl,
                                    TargetItemId = targetItemId
                                });
                        }
                    }
                    if (this.CacheExpiration > 0)
                    {
                        Cache cache = HttpRuntime.Cache;
                        string allMappingsPrefix = this.AllMappingsPrefix;
                        DateTime utcNow = DateTime.UtcNow;
                        cache.Add(allMappingsPrefix, (object)mappingsMap, (CacheDependency)null, utcNow.AddMinutes((double)this.CacheExpiration), TimeSpan.Zero, CacheItemPriority.Normal, (CacheItemRemovedCallback)null);
                    }
                }
                return mappingsMap;
            }
        }

        protected virtual RedirectItem FindMapping(string itemId)
        {
            RedirectItem mapping = (RedirectItem)null;
            foreach (RedirectItem mappings in this.MappingsMap)
            {
                if (itemId == mappings.TargetItemId)
                {
                    mapping = mappings;
                    return mapping;
                }
            }
            return mapping;
        }

        public override void Process(HttpRequestArgs args)
        {
            Item obj = Context.Item;
            if (Context.Database == null || obj == null || Context.PageMode.IsExperienceEditor || Context.PageMode.IsPreview)
                return;
            string str = obj.ID.ToString();
            RedirectItem redirect = this.GetResolvedMapping(str);
            bool flag = redirect != null;
            if (redirect == null)
                redirect = this.FindMapping(str);
            if (redirect != null && !flag)
            {
                if (!(HttpRuntime.Cache[this.ResolvedRedirectPrefix] is Dictionary<string, RedirectItem> dictionary1))
                    dictionary1 = new Dictionary<string, RedirectItem>();
                Dictionary<string, RedirectItem> dictionary2 = dictionary1;
                dictionary2[str] = redirect;
                Cache cache = HttpRuntime.Cache;
                string resolvedRedirectPrefix = this.ResolvedRedirectPrefix;
                DateTime utcNow = DateTime.UtcNow;
                cache.Add(resolvedRedirectPrefix, (object)dictionary2, (CacheDependency)null, utcNow.AddMinutes((double)this.CacheExpiration), TimeSpan.Zero, CacheItemPriority.Normal, (CacheItemRemovedCallback)null);
            }
            if (redirect == null || HttpContext.Current == null || redirect.RedirectUrl.IsNullOrEmpty())
                return;
            HttpContext.Current.Response.Redirect(redirect.RedirectUrl, true);
            args.AbortPipeline();
        }
    }
}