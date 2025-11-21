using BG.Foundation.BumbleBeeScSettings;
using BG.Foundation.EntityFramework.Models;
using BG.Foundation.EntityFramework.Repositories;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BG.Foundation.EntityFramework.Services
{
    public class SavedFavoritesService : ISavedFavoritesService
    {
        private readonly ISavedFavoritesRepository _savedFavoritesRepository;
        public bool IsSuccess { get; set; }

        public SavedFavoritesService(ISavedFavoritesRepository savedFavoritesRepository)
        {
            _savedFavoritesRepository = savedFavoritesRepository;
        }

        public IList<SavedFavorites> GetSavedDevelopmentsByUser(Guid userId, string type)
        {
            var savedData = new List<SavedFavorites>();

            if (userId != Guid.Empty)
            {
                savedData = _savedFavoritesRepository.Get(x => x.UserId == userId
                                                               && (type.Equals(Constants.SavedFavoritePropertiesTypes.Development, StringComparison.CurrentCultureIgnoreCase) && !(x.DynamicsDevelopmentId == null || x.DynamicsDevelopmentId.Trim() == string.Empty)
                                                               || type.Equals(Constants.SavedFavoritePropertiesTypes.Phase, StringComparison.CurrentCultureIgnoreCase) && !(x.DynamicsPhaseId == null || x.DynamicsPhaseId.Trim() == string.Empty)
                                                               || type.Equals(Constants.SavedFavoritePropertiesTypes.Property, StringComparison.CurrentCultureIgnoreCase) && !(x.DynamicsPropertyId == null || x.DynamicsPropertyId.Trim() == string.Empty)), q => q.OrderBy(s => s.SavedDate))
                    .ToList();
            }

            return savedData;
        }

        public IList<SavedFavorites> GetSavedFavorites(List<string> types)
        {
            var savedData = new List<SavedFavorites>();
            try
            {
                savedData = _savedFavoritesRepository.Get(x => types.Any(i => i.Equals(Constants.SavedFavoritePropertiesTypes.Development, StringComparison.CurrentCultureIgnoreCase)) && !(x.DynamicsDevelopmentId == null || x.DynamicsDevelopmentId.Trim() == string.Empty)
                                                               || types.Any(i => i.Equals(Constants.SavedFavoritePropertiesTypes.Phase, StringComparison.CurrentCultureIgnoreCase)) && !(x.DynamicsPhaseId == null || x.DynamicsPhaseId.Trim() == string.Empty)
                                                               || types.Any(i => i.Equals(Constants.SavedFavoritePropertiesTypes.Property, StringComparison.CurrentCultureIgnoreCase)) && !(x.DynamicsPropertyId == null || x.DynamicsPropertyId.Trim() == string.Empty), q => q.OrderBy(s => s.SavedDate))
                    .ToList();

                return savedData;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return savedData;
        }

        public void Save(SavedFavorites savedFavorites)
        {
            var isSaved = IsDataAlreadySaved(savedFavorites.UserId, savedFavorites.DynamicsDevelopmentId,
                  savedFavorites.DynamicsPhaseId, savedFavorites.DynamicsPropertyId);

            if (isSaved)
            {
                return;
            }

            var savedFavoritesEntry = new SavedFavorites
            {
                Id = savedFavorites.Id,
                UserId = savedFavorites.UserId,
                DynamicsDevelopmentId = savedFavorites.DynamicsDevelopmentId,
                DynamicsPhaseId = savedFavorites.DynamicsPhaseId,
                DynamicsPropertyId = savedFavorites.DynamicsPropertyId,
                SavedDate = savedFavorites.SavedDate
            };

            try
            {
                _savedFavoritesRepository.Insert(savedFavoritesEntry, true);
                IsSuccess = true;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
                IsSuccess = false;
            }
        }

        public void Remove(Guid userId, string itemId, string type)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return;
            }

            try
            {
                var savedProperty = _savedFavoritesRepository.Get(x => x.UserId == userId
                    && (type.Equals(Constants.SavedFavoritePropertiesTypes.Development, StringComparison.CurrentCultureIgnoreCase) && x.DynamicsDevelopmentId == itemId
                        || type.Equals(Constants.SavedFavoritePropertiesTypes.Phase, StringComparison.CurrentCultureIgnoreCase) && x.DynamicsPhaseId == itemId
                        || type.Equals(Constants.SavedFavoritePropertiesTypes.Property, StringComparison.CurrentCultureIgnoreCase) && x.DynamicsPropertyId == itemId)).FirstOrDefault();

                if (savedProperty != null)
                {
                    _savedFavoritesRepository.Delete(savedProperty, true);
                }

                IsSuccess = true;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
                IsSuccess = false;
            }
        }

        public void RemoveAllByUserId(Guid userId)
        {
            try
            {
                var savedFavorites = _savedFavoritesRepository.Get(x => x.UserId == userId);

                if (savedFavorites != null)
                {
                    foreach (var savedFavorite in savedFavorites)
                    {
                        _savedFavoritesRepository.Delete(savedFavorite, true);
                    }
                }

                IsSuccess = true;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
                IsSuccess = false;
            }
        }

        public void RemoveAllByList(IEnumerable<SavedFavorites> savedFavorites)
        {
            try
            {
                _savedFavoritesRepository.Delete(savedFavorites, true);
                IsSuccess = true;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
                IsSuccess = false;
            }
        }

        public bool IsDataAlreadySaved(Guid userId, string developmentId, string phaseId, string propertyId)
        {
            var hasSavedData = false;

            try
            {
                if (userId != Guid.Empty)
                {
                    if (!string.IsNullOrEmpty(developmentId))
                    {
                        hasSavedData = _savedFavoritesRepository.Any(x => x.UserId == userId
                                                                            && x.DynamicsDevelopmentId == developmentId);
                    }
                    if (!string.IsNullOrEmpty(phaseId))
                    {
                        hasSavedData = _savedFavoritesRepository.Any(x => x.UserId == userId
                                                                            && x.DynamicsPhaseId == phaseId);
                    }
                    if (!string.IsNullOrEmpty(propertyId))
                    {
                        hasSavedData = _savedFavoritesRepository.Any(x => x.UserId == userId
                                                                            && x.DynamicsPropertyId == propertyId);
                    }

                    IsSuccess = true;
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
                IsSuccess = false;
            }

            return hasSavedData;
        }
    }
}