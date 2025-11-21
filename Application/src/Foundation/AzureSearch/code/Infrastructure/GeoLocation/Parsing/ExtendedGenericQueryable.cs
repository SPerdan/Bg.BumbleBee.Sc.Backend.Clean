using BG.Foundation.AzureSearch.Infrastructure.Geolocation.Common;
using Sitecore.ContentSearch.Linq.Common;
using Sitecore.ContentSearch.Linq.Indexing;
using Sitecore.ContentSearch.Linq.Parsing;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;

namespace BG.Foundation.AzureSearch.Infrastructure.Geolocation.Parsing
{
    [ExcludeFromCodeCoverage]
    public class ExtendedGenericQueryable<TElement, TQuery> : GenericQueryable<TElement, TQuery>
    {
        private IExpressionParser ExpressionParser { get; }

        public ExtendedGenericQueryable(Index<TElement, TQuery> index, QueryMapper<TQuery> queryMapper, IQueryOptimizer queryOptimizer, FieldNameTranslator fieldNameTranslator, IExpressionParser parser)
            : base(index, queryMapper, queryOptimizer, fieldNameTranslator, parser)
        {
            ExpressionParser = parser;
        }

        protected ExtendedGenericQueryable(Index<TQuery> index, QueryMapper<TQuery> queryMapper, IQueryOptimizer queryOptimizer, Expression expression, Type itemType, FieldNameTranslator fieldNameTranslator, IExpressionParser parser)
            : base(index, queryMapper, queryOptimizer, expression, itemType, fieldNameTranslator, parser)
        {
        }

        public override IQueryable<TElement1> CreateQuery<TElement1>(Expression expression)
        {
            var genericQueryable = new ExtendedGenericQueryable<TElement1, TQuery>(Index, QueryMapper, QueryOptimizer, expression, ItemType, FieldNameTranslator, ExpressionParser);
            ((IHasTraceWriter)genericQueryable).TraceWriter = ((IHasTraceWriter)this).TraceWriter;
            return genericQueryable;
        }

        protected override TQuery GetQuery(Expression expression)
        {
            Trace(expression, Constants.Geolocation.TraceExpression);
            var indexQuery = new ExpressionParserWithGeoLocation(typeof(TElement), ItemType, FieldNameTranslator).Parse(expression);
            Trace(indexQuery, Constants.Geolocation.TraceRawQuery);
            var optimizedQuery = QueryOptimizer.Optimize(indexQuery);
            Trace(optimizedQuery, Constants.Geolocation.TraceOptimizedQuery);
            var nativeQuery = QueryMapper.MapQuery(optimizedQuery);
            Trace(new GenericDumpable(nativeQuery), Constants.Geolocation.TraceNativeQuery);
            return nativeQuery;
        }
    }
}