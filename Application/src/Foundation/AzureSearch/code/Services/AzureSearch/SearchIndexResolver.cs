using Sitecore.ContentSearch;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.AzureSearch.Services.AzureSearch
{
    [Service]
    [ExcludeFromCodeCoverage]
    public class SearchIndexResolver
    {
        public virtual ISearchIndex GetIndex(SitecoreIndexableItem contextItem)
        {
            return ContentSearchManager.GetIndex(contextItem);
        }
    }
}