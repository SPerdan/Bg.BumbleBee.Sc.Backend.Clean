using BG.Feature.NewsAndInsights.Tests.Helpers;
using Lucene.Net.Search;
using Sitecore.ContentSearch.Linq;
using Sitecore.ContentSearch.Linq.Parsing;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace BG.Feature.NewsAndInsights.Tests.SearchBase
{
    public class SearchProviderQueryable<TElement> : GenericQueryable<TElement, Query>, IOrderedQueryable<TElement>, IQueryProvider
    {
        private readonly EnumerableQuery<TElement> _innerQueryable;

        public new Type ElementType => ((IQueryable)_innerQueryable).ElementType;

        public new Expression Expression => ((IQueryable)_innerQueryable).Expression;

        public new IQueryProvider Provider => this;

        public FacetResults Facets { get; set; }

        public SearchProviderQueryable(IEnumerable<TElement> enumerable)
            : base(null, null, null, null, null, null, null)
        {
            _innerQueryable = new EnumerableQuery<TElement>(enumerable);
        }

        public SearchProviderQueryable(Expression expression)
            : base(null, null, null, null, null, null, null)
        {
            _innerQueryable = new EnumerableQuery<TElement>(expression);
        }

        public IQueryable CreateQuery(Expression expression)
        {
            return new SearchProviderQueryable<TElement>((IEnumerable<TElement>)((IQueryProvider)_innerQueryable).CreateQuery(expression));
        }

        public new IQueryable<TElement1> CreateQuery<TElement1>(Expression expression)
        {
            return (IQueryable<TElement1>)new SearchProviderQueryable<TElement>((IEnumerable<TElement>)((IQueryProvider)_innerQueryable).CreateQuery(expression));
        }

        public object Execute(Expression expression)
        {
            throw new NotImplementedException();
        }

        public new TResult Execute<TResult>(Expression expression)
        {
            var items = this.ToList();
            var facets = NewsHelper.SetFacets();
            object results = new SearchResults<TElement>(items.Select(s => new SearchHit<TElement>(0, s)), 0, facets);
            return (TResult)results;
        }

        public new IEnumerator<TElement> GetEnumerator()
        {
            return ((IEnumerable<TElement>)_innerQueryable).GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
