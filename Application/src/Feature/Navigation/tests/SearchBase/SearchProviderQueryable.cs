using Lucene.Net.Search;
using Sitecore.ContentSearch.Linq;
using Sitecore.ContentSearch.Linq.Parsing;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace BG.Feature.Navigation.Tests.SearchBase
{
    public class SearchProviderQueryable<TElement> : GenericQueryable<TElement, Query>, IOrderedQueryable<TElement>, IQueryProvider
    {
        private readonly EnumerableQuery<TElement> _innerQueryable;

        public new Expression Expression => ((IQueryable)_innerQueryable).Expression;

        public new IQueryProvider Provider => this;

        public SearchProviderQueryable(IEnumerable<TElement> enumerable)
            : base(null, null, null, null, null, null, null)
        {
            _innerQueryable = new EnumerableQuery<TElement>(enumerable);
        }

        public new IQueryable<TElement1> CreateQuery<TElement1>(Expression expression)
        {
            return (IQueryable<TElement1>)new SearchProviderQueryable<TElement>((IEnumerable<TElement>)((IQueryProvider)_innerQueryable).CreateQuery(expression));
        }

        public new TResult Execute<TResult>(Expression expression)
        {
            var items = this.ToArray();
            object results = new SearchResults<TElement>(items.Select(s => new SearchHit<TElement>(0, s)), 0);
            return (TResult)results;
        }

        public new IEnumerator<TElement> GetEnumerator()
        {
            return ((IEnumerable<TElement>)_innerQueryable).GetEnumerator();
        }
    }
}
