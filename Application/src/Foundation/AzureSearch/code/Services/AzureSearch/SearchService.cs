using BG.Foundation.AzureSearch.Models.AzureSearch;
using Sitecore;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.Linq;
using Sitecore.ContentSearch.Linq.Utilities;
using Sitecore.ContentSearch.Utilities;
using Sitecore.Data;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace BG.Foundation.AzureSearch.Services.AzureSearch
{
    public class SearchService<T> where T : IndexedItem
    {
        public ISearchSettings Settings { get; set; }

        public SitecoreIndexableItem ContextItem
        {
            get
            {
                var contextItem = Settings.Root ?? Context.Item;
                Assert.IsNotNull(contextItem, "Could not determine a context item for the search");
                return contextItem;
            }
        }

        public SearchService(ISearchSettings settings)
        {
            Settings = settings;
        }

        public IQueryable<T> AddPaging(IQueryable<T> queryable, IQuery query, int defaultNoOfItems)
        {
            return queryable.Page(query.Page < 0 ? 0 : query.Page - 1, query.NoOfResults <= 0 ? defaultNoOfItems : query.NoOfResults);
        }

        public IQueryable<T> CreateAndInitializeQuery(IProviderSearchContext context)
        {
            var queryable = context.GetQueryable<T>();
            queryable = InitializeQuery(queryable);
            return queryable;
        }

        private IQueryable<T> InitializeQuery(IQueryable<T> queryable)
        {
            queryable = FilterOnLanguage(queryable);
            queryable = FilterOnVersion(queryable);

            if (Settings.Templates != null && Settings.Templates.Any())
            {
                queryable = queryable.Where(GetTemplatePredicates(Settings.Templates));
            }

            return queryable;
        }

        private Expression<Func<T, bool>> GetTemplatePredicates(IEnumerable<ID> templates)
        {
            var expression = PredicateBuilder.False<T>();
            foreach (var template in templates)
            {
                expression = expression.Or(i => i.AllTemplates.Contains(IdHelper.NormalizeGuid(template)));
            }
            return expression;
        }

        public IQueryable<T> FilterOnLanguage(IQueryable<T> queryable)
        {
            queryable = queryable.Filter(item => item.Language == Context.Language.Name);
            return queryable;
        }

        public IQueryable<T> FilterOnVersion(IQueryable<T> queryable)
        {
            queryable = queryable.Filter(item => item.IsLatestVersion);
            return queryable;
        }
    }
}