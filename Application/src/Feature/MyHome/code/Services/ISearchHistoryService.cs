using BG.Feature.MyHome.Models.SavedSearchesAndSearchHistory;
using BG.Foundation.EntityFramework.Models;
using BG.Foundation.JsonResults.Models.TableConfigurations;
using System;

namespace BG.Feature.MyHome.Services
{
    public interface ISearchHistoryService
    {
        ITableData<SearchHistoryData> GetSearchHistory(string searchPageUrl);
        ITableData<SavedSearchesData> GetSavedSearches(string searchPageUrl);
        void DeleteSavedSearch(string id);
        bool ClearSearchHistoryData(string type);
        Guid GetUserId();
        Guid GetContactId();
        void SaveSearch(SavedSearches savedSearches);
        string ReplaceValues(string value, string check, string replacingValue);
        void ManageAlertById(string id, bool isAlert);
    }
}
