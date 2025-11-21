using System;
using System.Linq;
using BG.Foundation.MultiSite;
using Sitecore.Caching;
using Sitecore.Configuration;
using Sitecore.Data;
using Sitecore.Data.Events;
using Sitecore.Diagnostics;
using Sitecore.Events;
using Sitecore.Publishing;

namespace BG.Foundation.Multisite.Infrastructure.Sites
{
    public class PublishEndProcessor
    {
        public void OnSitesPublishedContentManagement(object sender, EventArgs eventArgs)
        {
            Assert.ArgumentNotNull(sender, nameof(sender));
            Assert.ArgumentNotNull((object)eventArgs, nameof(eventArgs));

            if (!(eventArgs is SitecoreEventArgs scArgs))
            {
                Log.Info("PublishEndProcessor: eventArgs not SitecoreEventArgs", (object)this);
                return;
            }

            if (!(scArgs.Parameters[0] is Publisher publisher))
            {
                Log.Info("PublishEndProcessor: eventArgs not Publisher", (object)this);
                return;
            }

            try
            {
                var rootItem = publisher.Options.RootItem.Paths.FullPath.Split(new string[] { "/Home" }, StringSplitOptions.None)[0].ToLower();

                ClearCache(rootItem);
            }
            catch (Exception ex)
            {
                Log.Error($"Multisite HtmlCacheClearer PublishEndProcessor:: {ex.Message}", (object)this);
            }
        }

        public void OnSitesPublishedContentDelivery(object sender, EventArgs eventArgs)
        {
            Assert.ArgumentNotNull(sender, nameof(sender));
            Assert.ArgumentNotNull((object)eventArgs, nameof(eventArgs));

            if (!(eventArgs is PublishEndRemoteEventArgs scArgs))
            {
                Log.Info("PublishEndProcessor: eventArgs not PublishEndRemoteEventArgs", (object)this);
                return;
            }

            try
            {
                var db = Factory.GetDatabase(Constants.KeyWords.Web);

                if (db == null)
                {
                    Log.Info($"PublishEndProcessor: database is null", (object)this);
                    return;
                }

                var rootItem = db.GetItem(new ID(scArgs.RootItemId)).Paths.FullPath.Split(new[] { "/Home" }, StringSplitOptions.None)[0].ToLower();

                ClearCache(rootItem);
            }
            catch (Exception ex)
            {
                Log.Error($"Multisite HtmlCacheClearer PublishEndProcessor: {ex.Message}", (object)this);
            }
        }

        private void ClearCache(string rootItem)
        {
            var excludedSites = Settings.GetSetting(Constants.Settings.ExcludedSites, string.Empty).Split(',');
            var sitesInfo = Factory.GetSiteInfoList().Where(t=> !excludedSites.Contains(t.Name)).ToList();

            if (rootItem == null)
            {
                Log.Info($"PublishEndProcessor: unknown published item.", (object)this);
                return;
            }

            var sites = sitesInfo.Where(t => t.RootPath.ToLower() == rootItem).ToList();

            if (!sites.Any())
            {
                sites = sitesInfo;
            }

            Log.Info($"Multisite HtmlCacheClearer clearing HTML caches for ({sites.Count()}) site/sites.", (object)this);

            foreach (var site in sites.Select(item => Factory.GetSite(item.Name)).Where(site => site != null))
            {
                CacheManager.GetHtmlCache(site)?.Clear();
            }

            Log.Info("Multisite HtmlCacheClearer done.", (object)this);
        }
    }
}