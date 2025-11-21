using BG.Feature.MyHomePlus.Repositories.ApiRepositories;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Data.Items;
using Sitecore.Links;
using Sitecore.Sites;
using System;
using System.Linq;
using System.Web.Mvc;

namespace BG.Feature.MyHomePlus.Infrastructure.Fields
{
    public class MhpDomainUrlField : AbstractComputedIndexField
    {
        private IMhpApiRepository MhpApiRepository { get; set; }

        public MhpDomainUrlField()
        {
            MhpApiRepository = DependencyResolver.Current.GetService<IMhpApiRepository>();
        }
        public override object ComputeFieldValue(IIndexable indexable)
        {
            Item item = (indexable as SitecoreIndexableItem);

            if (item == null || item.TemplateID != Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage)
            {
                return null;
            }

            var siteInfo = SiteContextFactory.Sites
                .Where(x => !string.IsNullOrEmpty(x.RootPath) && item.Paths.FullPath.StartsWith(x.RootPath, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(s => s.RootPath.Length)
                .FirstOrDefault();

            if (siteInfo == null)
            {
                return null;
            }

            using (new SiteContextSwitcher(new SiteContext(siteInfo)))
            {
                var itemPath = LinkManager.GetItemUrl(item);
                var itemUriBuilder = new UriBuilder(itemPath);


                if (MhpApiRepository == null)
                {
                    MhpApiRepository = new MhpApiRepository();
                }

                var fullPath = MhpApiRepository.ComposeExternalUrl(itemUriBuilder.Path);

                return fullPath;
            }
        }
    }
}