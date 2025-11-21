using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.DevelopmentsSearch;
using BG.Feature.Developments.Models.PhasesSearch;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Repositories;
using BG.Foundation.ADB2C.Manager;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.EntityFramework.Models;
using BG.Foundation.EntityFramework.Services;
using BG.Foundation.JsonResults.Models.TableConfigurations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using DevelopmentItem = BG.Feature.Developments.Models.DevelopmentsSearch.DevelopmentItem;

namespace BG.Feature.Developments.Services
{
    public class SavedFavoritePropertiesService : ISavedFavoritePropertiesService
    {
        private readonly IDevelopmentsRepository _developmentsRepository;

        private readonly IAdb2CClaimsManager _adb2CClaimsManager;

        private readonly ISavedFavoritesService _savedFavoritesService;

        private readonly IDevelopmentsSearchService _developmentsSearchService;

        private readonly IPropertiesSearchService _propertiesSearchService;

        private readonly IDevelopmentsService _developmentsService;

        private readonly IPropertiesService _propertiesService;

        private readonly IPhasesSearchService _phaseSearchService;

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters",
            Justification = "All parameters are needed in methods inside this file.")]
        public SavedFavoritePropertiesService(IDevelopmentsRepository developmentsRepository,
                IAdb2CClaimsManager adb2CClaimsManager,
                ISavedFavoritesService savedFavoritesService,
                IDevelopmentsSearchService developmentsSearchService,
                IPropertiesSearchService propertiesSearchService,
                IDevelopmentsService developmentsService,
                IPropertiesService propertiesService,
                IPhasesSearchService phaseSearchService
            )
        {
            _developmentsRepository = developmentsRepository;
            _adb2CClaimsManager = adb2CClaimsManager;
            _savedFavoritesService = savedFavoritesService;
            _developmentsSearchService = developmentsSearchService;
            _propertiesSearchService = propertiesSearchService;
            _developmentsService = developmentsService;
            _propertiesService = propertiesService;
            _phaseSearchService = phaseSearchService;
        }

        public ITableData<SavedFavoritePropertiesData> GetSavedFavoritePropertiesTableData(string type)
        {
            var result = new TableData<SavedFavoritePropertiesData>();
            var dbSavedProperties = GetDbSavedFavoriteProperties(type).ToList();

            switch (type)
            {
                case Foundation.BumbleBeeScSettings.Constants.SavedFavoritePropertiesTypes.Development:
                    result = (TableData<SavedFavoritePropertiesData>)GetDevelopments(dbSavedProperties, type);
                    break;

                case Foundation.BumbleBeeScSettings.Constants.SavedFavoritePropertiesTypes.Phase:
                    result = (TableData<SavedFavoritePropertiesData>)GetPhases(dbSavedProperties, type);
                    break;

                case Foundation.BumbleBeeScSettings.Constants.SavedFavoritePropertiesTypes.Property:
                    result = (TableData<SavedFavoritePropertiesData>)GetProperties(dbSavedProperties, type);
                    break;
            }

            return result;
        }

        private ITableData<SavedFavoritePropertiesData> GetDevelopments(IList<SavedFavorites> dbSavedProperties, string type)
        {
            var developmentHeadings = _developmentsRepository.GetHeadings("/SavedFavoriteProperties/Developments/TableHeadings");
            developmentHeadings.Add(Constants.SavedFavoritesList.Actions, DictionaryHelper.Dictionary("/SavedFavoriteProperties/Actions", "Actions"));

            var developments = dbSavedProperties.Any() ? GetSavedFavoritesDevelopmentsData(developmentHeadings, dbSavedProperties, type).ToList() : new List<SavedFavoritePropertiesData>();

            var noSavedDevelopmentsMessage = DictionaryHelper.Dictionary(
                "/SavedFavoriteProperties/Developments/NoSavedDevelopments",
                "You have not saved any Developments");

            return GetTableData(developmentHeadings, developments, noSavedDevelopmentsMessage);
        }

        private ITableData<SavedFavoritePropertiesData> GetProperties(IList<SavedFavorites> dbSavedProperties, string type)
        {
            var propertiesHeadings = _developmentsRepository.GetHeadings("/SavedFavoriteProperties/Properties/TableHeadings");
            propertiesHeadings.Add(Constants.SavedFavoritesList.Actions, DictionaryHelper.Dictionary("/SavedFavoriteProperties/Actions", "Actions"));

            var properties = dbSavedProperties.Any() ? GetSavedFavoritesPropertiesData(propertiesHeadings, dbSavedProperties, type).ToList() : new List<SavedFavoritePropertiesData>();

            var noSavedPropertiesMessage = DictionaryHelper.Dictionary(
                "/SavedFavoriteProperties/Properties/NoSavedProperties",
                "You have not saved any Properties");

            return GetTableData(propertiesHeadings, properties, noSavedPropertiesMessage);
        }

        private ITableData<SavedFavoritePropertiesData> GetPhases(IList<SavedFavorites> dbSavedPhases, string type)
        {
            var phasesHeadings = _developmentsRepository.GetHeadings("/SavedFavoriteProperties/Phases/TableHeadings");
            phasesHeadings.Add(Constants.SavedFavoritesList.Actions, DictionaryHelper.Dictionary("/SavedFavoriteProperties/Actions", "Actions"));

            var properties = dbSavedPhases.Any() ? GetSavedFavoritesPhasesData(phasesHeadings, dbSavedPhases, type).ToList() : new List<SavedFavoritePropertiesData>();

            var noSavedPhasesMessage = DictionaryHelper.Dictionary("/SavedFavoriteProperties/Phases/NoSavedPhases",
                "You have not saved any Phases");

            return GetTableData(phasesHeadings, properties, noSavedPhasesMessage);
        }

        private static ITableData<SavedFavoritePropertiesData> GetTableData(IDictionary<string, string> headings, IList<SavedFavoritePropertiesData> properties, string noSavedItemsMessage)
        {
            return new TableData<SavedFavoritePropertiesData>
            {
                Headings = headings,
                Items = properties,
                Configuration = new TableConfig
                {
                    HeaderTemplateMessage = properties.Any() ? string.Empty : noSavedItemsMessage
                }
            };
        }

        public void DeleteFavoriteProperties(string id, string type)
        {
            var claimsUserId = _adb2CClaimsManager.GetUserIdFromClaims(ClaimsPrincipal.Current?.Claims);

            if (Guid.TryParse(claimsUserId, out var userId))
            {
                _savedFavoritesService.Remove(userId, id, type);
            }
        }

        private IEnumerable<SavedFavorites> GetDbSavedFavoriteProperties(string type)
        {
            var claimsUserId = _adb2CClaimsManager.GetUserIdFromClaims(ClaimsPrincipal.Current?.Claims);

            return Guid.TryParse(claimsUserId, out var userId) ? _savedFavoritesService.GetSavedDevelopmentsByUser(userId, type) : new List<SavedFavorites>();
        }

        #region Favorites Developments

        private IEnumerable<SavedFavoritePropertiesData> GetSavedFavoritesDevelopmentsData(IDictionary<string, string> headings,
            IList<SavedFavorites> dbSavedDevelopments, string type)
        {
            var developments = new List<SavedFavoritePropertiesData>();

            var developmentQuery = new DevelopmentsQuery
            {
                DynamicsDevelopmentIds = dbSavedDevelopments.Where(x => !string.IsNullOrWhiteSpace(x.DynamicsDevelopmentId)).Select(i => i.DynamicsDevelopmentId).Distinct(),
                ExcludeCompleted = true
            };

            var indexDevelopments = _developmentsSearchService.SearchDevelopments(developmentQuery).ToList();

            foreach (var development in indexDevelopments)
            {
                var propertyQuery = new PropertiesQuery
                {
                    DevelopmentId = development.DynamicsDevelopmentId
                };
                var developmentPrice = _developmentsService.GetDevelopmentPriceRange(string.Empty, propertyQuery, out int count);
                var developmentPropertiesTypes =
                    _developmentsService.GetDevelopmentPropertyTypes(string.Empty, string.Empty, propertyQuery);

                developments.Add(PopulateSavedFavoritesDevelopmentsData(development, developmentPrice, developmentPropertiesTypes, headings, type));
            }

            return developments;
        }

        private SavedFavoritePropertiesData PopulateSavedFavoritesDevelopmentsData(DevelopmentItem development, string propertiesPriceRange, string propertiesTypes,
            IDictionary<string, string> headings, string type)
        {
            var developmentFieldsData = new SavedFavoritePropertiesData();

            foreach (var key in headings.Keys)
            {
                switch (key)
                {
                    case Constants.SavedFavoritesList.DevelopmentName:
                        developmentFieldsData.Fields.Add(key, development.DevelopmentTitle);
                        break;

                    case Constants.SavedFavoritesList.DevelopmentStatus:
                        switch (development.DevelopmentStatus)
                        {
                            case Constants.DevelopmentsListStatus.Available:
                            case Constants.DevelopmentsListStatus.ReadyToMove:
                                developmentFieldsData.Fields.Add(key, DictionaryHelper.Dictionary(
                                        "/DevelopmentsStatuses/Available",
                                        "Available"));
                                break;

                            case Constants.DevelopmentsListStatus.Forthcoming:
                                developmentFieldsData.Fields.Add(key, DictionaryHelper.Dictionary("/DevelopmentsStatuses/Forthcoming",
                                    "Forthcoming"));
                                break;
                        }
                        break;

                    case Constants.SavedFavoritesList.DevelopmentPriceRange:
                        developmentFieldsData.Fields.Add(key, propertiesPriceRange);
                        break;

                    case Constants.SavedFavoritesList.DevelopmentType:
                        developmentFieldsData.Fields.Add(key, string.Join(", ", propertiesTypes));
                        break;

                    case Constants.SavedFavoritesList.DevelopmentPhoneNo:
                        var callTracking = new CallTracking
                        {
                            PhoneNumber = development.DevelopmentPhoneNumber
                        };
                        developmentFieldsData.Fields.Add(key, callTracking);
                        break;

                    case Constants.SavedFavoritesList.DevelopmentLocation:
                        developmentFieldsData.Fields.Add(key, development.DevelopmentAddress);
                        break;
                }
            }

            developmentFieldsData.Actions = _developmentsRepository.GetTableActionsData(development.DevelopmentUrl, development.DynamicsDevelopmentId, true, type);

            return developmentFieldsData;
        }

        #endregion Favorites Developments

        #region Favorites Phases

        private IEnumerable<SavedFavoritePropertiesData> GetSavedFavoritesPhasesData(IDictionary<string, string> headings,
            IList<SavedFavorites> dbSavedPhases, string type)
        {
            var phases = new List<SavedFavoritePropertiesData>();
            var phaseQuery = new PhasesQuery
            {
                DynamicsPhaseIds = dbSavedPhases.Where(x => !string.IsNullOrWhiteSpace(x.DynamicsPhaseId)).Select(i => i.DynamicsPhaseId)
            };
            var indexPhases = _phaseSearchService.SearchPhases(phaseQuery).ToList();

            foreach (var phase in indexPhases)
            {
                var propertyQuery = new PropertiesQuery
                {
                    PhaseId = phase.DynamicsPhaseId
                };
                var developmentPrice = _developmentsService.GetDevelopmentPriceRange(string.Empty, propertyQuery, out int count);
                var developmentPropertiesTypes =
                    _developmentsService.GetDevelopmentPropertyTypes(string.Empty, string.Empty, propertyQuery);

                // If missing address on Phase page, take the development address
                if (string.IsNullOrWhiteSpace(phase.PhaseAddress))
                {
                    var devItem = Sitecore.Context.Database.GetItem(phase.PhaseId)?.Parent;
                    if (devItem != null)
                    {
                        var devBaseData = _developmentsRepository.GetDevelopmentBaseData(devItem);
                        if (devBaseData != null)
                        {
                            phase.PhaseAddress = devBaseData.DevelopmentAddress;
                        }
                    }
                }

                phases.Add(PopulateSavedFavoritesPhasesData(phase, developmentPrice, developmentPropertiesTypes, headings, type));
            }

            return phases;
        }

        private SavedFavoritePropertiesData PopulateSavedFavoritesPhasesData(PhaseItem phase, string propertiesPriceRange, string propertiesTypes,
            IDictionary<string, string> headings, string type)
        {
            var phaseFieldsData = new SavedFavoritePropertiesData();

            foreach (var key in headings.Keys)
            {
                switch (key)
                {
                    case Constants.SavedFavoritesList.PhaseDevelopmentName:
                        phaseFieldsData.Fields.Add(key, phase.PhaseDevelopmentName);
                        break;

                    case Constants.SavedFavoritesList.PhaseName:
                        phaseFieldsData.Fields.Add(key, phase.PhaseName);
                        break;

                    case Constants.SavedFavoritesList.PhaseLocation:
                        phaseFieldsData.Fields.Add(key, phase.PhaseAddress);
                        break;

                    case Constants.SavedFavoritesList.PhasePriceRange:
                        phaseFieldsData.Fields.Add(key, propertiesPriceRange);
                        break;

                    case Constants.SavedFavoritesList.PhaseType:
                        phaseFieldsData.Fields.Add(key, string.Join(", ", propertiesTypes));
                        break;

                    case Constants.SavedFavoritesList.PhaseStatus:
                        phaseFieldsData.Fields.Add(key, phase.PhaseStatus);
                        break;

                    case Constants.SavedFavoritesList.PhasePhoneNo:
                        var callTracking = new CallTracking
                        {
                            PhoneNumber = phase.PhasePhoneNumber
                        };
                        phaseFieldsData.Fields.Add(key, callTracking);
                        break;
                }
            }

            phaseFieldsData.Actions = _developmentsRepository.GetTableActionsData(phase.PhaseUrl, phase.DynamicsPhaseId, true, type);

            return phaseFieldsData;
        }

        #endregion Favorites Phases

        #region Favorites Properties

        private IEnumerable<SavedFavoritePropertiesData> GetSavedFavoritesPropertiesData(IDictionary<string, string> headings,
            IList<SavedFavorites> dbSavedProperties, string type)
        {
            var propertiesData = new List<SavedFavoritePropertiesData>();
            var propertyQuery = new PropertiesQuery
            {
                PropertiesIds = dbSavedProperties.Where(x => !string.IsNullOrWhiteSpace(x.DynamicsPropertyId)).Select(i => i.DynamicsPropertyId).Distinct(),
                IsReleaseToInternet = true
            };
            var indexProperties = _propertiesSearchService.SearchProperties(propertyQuery).ToList();

            var indexDevelopments = _developmentsSearchService.SearchDevelopments(new DevelopmentsQuery
            {
                DynamicsDevelopmentIds = indexProperties.Where(x => !string.IsNullOrWhiteSpace(x.DevelopmentId)).Select(i => i.DevelopmentId).Distinct()
            }).ToList();

            var indexPhases = _phaseSearchService.SearchPhases(new PhasesQuery
            {
                DynamicsPhaseIds = indexProperties.Where(x => !string.IsNullOrWhiteSpace(x.PhaseId)).Select(i => i.PhaseId).Distinct()
            }).ToList();

            foreach (var property in indexProperties)
            {
                var development = indexDevelopments.FirstOrDefault(x => x.DynamicsDevelopmentId != null && x.DynamicsDevelopmentId.Equals(property.DevelopmentId));
                var phase = indexPhases.FirstOrDefault(x => x.DynamicsPhaseId != null && x.DynamicsPhaseId.Equals(property.PhaseId));
                propertiesData.Add(PopulateSavedFavoritesPropertiesData(property, development, phase, headings, type));
            }

            return propertiesData;
        }

        private SavedFavoritePropertiesData PopulateSavedFavoritesPropertiesData(PropertyItem property, DevelopmentItem development,
            PhaseItem phase, IDictionary<string, string> headings, string type)
        {
            var propertyFieldsData = new SavedFavoritePropertiesData();

            foreach (var key in headings.Keys)
            {
                switch (key)
                {
                    case Constants.SavedFavoritesList.PropertyDevelopmentName:
                        propertyFieldsData.Fields.Add(key, development != null ? development.DevelopmentTitle : "");
                        break;

                    case Constants.SavedFavoritesList.PropertyNumber:
                        propertyFieldsData.Fields.Add(key, property.PropertyNumber);
                        break;

                    case Constants.SavedFavoritesList.PropertyBedrooms:
                        propertyFieldsData.Fields.Add(key, property.PropertyNoOfBedrooms);
                        break;

                    case Constants.SavedFavoritesList.PropertyPrice:
                        propertyFieldsData.Fields.Add(key, _propertiesService.GetPropertyPrice(property));
                        break;

                    case Constants.SavedFavoritesList.PropertyType:
                        propertyFieldsData.Fields.Add(key, property.PropertyType);
                        break;

                    case Constants.SavedFavoritesList.PropertyPhaseName:
                        propertyFieldsData.Fields.Add(key, phase != null ? phase.PhaseName : "");
                        break;

                    case Constants.SavedFavoritesList.PropertyStatus:
                        propertyFieldsData.Fields.Add(key, property.PropertyStatus);
                        break;
                }
            }

            var viewUrl = _developmentsRepository.GetPropertyUrl(property, development);
            propertyFieldsData.Actions = _developmentsRepository.GetTableActionsData(viewUrl, property.DynamicsPropertyId, !property.PropertyStatus.Equals(Constants.Property.ReservedStatus, StringComparison.CurrentCultureIgnoreCase), type);

            return propertyFieldsData;
        }

        #endregion Favorites Properties
    }
}