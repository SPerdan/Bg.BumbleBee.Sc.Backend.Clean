using BG.Foundation.BumbleBeeScSettings.Models.SearchHistory;

namespace BG.Foundation.BumbleBeeScSettings.Services
{
    public interface IBaseSearchHistoryService
    {
        void Load(out SearchHistory model, string cookie, bool isCompressed = false);
        string GetEncoded(SearchHistory model);
    }
}
