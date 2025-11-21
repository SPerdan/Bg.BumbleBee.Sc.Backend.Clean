using BG.Foundation.EntityFramework.Models;
using BG.Foundation.EntityFramework.Repositories;
using BG.Foundation.Utilities.Extensions;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BG.Foundation.EntityFramework.Services
{
    public class SavedSearchesService : ISavedSearchesService
    {
        private readonly ISavedSearchesRepository _savedSearchesRepository;
        public bool IsSuccess { get; set; }

        public SavedSearchesService(ISavedSearchesRepository savedSearchesRepository)
        {
            _savedSearchesRepository = savedSearchesRepository;
        }

        public void Save(SavedSearches savedSearches)
        {
            try
            {
                var savedSearchesEntry = new SavedSearches()
                {
                    Id = savedSearches.Id,
                    UserId = savedSearches.UserId,
                    ContactId = savedSearches.ContactId,
                    SearchText = savedSearches.SearchText,
                    Price = savedSearches.Price,
                    PropertyType = savedSearches.PropertyType,
                    Bedrooms = savedSearches.Bedrooms,
                    Alerts = savedSearches.Alerts,
                    DateSentEmail = savedSearches.DateSentEmail,
                    DateCreated = savedSearches.DateCreated,
                    Latitude = savedSearches.Latitude,
                    Longitude = savedSearches.Longitude,
                    BoundaryEntityType = savedSearches.BoundaryEntityType
                };

                if (!string.IsNullOrWhiteSpace(savedSearchesEntry.BoundaryEntityType) && !(savedSearchesEntry.Latitude == 0 && savedSearchesEntry.Longitude == 0))
                {
                    _savedSearchesRepository.Insert(savedSearchesEntry, true);
                }
                IsSuccess = true;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
                IsSuccess = false;
            }
        }

        public void Update(SavedSearches savedSearches)
        {
            try
            {
                _savedSearchesRepository.Update(savedSearches, true);
                IsSuccess = true;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
                IsSuccess = false;
            }
        }

        public SavedSearches GetEntryById(string itemId)
        {

            if (!Guid.TryParse(itemId, out var guidItemId))
            {
                return null;
            }

            try
            {
                return _savedSearchesRepository.GetById(guidItemId);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return null;
        }

        public bool IsDataAlreadySaved(Guid userId, string savedPrice, string savedPropertyType, string savedNoOfBedrooms, string savedSearchText)
        {
            var hasSavedData = false;

            var noOfBedrooms = SiteHtmlHelper.ConvertNumberFromString(savedNoOfBedrooms);

            try
            {
                if (userId == Guid.Empty)
                {
                    return false;
                }

                hasSavedData = _savedSearchesRepository.Any(x => x.UserId == userId
                                                                 && x.Price == savedPrice
                                                                 && x.PropertyType == savedPropertyType
                                                                 && x.Bedrooms == noOfBedrooms
                                                                 && x.SearchText == savedSearchText);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return hasSavedData;
        }

        public SavedSearches GetSavedEntryItem(SavedSearches savedSearches)
        {
            return _savedSearchesRepository.Get(x => x.UserId == savedSearches.UserId
                                                            && x.Price == savedSearches.Price
                                                            && x.PropertyType == savedSearches.PropertyType
                                                            && x.Bedrooms == savedSearches.Bedrooms
                                                            && x.SearchText == savedSearches.SearchText).FirstOrDefault();
        }

        public SavedSearches GetSavedEntryItem(Guid savedSearchId)
        {
            return _savedSearchesRepository.Get(x => x.Id == savedSearchId).FirstOrDefault();
        }

        public IList<SavedSearches> GetSavedSearchesByUser(Guid userId)
        {
            var savedData = new List<SavedSearches>();

            try
            {
                if (userId != Guid.Empty)
                {
                    savedData = _savedSearchesRepository.Get(x => x.UserId == userId, q => q.OrderByDescending(s => s.DateCreated))
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return savedData;
        }

        public void Remove(Guid userId, string itemId)
        {
            if (!Guid.TryParse(itemId, out var guidItemId))
            {
                return;
            }

            try
            {
                var savedSearch = _savedSearchesRepository.Get(x => x.UserId == userId && x.Id == guidItemId).FirstOrDefault();

                if (savedSearch != null)
                {
                    _savedSearchesRepository.Delete(savedSearch, true);
                }

                IsSuccess = true;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
                IsSuccess = false;
            }
        }

        public bool RemoveAllByUser(Guid userId)
        {
            try
            {
                var savedSearches = _savedSearchesRepository.Get(x => x.UserId == userId);

                if (savedSearches != null)
                {
                    foreach (var savedSearch in savedSearches)
                    {
                        _savedSearchesRepository.Delete(savedSearch, true);
                    }
                }

                IsSuccess = true;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
                IsSuccess = false;
            }

            return IsSuccess;
        }

        public IEnumerable<SavedSearches> GetSavedSearchesWithAlerts()
        {
            return _savedSearchesRepository.Get(x => x.Alerts);
        }
    }
}