using BG.Foundation.BumbleBeeScSettings.Services;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.BumbleBeeScSettings.Models.SearchHistory
{
    [ExcludeFromCodeCoverage]
    public class SearchHistory : List<SearchHistoryParams>
    {
        public SearchHistory() { }

        public new void Add(SearchHistoryParams item)
        {
            var baseSearchHistoryService = new BaseSearchHistoryService();
            baseSearchHistoryService.Add(this, item);
        }
    }
}