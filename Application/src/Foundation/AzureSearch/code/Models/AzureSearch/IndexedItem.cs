using Sitecore.ContentSearch;
using Sitecore.ContentSearch.SearchTypes;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.AzureSearch.Models.AzureSearch
{
    [ExcludeFromCodeCoverage]
    public class IndexedItem : SearchResultItem
    {
        [IndexField(Constants.IndexFields.AllTemplates)]
        public List<string> AllTemplates { get; set; }

        [IndexField(Constants.IndexFields.IsLatestVersion)]
        public bool IsLatestVersion { get; set; }

        [IndexField(Templates.PageTemplate.Fields.PageTitle_FieldName)]
        public string PageTitle { get; set; }
    }
}