using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.DevelopmentsSearchPage;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Utils;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.BumbleBeeScSettings.Models.Development;
using BG.Foundation.BumbleBeeScSettings.Models.SearchHistory;
using BG.Foundation.BumbleBeeScSettings.Services;
using BG.Foundation.CookiesManager.Services;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.SessionManager.Services;
using BG.Foundation.Utilities.Extensions;
using Sitecore;
using Sitecore.Configuration;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.ExperienceForms.Processing;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.Developments.Services
{
    public class DevelopmentsService : IDevelopmentsService
    {
        private readonly IDevelopmentsRepository _developmentsRepository;

        private readonly IPropertiesSearchService _propertiesSearchService;

        private readonly IPropertiesService _propertiesService;

        private readonly IDictionaryExtensions _dictionaryExtensions;

        private readonly ICookiesService _cookiesService;

        private readonly IBaseSearchHistoryService _baseSearchHistoryService;

        private readonly ISessionManagerService _operationStatusService;

        public DevelopmentsService(IDevelopmentsRepository developmentsRepository,
            IPropertiesService propertiesService,
            IPropertiesSearchService propertiesSearchService,
            IDictionaryExtensions dictionaryExtensions,
            ICookiesService cookiesService,
            IBaseSearchHistoryService baseSearchHistoryService,
            ISessionManagerService operationStatusService)
        {
            _developmentsRepository = developmentsRepository;
            _propertiesService = propertiesService;
            _propertiesSearchService = propertiesSearchService;
            _dictionaryExtensions = dictionaryExtensions;
            _cookiesService = cookiesService;
            _baseSearchHistoryService = baseSearchHistoryService;
            _operationStatusService = operationStatusService;
        }

        public Item GetDevelopmentPageSitecoreItem(ID developmentId)
        {
            if (developmentId == ID.Null)
            {
                return null;
            }

            var developmentPageItem = _developmentsRepository.GetItem(developmentId);
            if (developmentPageItem == null || developmentPageItem.TemplateID != Templates.Pages.DevelopmentPage.ID)
            {
                return null;
            }

            return developmentPageItem;
        }

        public DevelopmentItem GetDevelopmentById(string developmentId, string statusList, string developmentStatus, bool returnBrandData = true)
        {
            if (developmentId == null)
            {
                return null;
            }

            var developmentPageItem = _developmentsRepository.GetItem(new ID(developmentId));
            if (developmentPageItem == null)
            {
                return null;
            }

            if (developmentPageItem.TemplateID != Templates.Pages.DevelopmentPage.ID)
            {
                return null;
            }

            var developmentItem = _developmentsRepository.PopulateDevelopmentItemStep1(developmentPageItem, returnBrandData);

            if (statusList != Constants.DevelopmentsListStatus.Completed)
            {
                developmentItem = _developmentsRepository.PopulateDevelopmentItemStep2(developmentItem, developmentPageItem);
                var relatedDynamicsItem = GetRelatedDynamicsItem(developmentPageItem);

                developmentItem.PriceRange = GetDevelopmentPriceRange(statusList, relatedDynamicsItem, out var propertyCount, false, true);
                developmentItem.PropertyTypes = GetDevelopmentPropertyTypes(statusList, developmentStatus, relatedDynamicsItem);

                if (statusList == Constants.DevelopmentsListStatus.ReadyToMove || statusList == Constants.DevelopmentsListStatus.Default || statusList == Constants.DevelopmentsListStatus.HelpToBuy)
                {
                    developmentItem = PopulateDevelopmentItemStep3(developmentItem, developmentPageItem, statusList, propertyCount);
                }
            }

            return developmentItem;
        }

        public string GetDevelopmentPropertyTypes(string statusList, string developmentStatus, Item relatedDynamicsItem)
        {
            IPropertiesQuery query = null;
            if (relatedDynamicsItem != null)
            {
                query = Helper.BuildPropertiesQuery(relatedDynamicsItem);
            }

            return GetDevelopmentPropertyTypes(statusList, developmentStatus, query);
        }

        public string GetDevelopmentPropertyTypes(string statusList, string developmentStatus, IPropertiesQuery query)
        {
            var propertiesItems = new List<PropertyItem>();
            if (query != null)
            {
                switch (statusList)
                {
                    case Constants.DevelopmentsListStatus.Forthcoming:
                        query.IsReleaseToInternet = false;
                        break;

                    case Constants.DevelopmentsListStatus.ReadyToMove:
                        query.IsReleaseToInternet = true;
                        query.ExcludeNotCompleted = true;
                        break;

                    case Constants.DevelopmentsListStatus.HelpToBuy:
                        query.IsReleaseToInternet = true;
                        query.HelpToBuy = Constants.Property.HelpToBuyStatus;
                        break;

                    default:
                        query.IsReleaseToInternet =
                            developmentStatus != Constants.DevelopmentsListStatus.Forthcoming;
                        break;
                }

                var searchResults = _propertiesSearchService.SearchProperties(query);
                propertiesItems = searchResults?.ToList();
            }
            return string.Join(", ", GetPropertiesTypes(propertiesItems, developmentStatus, statusList));
        }

        public string GetDevelopmentPriceRange(string statusList, Item relatedDynamicsItem, out int count, bool excludeReserved = true, bool excludeReservedForPrice = false)
        {
            IPropertiesQuery query = null;
            if (relatedDynamicsItem != null)
            {
                query = Helper.BuildPropertiesQuery(relatedDynamicsItem);
                if (statusList == Constants.DevelopmentsListStatus.HelpToBuy)
                {
                    query.HelpToBuy = Constants.Property.HelpToBuyStatus;
                }
            }

            return GetDevelopmentPriceRange(statusList, query, out count, excludeReserved, excludeReservedForPrice);
        }

        public string GetDevelopmentPriceRange(string statusList, IPropertiesQuery query, out int count, bool excludeReserved = true, bool excludeReservedForPrice = false)
        {
            List<PropertyItem> propertiesItems = GetPropertiesForPrice(statusList, query, out count, excludeReserved);

            return _propertiesService.GetPropertiesPriceRange(propertiesItems, excludeReservedForPrice);
        }

        public PriceRange GetDevelopmentPriceMinMax(string statusList, Item relatedDynamicsItem, out int count, bool excludeReserved = true, bool excludeReservedForPrice = false)
        {
            IPropertiesQuery query = null;
            if (relatedDynamicsItem != null)
            {
                query = Helper.BuildPropertiesQuery(relatedDynamicsItem);
            }

            return GetDevelopmentPriceMinMax(statusList, query, out count, excludeReserved, excludeReservedForPrice);
        }

        public PriceRange GetDevelopmentPriceMinMax(string statusList, IPropertiesQuery query, out int count, bool excludeReserved = true, bool excludeReservedForPrice = false)
        {
            List<PropertyItem> propertiesItems = GetPropertiesForPrice(statusList, query, out count, excludeReserved);
            return Helper.GetPriceRange(propertiesItems, excludeReservedForPrice);
        }

        public Item GetRelatedDynamicsItem(ID dataSourcePageId)
        {
            var dataSourcePage = _developmentsRepository.GetItem(dataSourcePageId);
            return GetRelatedDynamicsItem(dataSourcePage);
        }

        public Item GetRelatedDynamicsItem(string dataSourcePageId)
        {
            var dataSourcePage = _developmentsRepository.GetItem(new ID(dataSourcePageId));
            return GetRelatedDynamicsItem(dataSourcePage);
        }

        public Item GetRelatedDynamicsItem(Item dataSourcePage)
        {
            var relatedDynamicsItem = _developmentsRepository.GetDropLinkItem(dataSourcePage,
                dataSourcePage.TemplateID == Templates.Pages.DevelopmentPage.ID
                    ? Templates.Pages.DevelopmentPage.Fields.RelatedDevelopment
                    : Templates.Pages.PhasePage.Fields.RelatedPhase);

            return relatedDynamicsItem;
        }

        public CommercialUnitItem GetCommercialUnitById(string commercialUnitId)
        {
            if (commercialUnitId == null)
            {
                return null;
            }

            var commercialUnitPage = _developmentsRepository.GetItem(new ID(commercialUnitId));

            if (commercialUnitPage == null)
            {
                return null;
            }

            return commercialUnitPage.TemplateID != Templates.Pages.CommercialUnitPage.ID ? null : _developmentsRepository.PopulateCommercialUnitItemDetails(commercialUnitPage);
        }

        public DevelopmentItem PopulateDevelopmentItemStep3(DevelopmentItem developmentItem, Item developmentPageItem, string status, int propertyCount)
        {
            var devRegisterInterestMenuItem = ItemExtensions.GetItemByPath(Settings.GetSetting(Constants.DevelopmentMenuItems.RegisterInterestPath), false);
            var registerInterestAnchor = "#" + Foundation.BumbleBeeScSettings.Constants.AnchorLinks.AnchorPrefix + devRegisterInterestMenuItem?.ID.ToShortID();

            if (propertyCount == 0)
            {
                developmentItem.ViewPropertiesButtonLabel = string.Empty;
            }
            else
            {
                developmentItem.ViewPropertiesButtonLabel = propertyCount == 1 ? _dictionaryExtensions.Dictionary("/DevelopmentsListViewPropertyButton", "View 1 property") :
                        string.Format(_dictionaryExtensions.Dictionary("/DevelopmentsListViewPropertiesButton", "View {0} properties"), propertyCount);
            }

            return developmentItem;
        }

        public DevelopmentTheme GetDevelopmentTheme(Item item, string developmentId, string propertyId)
        {
            var developmentTheme = new DevelopmentTheme();
            if (item.TemplateID == Templates.Pages.PropertyPage.ID)
            {
                developmentTheme = GetPropertyTheme(developmentId, propertyId);
            }
            else if (item.TemplateID == Templates.Pages.CommercialUnitPage.ID)
            {
                developmentTheme = _developmentsRepository.GetDevelopmentTheme(item);
            }
            else
            {
                while (item.ID != ItemIDs.RootID)
                {
                    if (item.TemplateID != Templates.Pages.DevelopmentPage.ID && item.TemplateID != Templates.Pages.PhasePage.ID)
                    {
                        item = item.Parent;
                        continue;
                    }

                    developmentTheme = _developmentsRepository.GetDevelopmentTheme(item);

                    if (!string.IsNullOrWhiteSpace(developmentTheme.PrimaryColor) || !string.IsNullOrWhiteSpace(developmentTheme.SecondaryColor) ||
                        !string.IsNullOrWhiteSpace(developmentTheme.TertiaryColor)) return developmentTheme;

                    item = item.Parent;
                }
            }

            return developmentTheme;
        }

        public DevelopmentDescription GetDevelopmentDescription()
        {
            var relatedDynamicsItem = GetRelatedDynamicsItem(Context.Item);

            return new DevelopmentDescription()
            {
                DataSource = Context.Item,
                PriceRange = IsDevelopmentCompleted() ? string.Empty : GetDevelopmentPriceRange(string.Empty, relatedDynamicsItem, out int count)
            };
        }

        public DevelopmentsSearchBar GetDevelopmentsSearchBar()
        {
            var developmentsSearchBar = new DevelopmentsSearchBar
            {
                SearchBarItem = _developmentsRepository.GetRenderingDataSourceItem(Sitecore.Configuration.Settings.GetSetting(Constants.DevelopmentsSearchBar.DevelopmentSearchBar)),
                Bedrooms = _developmentsRepository.GetSearchBarFilters(Settings.GetSetting(Constants.SearchBarFilters.BedroomsFilterPath)),
                Prices = _developmentsRepository.GetSearchBarFilters(Settings.GetSetting(Constants.SearchBarFilters.PriceFilterPath))
            };

            return developmentsSearchBar;
        }

        public DevelopmentsSearchBar GetDevelopmentsSearchResultItems()
        {
            var developmentsSearchBar = new DevelopmentsSearchBar
            {
                SearchResultsItem = _developmentsRepository.GetRenderingDataSourceItem(),
                Bedrooms = _developmentsRepository.GetSearchBarFilters(Settings.GetSetting(Constants.SearchBarFilters.BedroomsFilterPath)),
                Prices = _developmentsRepository.GetSearchBarFilters(Settings.GetSetting(Constants.SearchBarFilters.PriceFilterPath))
            };

            return developmentsSearchBar;
        }

        public DevelopmentsConfiguration GetDevelopmentsMapPinIcons()
        {
            return _developmentsRepository.GetMapPinIcons(Settings.GetSetting(Constants.SearchResultsPins.DevelopmentsSearchResultsPins));
        }

        public void AddToSearchHistory(string location = "", string price = "", string propertyType = "", string bedrooms = "", decimal latitude = decimal.Zero, decimal longitude = decimal.Zero, string boundaryEntityType = "")
        {
            var cookieParams = new SearchHistoryParams
            {
                SearchLocation = location,
                SearchPrice = price,
                SearchPropertyType = propertyType,
                SearchBedrooms = bedrooms,
                SearchDate = DateTime.Now.ToString(Constants.SearchHistory.SearchHistoryFormatDate),
                SearchLatitude = latitude,
                SearchLongitude = longitude,
                SearchBoundaryEntityType = boundaryEntityType
            };

            var searchHistoryModel = new SearchHistory();

            var cookie = _cookiesService.GetCookieValue(Foundation.CookiesManager.Constants.CookieSettings.SearchHistoryCookieName);
            double.TryParse(Settings.GetSetting(Constants.SearchHistory.SearchHistoryCookieExpirationDays),
                out var cookieExpirationDays);
            if (!string.IsNullOrWhiteSpace(cookie))
            {
                _baseSearchHistoryService.Load(out searchHistoryModel, cookie, true);
                searchHistoryModel.Add(cookieParams);
                var newCookieValue = _baseSearchHistoryService.GetEncoded(searchHistoryModel);
                _cookiesService.SetCookie(Foundation.CookiesManager.Constants.CookieSettings.SearchHistoryCookieName,
                    newCookieValue,
                    DateTime.Now.AddDays(cookieExpirationDays), isSessionCookie: false);
            }
            else
            {
                searchHistoryModel.Add(cookieParams);
                var newCookieValue = _baseSearchHistoryService.GetEncoded(searchHistoryModel);
                _cookiesService.SetCookie(Foundation.CookiesManager.Constants.CookieSettings.SearchHistoryCookieName,
                    newCookieValue,
                    DateTime.Now.AddDays(cookieExpirationDays), isSessionCookie: false);
            }
        }

        public IEnumerable<string> GetPropertiesTypes(IEnumerable<PropertyItem> propertyItems, string developmentsStatus = "", string listStatus = "")
        {
            if (propertyItems == null)
            {
                return new List<string>();
            }

            var types = propertyItems.Select(t => t.PropertyType).Distinct();
            var dictionaryItems = _dictionaryExtensions.DictionaryItems("/Types/Development");

            var developmentTypes = new List<string>();
            foreach (var type in types)
            {
                if (string.IsNullOrWhiteSpace(type))
                {
                    continue;
                }

                foreach (var dictionaryItem in dictionaryItems)
                {
                    if (dictionaryItem.Key.ReplaceAll("_", "").ToLower().Trim() == type.ReplaceAll(" ", "").ToLower().Trim())
                    {
                        developmentTypes.Add(dictionaryItem.Value);
                    }
                }
            }
            return developmentTypes;
        }

        public void SetFeedbackMessageSession(bool isPositive = true)
        {
            _operationStatusService.SetFeedbackMessageSession(isPositive);
        }

        public DevelopmentItemForFeed GetDevelopmentForFeed(ID developmentItemId, string status)
        {
            var developmentItem = GetDevelopmentPageSitecoreItem(developmentItemId);

            if (developmentItem == null)
            {
                return null;
            }

            var developmentItemForFeed = _developmentsRepository.GetDevelopmentForFeed(developmentItem);
            var relatedDynamicsItem = GetRelatedDynamicsItem(developmentItemId);

            if (relatedDynamicsItem != null)
            {
                developmentItemForFeed.PriceRange = GetDevelopmentPriceMinMax(status, relatedDynamicsItem, out var count, false, true);
            }

            return developmentItemForFeed;
        }

        private List<PropertyItem> GetPropertiesForPrice(string statusList, IPropertiesQuery query, out int count, bool excludeReserved)
        {
            count = 0;
            if (query != null)
            {
                query.ExcludeReserved = excludeReserved;
                query.IsReleaseToInternet = true;
                query.ExcludeNotCompleted = statusList == Constants.DevelopmentsListStatus.ReadyToMove;
                if (statusList == Constants.DevelopmentsListStatus.HelpToBuy)
                {
                    query.HelpToBuy = Constants.Property.HelpToBuyStatus;
                }
                var searchResults = _propertiesSearchService.SearchProperties(query, out count);
                return searchResults.Where(x => x.PropertyShowPrice.ToLower() == "true")?.ToList();
            }
            return new List<PropertyItem>();
        }

        private DevelopmentTheme GetPropertyTheme(string developmentId, string propertyId)
        {
            var developmentTheme = new DevelopmentTheme();

            if (!ShortID.TryParse(developmentId, out var developmentPageShortId) || !ShortID.TryParse(propertyId, out var propertyPageShortId))
            {
                return developmentTheme;
            }

            var propertyPage = _developmentsRepository.GetItem(new ID(propertyPageShortId.ToString()));
            if (propertyPage == null || propertyPage.TemplateID != Templates.DynamicsData.Property.ID)
            {
                return developmentTheme;
            }

            var developmentPage = _developmentsRepository.GetItem(new ID(developmentPageShortId.ToString()));
            if (developmentPage == null || developmentPage.TemplateID != Templates.Pages.DevelopmentPage.ID)
            {
                return developmentTheme;
            }

            var dynamicsPhaseId = _developmentsRepository.GetFieldValue(propertyPage, Templates.DynamicsData.Property.Fields.PhaseID);

            var phasePage = _propertiesService.GetRelatedPhasePage(dynamicsPhaseId);

            return _developmentsRepository.GetPropertyTheme(developmentPage, phasePage);
        }

        public bool IsDevelopmentCompleted()
        {
            bool developmentCompleted = false;
            if (Context.Item.TemplateID == Templates.Pages.DevelopmentPage.ID)
            {
                developmentCompleted = MainUtil.GetBool(Context.Item?.Fields[Templates.Pages.DevelopmentPage.Fields.Completed]?.Value, false);
            }
            else if (Context.Item.TemplateID == Templates.Pages.PhasePage.ID)
            {
                developmentCompleted = MainUtil.GetBool(Context.Item.Parent?.Fields[Templates.Pages.DevelopmentPage.Fields.Completed]?.Value, false);
            }
            return developmentCompleted;
        }

        public string GetMarketingTrackingData(ID marketingTrackingId)
        {
            var marketingTrackingItem = _developmentsRepository.GetMarketingTrackingItem(marketingTrackingId);
            return GetMarketingTrackingData(marketingTrackingItem);
        }

        public string GetMarketingTrackingData(FormSubmitContext formSubmitContext)
        {
            return GetMarketingTrackingData(GetMarketingTrackingItem(formSubmitContext));
        }

        public string GetMarketingTrackingData(Item marketingTrackingItem)
        {
            var marketingTrackingValues = _developmentsRepository.GetMarketingTrackingValues(marketingTrackingItem);

            if (!string.IsNullOrEmpty(marketingTrackingValues))
            {
                Dictionary<string, string> urlQueryString = marketingTrackingValues
                                                                .Split('|')
                                                                    .ToDictionary(
                                                                        c => c.Split('=')[0],
                                                                        c => c.Split('=')[1]
                                                                    );

                if (urlQueryString.ContainsKey(Constants.EmailNotification.UTMContent))
                {
                    urlQueryString[Constants.EmailNotification.UTMContent] = Constants.EmailNotification.Tokens.MarketingEmailSubjectLine;
                }

                return string.Format("{0}",
                                string.Join("&",
                                    urlQueryString.Select(kvp =>
                                        string.Format("{0}={1}", kvp.Key, kvp.Value.ToString()))
                                    )
                                );
            }

            return string.Empty;
        }

        public Item GetMarketingTrackingItem(FormSubmitContext formSubmitContext)
        {
            var emailTrackingValues = ItemExtensions.GetItemById(Templates.MarketingSiteSettings.EmailTrackingFolder.Id).GetChildren().ToList();

            foreach (var item in emailTrackingValues)
            {
                var selectedFormId = item.Fields[Templates.MarketingSiteSettings.SettingItemEmailTracking.Fields.SelectedRelatedItems]?.Value.ToLower();

                if (!string.IsNullOrEmpty(selectedFormId) && selectedFormId.Contains(formSubmitContext.FormId.ToString().ToLower()))
                {
                    return item;
                }
            }

            return null;
        }

        public IEnumerable<Item> GetBedrooms()
        {
            return GetSearchBarFilters(Constants.SearchBarFilters.BedroomsFilterPath);
        }

        public IEnumerable<Item> GetPrices()
        {
            return GetSearchBarFilters(Constants.SearchBarFilters.PriceFilterPath);
        }

        public IEnumerable<Item> GetPropertyTypes()
        {
            return GetSearchBarFilters(Constants.SearchBarFilters.PropertyTypeFilterPath);
        }

        private IEnumerable<Item> GetSearchBarFilters(string setting)
        {
            return _developmentsRepository.GetSearchBarFilters(Settings.GetSetting(setting));
        }
    }
}