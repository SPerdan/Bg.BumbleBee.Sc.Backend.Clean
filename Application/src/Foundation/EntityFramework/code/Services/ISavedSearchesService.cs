using BG.Foundation.EntityFramework.Models;
using System;
using System.Collections.Generic;

namespace BG.Foundation.EntityFramework.Services
{
    public interface ISavedSearchesService
    {
        void Save(SavedSearches savedSearches);

        void Update(SavedSearches savedSearches);

        void Remove(Guid userId, string itemId);

        bool RemoveAllByUser(Guid userId);

        bool IsDataAlreadySaved(Guid userId,
            string savedPrice,
            string savedPropertyType,
            string savedNoOfBedrooms,
            string savedSearchText);

        SavedSearches GetSavedEntryItem(SavedSearches savedSearches);

        SavedSearches GetSavedEntryItem(Guid savedSearchId);

        IList<SavedSearches> GetSavedSearchesByUser(Guid userId);

        SavedSearches GetEntryById(string itemId);

        IEnumerable<SavedSearches> GetSavedSearchesWithAlerts();
        bool IsSuccess { get; set; }
    }
}
