using BG.Foundation.BumbleBeeScSettings.Models.SearchHistory;
using BG.Foundation.Utilities.Extensions;
using Newtonsoft.Json;
using System.Linq;

namespace BG.Foundation.BumbleBeeScSettings.Services
{
    public class BaseSearchHistoryService : IBaseSearchHistoryService
    {
        public BaseSearchHistoryService() { }

        public void Load(out SearchHistory model, string cookie, bool isCompressed = false)
        {
            model = new SearchHistory();
            var searchHistoryData = cookie;
            if (isCompressed)
            {
                searchHistoryData = cookie.Decompress();
            }

            var items = JsonConvert.DeserializeObject<SearchHistory>(searchHistoryData);

            if (items != null)
            {
                model.AddRange(items);
            }
        }

        public void Add(SearchHistory model, SearchHistoryParams item)
        {
            item.Id = 1;
            if (model.Any())
            {
                item.Id = model.Max(x => x.Id) + 1;
            }

            model.Insert(0, item);

            if (model.Count > Constants.SearchHistory.DefaultItemsStoredInSearchHistoryCookie)
            {
                model.RemoveRange(Constants.SearchHistory.DefaultItemsStoredInSearchHistoryCookie,
                    model.Count - Constants.SearchHistory.DefaultItemsStoredInSearchHistoryCookie);
            }
        }

        public string GetEncoded(SearchHistory model)
        {
            return JsonConvert.SerializeObject(model).Compress();
        }
    }
}