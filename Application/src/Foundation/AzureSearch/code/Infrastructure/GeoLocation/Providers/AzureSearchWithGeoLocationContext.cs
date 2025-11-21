using BG.Foundation.AzureSearch.Infrastructure.Geolocation.Mapping;
using Sitecore.Abstractions;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.Azure;
using Sitecore.ContentSearch.Diagnostics;
using Sitecore.ContentSearch.Linq.Common;
using Sitecore.ContentSearch.Pipelines.QueryGlobalFilters;
using Sitecore.ContentSearch.SearchTypes;
using Sitecore.ContentSearch.Security;
using Sitecore.ContentSearch.Utilities;
using Sitecore.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace BG.Foundation.AzureSearch.Infrastructure.Geolocation.Providers
{
    [ExcludeFromCodeCoverage]
    public class AzureSearchWithGeoLocationContext : CloudSearchSearchContext, IProviderSearchContext
    {
        private readonly ServiceCollectionClient _collectionClient;

        private readonly IContentSearchConfigurationSettings _contentSearchSettings;

        public AzureSearchWithGeoLocationContext(CloudSearchProviderIndex index, ServiceCollectionClient collectionClient, SearchSecurityOptions options = SearchSecurityOptions.EnableSecurityCheck)
            : base(collectionClient, options)
        {
            Assert.ArgumentNotNull(collectionClient, Constants.Geolocation.Index);
            Assert.ArgumentNotNull(options, Constants.Geolocation.Options);
            _collectionClient = collectionClient;
            _contentSearchSettings = index.Locator.GetInstance<IContentSearchConfigurationSettings>();
        }

        public new IQueryable<TItem> GetQueryable<TItem>()
        {
            return GetQueryable<TItem>(new IExecutionContext[0]);
        }

        public new IQueryable<TItem> GetQueryable<TItem>(IExecutionContext executionContext)
        {
            return GetQueryable<TItem>(new IExecutionContext[1]
              {
                executionContext
              });
        }

        public new IQueryable<TItem> GetQueryable<TItem>(params IExecutionContext[] executionContexts)
        {
            var linqToSolrIndex = new LinqToCloudIndexWithGeoLocation<TItem>(this, executionContexts, _collectionClient);
            if (_contentSearchSettings.EnableSearchDebug())
                ((IHasTraceWriter)linqToSolrIndex).TraceWriter = new LoggingTraceWriter(SearchLog.Log);

            var queryable = linqToSolrIndex.GetQueryable();
            if (typeof(TItem).IsAssignableFrom(typeof(SearchResultItem)))
            {
                var globalFiltersArgs = new QueryGlobalFiltersArgs(linqToSolrIndex.GetQueryable(), typeof(TItem), executionContexts.ToList());
                Index.Locator.GetInstance<BaseCorePipelineManager>().Run(Constants.Geolocation.GetGlobalLinqFiltersPipeline, globalFiltersArgs);
                queryable = (IQueryable<TItem>)globalFiltersArgs.Query;
            }
            return queryable;
        }
    }
}