using BG.Foundation.EntityFramework.Models;
using System;
using System.Collections.Generic;

namespace BG.Foundation.EntityFramework.Services
{
    public interface ISavedFavoritesService
    {
        IList<SavedFavorites> GetSavedDevelopmentsByUser(Guid userId, string type);
        IList<SavedFavorites> GetSavedFavorites(List<string> types);
        void Save(SavedFavorites savedFavorites);
        void Remove(Guid userId, string itemId, string type);
        bool IsDataAlreadySaved(Guid userId, string developmentId, string phaseId, string propertyId);
        bool IsSuccess { get; set; }
        void RemoveAllByUserId(Guid userId);
        void RemoveAllByList(IEnumerable<SavedFavorites> savedFavorites);
    }
}
