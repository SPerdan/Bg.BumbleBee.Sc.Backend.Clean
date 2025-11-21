using BG.Foundation.AzureSearch.Infrastructure.Geolocation.Parsing;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.Azure;
using Sitecore.ContentSearch.Azure.Query;
using Sitecore.ContentSearch.Linq.Common;
using Sitecore.ContentSearch.Linq.Parsing;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace BG.Foundation.AzureSearch.Infrastructure.Geolocation.Mapping
{
    [ExcludeFromCodeCoverage]
    public class LinqToCloudIndexWithGeoLocation<TItem> : LinqToCloudIndex<TItem>
    {
        private readonly QueryOptimizer<CloudQueryOptimizerState> _queryOptimizer;

        public LinqToCloudIndexWithGeoLocation(CloudSearchSearchContext context, IExecutionContext executionContext)
            : this(context, new IExecutionContext[] { executionContext }, new ServiceCollectionClient())
        {

        }

        public LinqToCloudIndexWithGeoLocation(CloudSearchSearchContext context, IExecutionContext[] executionContexts, ServiceCollectionClient serviceCollectionClient)
            : base(context, executionContexts, serviceCollectionClient)
        {
            var parameters =
                new CloudIndexParameters(context.Index.Configuration.IndexFieldStorageValueFormatter, context.Index.Configuration.VirtualFields, context.Index.FieldNameTranslator, typeof(TItem), false, executionContexts, context.Index.Schema, serviceCollectionClient);

            QueryMapper = new CloudSpatialQueryMapper(parameters);
            _queryOptimizer = new SpatialCloudQueryOptimizer();
        }

        protected override QueryMapper<CloudQuery> QueryMapper { get; }

        protected override IQueryOptimizer QueryOptimizer => _queryOptimizer;

        public override IQueryable<TItem> GetQueryable()
        {
            var parser = new ExpressionParserWithGeoLocation(GetType(), ItemType, FieldNameTranslator);

            IQueryable<TItem> queryable = new ExtendedGenericQueryable<TItem, CloudQuery>(this, QueryMapper, QueryOptimizer, FieldNameTranslator, parser);

            (queryable as IHasTraceWriter).TraceWriter = ((IHasTraceWriter)this).TraceWriter;

            foreach (IPredefinedQueryAttribute predefinedQueryAttribute in Enumerable.ToList(
                Enumerable.SelectMany(this.GetTypeInheritance(typeof(TItem)),
                    t => Enumerable.Cast<IPredefinedQueryAttribute>(
                        t.GetCustomAttributes(typeof(IPredefinedQueryAttribute), true)))))
            {
                queryable = predefinedQueryAttribute.ApplyFilter<TItem>(queryable, ValueFormatter);
            }

            return queryable;
        }

        private IEnumerable<Type> GetTypeInheritance(Type type)
        {
            yield return type;
            for (Type baseType = type.BaseType; baseType != (Type)null; baseType = baseType.BaseType)
            {
                yield return baseType;
            }
        }
    }
}