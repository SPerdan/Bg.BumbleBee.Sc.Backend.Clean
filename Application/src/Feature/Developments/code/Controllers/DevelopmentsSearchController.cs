using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.DevelopmentsListSearch;
using BG.Feature.Developments.Models.DevelopmentsSearch;
using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Services;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.JsonResults.Controllers;
using BG.Foundation.Utilities.Extensions;
using Sitecore.Configuration;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace BG.Feature.Developments.Controllers
{
    public class DevelopmentsSearchController : JsonController
    {
        private readonly IDevelopmentsSearchService _developmentsSearchService;

        private readonly ICommercialUnitsSearchService _commercialUnitsSearchService;

        private readonly IDevelopmentsService _developmentsService;

        private readonly IDevelopmentsRepository _developmentsRepository;

        private readonly IDictionaryExtensions _dictionaryExtensions;

        private readonly string _cityPrefix;

        public DevelopmentsSearchController(IDevelopmentsSearchService developmentsSearchService,
            IDevelopmentsService developmentsService,
            ICommercialUnitsSearchService commercialUnitsSearchService,
            IDevelopmentsRepository developmentsRepository,
            IDictionaryExtensions dictionaryExtensions)
        {
            _developmentsSearchService = developmentsSearchService;
            _developmentsService = developmentsService;
            _commercialUnitsSearchService = commercialUnitsSearchService;
            _developmentsRepository = developmentsRepository;
            _dictionaryExtensions = dictionaryExtensions;
            _cityPrefix = _dictionaryExtensions.Dictionary(Constants.DictionaryEntries.CityHeader.Key,
                Constants.DictionaryEntries.CityHeader.Default);
        }

        // GET: Developments
        public JsonResult Developments(string county = "", string city = "", string status = "")
        {
            try
            {
                var results = SearchDevelopmentsByStatus(county, city, status);

                return JsonSuccess(results);
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(DevelopmentsSearchController));
                return JsonFailure();
            }
        }

        // GET: List Of Developments
        public JsonResult ListOfDevelopments(string id)
        {
            try
            {
                var results = GetDevelopmentsByDevelopmentList(id);
                return JsonSuccess(results);
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(DevelopmentsSearchController));
                return JsonFailure();
            }
        }

        //GET" DevlopmentsHelpToBuy
        public JsonResult DevelopmentsHelpToBuy()
        {
            try
            {
                var results = SearchDevelopmentsHelpToBuy();

                return JsonSuccess(results);
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(DevelopmentsSearchController));
                return JsonFailure();
            }
        }

        // GET: Development
        public JsonResult Development(string developmentId, string status = "")
        {
            try
            {
                var developmentStatus = _developmentsRepository.SearchDevelopmentStatusById(developmentId);
                var development = _developmentsService.GetDevelopmentById(developmentId, status, developmentStatus, false);

                if (status == Constants.DevelopmentsListStatus.Completed)
                {
                    return JsonSuccess(development);
                }

                switch (developmentStatus)
                {
                    case Constants.DevelopmentsListStatus.Available:
                    case Constants.DevelopmentsListStatus.ReadyToMove:
                        developmentStatus = DictionaryHelper.Dictionary("/DevelopmentsStatuses/Available", "Available");
                        break;

                    case Constants.DevelopmentsListStatus.Forthcoming:
                        developmentStatus = DictionaryHelper.Dictionary("/DevelopmentsStatuses/Forthcoming", "Forthcoming");
                        development.PropertyTypes = DictionaryHelper.Dictionary("/NoPropertiesMessageDevelopmentsList", "No properties available");
                        break;
                }

                development.Status = developmentStatus;

                return JsonSuccess(development);
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(DevelopmentsSearchController));
                return JsonFailure();
            }
        }

        // GET: CommercialUnits
        public JsonResult CommercialUnits()
        {
            try
            {
                var results = SearchCommercialUnits();

                return JsonSuccess(results);
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(DevelopmentsSearchController));
                return JsonFailure();
            }
        }

        // GET: CommercialUnit
        public JsonResult CommercialUnit(string commercialUnitId)
        {
            try
            {
                var commercialUnit = _developmentsService.GetCommercialUnitById(commercialUnitId);

                return JsonSuccess(commercialUnit);
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(DevelopmentsSearchController));
                return JsonFailure();
            }
        }

        // GET: Development Names Search Suggestions
        public JsonResult Suggestions()
        {
            try
            {
                var results = DevelopmentNameSuggestions();
                return JsonSuccess(results);
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(DevelopmentsSearchController));
                return JsonFailure();
            }
        }

        private CommercialUnitsResult SearchCommercialUnits()
        {
            var query = new CommercialUnitsQuery();

            var result = new CommercialUnitsResult
            {
                CommercialUnitsIds = _commercialUnitsSearchService.SearchCommercialUnits(query)?.Select(t => t.CommercialUnitId.ToString())
            };

            return result;
        }

        private DevelopmentsListSearchResultsItem GetDevelopmentsByDevelopmentList(string developmentIdList)
        {
            var result = new DevelopmentsListSearchResultsItem();

            if (ID.TryParse(developmentIdList, out var itemId))
            {
                var item = ItemExtensions.GetItemById(itemId);
                if (item == null)
                {
                    return result;
                }

                var developmentList = item[Templates.ListOfDevelopments.Fields.Data];

                CheckboxField hideCityHeader = item.Fields[Templates.ListOfDevelopments.Fields.HideCityHeader];
                var cityHeaderCustomText = !hideCityHeader.Checked ? item[Templates.ListOfDevelopments.Fields.CityHeaderCustomText] : string.Empty;

                CheckboxField hideCountyHeader = item.Fields[Templates.ListOfDevelopments.Fields.HideCountyHeader];
                var countyHeaderCustomText = !hideCountyHeader.Checked ? item[Templates.ListOfDevelopments.Fields.CountyHeaderCustomText] : string.Empty;

                var availabilityFilter = Utils.Helper.IsAvailabilityFilter();
                var priceRangeFilter = Utils.Helper.IsPricingFilter();
                var propertyFilter = availabilityFilter || priceRangeFilter;

                var developmentIds = new List<ID>();
                if (!string.IsNullOrEmpty(developmentList))
                {
                    foreach (var str in developmentList.Split('|'))
                    {
                        if (ID.TryParse(str, out var developmentPageId))
                        {
                            if (propertyFilter && _developmentsSearchService.SearchDevelopmentsFiltered(developmentPageId, _developmentsService, availabilityFilter, propertyFilter))
                            {
                                continue;
                            }
                            developmentIds.Add(developmentPageId);
                        }
                    }
                }
                if (developmentIds.Any())
                {
                    var query = new DevelopmentsQuery()
                    {
                        DevelopmentIds = developmentIds,
                        DevelopmentStatuses = Utils.DevelopmentStatuses.GetDevelopmentStatuses(Constants.DevelopmentsListStatus.Default),
                        ExcludeCompleted = true
                    };
                    var developments = _developmentsSearchService.SearchDevelopments(query);
                    result.Counties = GetDevelopmentsListResult(developments, hideCityHeader.Checked, cityHeaderCustomText, hideCountyHeader.Checked, countyHeaderCustomText);
                }
            }

            return result;
        }

        private List<DevelopmentsListCountyItem> GetDevelopmentsListResult(IEnumerable<Models.DevelopmentsSearch.DevelopmentItem> developmentItems, bool hideCityHeader, string cityHeaderCustomText, bool hideCountyHeader, string countyHeaderCustomText)
        {
            var result = new List<DevelopmentsListCountyItem>();
            var counties = developmentItems.OrderBy(o => o.DevelopmentCounty).Select(s => s.DevelopmentCounty).Distinct();
            foreach (var county in counties)
            {
                var developmentId = developmentItems.First(d => d.DevelopmentCounty == county).DevelopmentId;
                if (developmentId != ID.Null)
                {
                    var developmentsListCountyItem = GetDevelopmentsListCountyItem(developmentId, hideCountyHeader, countyHeaderCustomText, county);
                    var cities = developmentItems.Where(w => w.DevelopmentCounty == county).OrderBy(o => o.DevelopmentCity).Select(s => s.DevelopmentCity).Distinct();
                    foreach (var city in cities)
                    {
                        var developmentsListCityItem = new DevelopmentsListCityItem() { Title = GetCityHeaderText(city, hideCityHeader, cityHeaderCustomText) };
                        developmentsListCityItem.DevelopmentIds = developmentItems.Where(w => w.DevelopmentCity == city).OrderBy(o => o.DevelopmentName).Select(s => s.DevelopmentId.ToString()).ToList();
                        developmentsListCityItem.CityUrl = _developmentsRepository.GetCitySectionTitleHref(developmentsListCityItem.DevelopmentIds);
                        developmentsListCountyItem.Towns.Add(developmentsListCityItem);
                    }
                    result.Add(developmentsListCountyItem);
                }
            }
            return result;
        }

        private DevelopmentsListCountyItem GetDevelopmentsListCountyItem(ID developmentId, bool hide, string headerCustomText, string countyName)
        {
            var value = new DevelopmentsListCountyItem();
            if (hide)
            {
                return value;
            }
            if (!string.IsNullOrWhiteSpace(headerCustomText))
            {
                value.County = headerCustomText.Replace(Constants.DevelopmentListPlaceholder, countyName);
            }
            var developmentPageItem = ItemExtensions.GetItemById(developmentId);
            var countyHeader = string.Empty;
            if (developmentPageItem != null)
            {
                countyHeader = developmentPageItem.Parent?.Parent?[Templates.Pages.DevelopmentCountyPage.Fields.PageTitle] ?? string.Empty;
            }
            value.County = countyHeader;
            value.CountyUrl = _developmentsRepository.GetCountySectionTitleHref(developmentPageItem.Parent.ID);
            return value;
        }

        private string GetCityHeaderText(string itemName, bool hide, string headerCustomText)
        {
            if (hide)
            {
                return string.Empty;
            }
            else
            {
                if (!string.IsNullOrEmpty(itemName))
                {
                    itemName = StringExtensions.CapitalizeWords(itemName);
                }
                if (!string.IsNullOrWhiteSpace(headerCustomText))
                {
                    return headerCustomText.Replace(Constants.DevelopmentListPlaceholder, itemName);
                }
                else
                {
                    return itemName;
                }
            }
        }

        private CountyDevelopmentsResult SearchDevelopmentsByStatus(string county, string city, string status)
        {
            var developmentStatuses = Utils.DevelopmentStatuses.GetDevelopmentStatuses(status);

            var query = new DevelopmentsQuery()
            {
                DevelopmentStatuses = developmentStatuses.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct(),
                DevelopmentCounties = county.Replace("-", string.Empty).ToLower(),
                DevelopmentCities = city.Replace("-", string.Empty).ToLower()
            };

            var items = new List<CountyDevelopmentsItem>();
            var availabilityFilter = Utils.Helper.IsAvailabilityFilter();
            var priceRangeFilter = Utils.Helper.IsPricingFilter();
            var propertyFilter = availabilityFilter || priceRangeFilter;

            if (!string.IsNullOrWhiteSpace(county))
            {
                items = (propertyFilter ? _developmentsSearchService.SearchDevelopmentsFiltered(query, _developmentsService, availabilityFilter, priceRangeFilter) : _developmentsSearchService.SearchDevelopments(query))
                    .GroupBy(i => i.DevelopmentCity)
                    .Select(i => new CountyDevelopmentsItem()
                    {
                        Title = $"{_cityPrefix} {StringExtensions.CapitalizeWords(i.Select(t => t.DevelopmentCity).First().Replace("-", string.Empty))}",
                        CityUrl = _developmentsRepository.GetCitySectionTitleHref(i.Select(t => t.DevelopmentId.ToString())),
                        DevelopmentIds = i.Select(t => t.DevelopmentId.ToString())
                    }).OrderBy(i => i.Title).ToList();
            }
            else
            {
                items.Add(new CountyDevelopmentsItem()
                {
                    Title = string.Empty,
                    DevelopmentIds = _developmentsSearchService.SearchDevelopments(query)?.Select(t => t.DevelopmentId.ToString())
                });
            }

            return new CountyDevelopmentsResult() { Items = items };
        }

        private IEnumerable<string> SearchDevelopmentsHelpToBuy()
        {
            var developmentStatuses = new List<string>
            {
                ItemExtensions.GetItemByPath(Settings.GetSetting(Constants.DevelopmentStatus.Available), false)?
                    .Fields[Templates.Status.Fields.Value]?.Value,
                ItemExtensions.GetItemByPath(Settings.GetSetting(Constants.DevelopmentStatus.Forthcoming), false)?
                    .Fields[Templates.Status.Fields.Value]?.Value,
                ItemExtensions.GetItemByPath(Settings.GetSetting(Constants.DevelopmentStatus.ReadyToMove), false)?
                    .Fields[Templates.Status.Fields.Value]?.Value
            };

            var query = new DevelopmentsQuery()
            {
                DevelopmentStatuses = developmentStatuses.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct(),
                HelpToBuy = true
            };

            var items = _developmentsSearchService.SearchDevelopments(query)?.Select(t => t.DevelopmentId.ToString());

            return items;
        }

        private DevelopmentNameSuggestionsResult DevelopmentNameSuggestions()
        {
            var developmentStatuses = Utils.DevelopmentStatuses.GetDevelopmentStatuses(Constants.DevelopmentsListStatus.Default);

            var query = new DevelopmentsQuery()
            {
                DevelopmentStatuses = developmentStatuses.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct()
            };

            var items = _developmentsSearchService.SearchDevelopments(query)?
                            .Select(i => new DevelopmentNameSuggestions()
                            {
                                Name = i.DevelopmentTitle,
                                Location = i.DevelopmentAddress
                            }).ToList();

            return new DevelopmentNameSuggestionsResult() { Items = items };
        }
    }
}