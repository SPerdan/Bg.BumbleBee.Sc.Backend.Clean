using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Foundation.AzureSearch.Models.AzureSearch;
using BG.Foundation.AzureSearch.Services.AzureSearch;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Common;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace BG.Feature.Developments.Services
{
    public class PropertiesSearchService : IPropertiesSearchService
    {
        private SearchService<PropertiesSearchResultItem> SearchService { get; }
        private SearchIndexResolver SearchIndexResolver { get; }
        private SearchService<PropertyTradingStandardsSearchResult> SearchServiceTradingStandards { get; }


        public PropertiesSearchService()
        {
            SearchIndexResolver = DependencyResolver.Current.GetService<SearchIndexResolver>();
            SearchService = new SearchService<PropertiesSearchResultItem>(GetSettings());
            SearchServiceTradingStandards = new SearchService<PropertyTradingStandardsSearchResult>(GetSettings());
        }

        public IEnumerable<PropertyTradingStandardsInformation> GetPropertyTradingStandardsInformation(IPropertyTradingStandardsQuery query)
        {
            using (var context = GetSearchContext(SearchServiceTradingStandards.ContextItem))
            {
                var queryable = CreateAndInitializeTradingStandardsQuery(context);

                queryable = FilterPropertiesOnPropertyIds(queryable, query);

                var results = queryable.GetResults();

                if (results.Hits.Any())
                {
                    return results.Hits
                         .Select(i => new PropertyTradingStandardsInformation
                         {
                             TSTenure = i.Document.TSTenure.Trim(),
                             TSPeppercorn = i.Document.TSPeppercorn.Trim(),
                             TSGroundRentPaidFrequency = i.Document.TSGroundRentPaidFrequency.Trim(),
                             TSGroundRentReviewPeriod = i.Document.TSGroundRentReviewPeriod.Trim(),
                             TSServiceChargePaidFrequency = i.Document.TSServiceChargePaidFrequency.Trim(),
                             TSServiceChargeReviewPeriod = i.Document.TSServiceChargeReviewPeriod.Trim(),
                             TSAdditionalLiabilities = i.Document.TSAdditionalLiabilities.Trim(),
                             TSBetweenUnitHolders = i.Document.TSBetweenUnitHolders.Trim(),
                             TSBetweenUnitHoldersCommonholdAssociation = i.Document.TSBetweenUnitHoldersCommonholdAssociation.Trim(),
                             TSCouncil = i.Document.TSCouncil.Trim(),
                             TSCouncilTaxBand = i.Document.TSCouncilTaxBand.Trim(),
                             TSPropertyECT = i.Document.TSPropertyECT,
                             TSPropertyPotentialECT = i.Document.TSPropertyPotentialECT,
                             TSGroundRent = i.Document.TSGroundRent,
                             TSServiceChargeRate = i.Document.TSServiceChargeRate,
                             TSServiceChargeTotalAmount = i.Document.TSServiceChargeTotalAmount,
                             TSLeaseLength = i.Document.TSLeaseLength,
                             TSShareBeingSold = i.Document.TSShareBeingSold
                         });
                }
            }

            return new List<PropertyTradingStandardsInformation>();
        }

        private IQueryable<PropertyTradingStandardsSearchResult> CreateAndInitializeTradingStandardsQuery(IProviderSearchContext context)
        {
            return SearchServiceTradingStandards.CreateAndInitializeQuery(context);
        }

        public IEnumerable<PropertyItem> SearchProperties(IPropertiesQuery query)
        {
            int count = 0;
            return SearchProperties(query, out count);
        }

        public IEnumerable<PropertyItem> SearchProperties(IPropertiesQuery query, out int count)
        {
            count = 0;
            using (var context = GetSearchContext(SearchService.ContextItem))
            {
                var queryable = CreateAndInitializeQuery(context);

                queryable = FilterPropertiesOnPropertyIds(queryable, query);
                queryable = FilterPropertiesOnItemId(queryable, query);
                queryable = FilterPropertiesOnDevelopment(queryable, query);
                queryable = FilterPropertiesOnPhase(queryable, query);

                queryable = FilterPropertiesOnPrice(queryable, query);
                queryable = FilterPropertiesOnNoOfBedrooms(queryable, query);
                queryable = FilterPropertiesOnPropertyType(queryable, query);
                queryable = FilterPropertiesOnItemCount(queryable, query);

                queryable = FilterPropertiesOnReleaseToInternet(queryable, query);
                queryable = FilterPropertiesOnReleaseToInternetDate(queryable, query);
                queryable = FilterPropertiesOnShowPrice(queryable, query);
                queryable = FilterPropertiesOnCompletionStatus(queryable, query);

                queryable = FilterPropertiesOnReservedStatus(queryable, query);
                queryable = FilterPropertiesOnHelpToBuy(queryable, query);
                queryable = FilterPropertiesOnStatus(queryable, query);
                queryable = FilterPropertiesOnHasPrice(queryable, query);
                queryable = OrderPropertiesByPrice(queryable);

                var results = queryable.GetResults();
                count = results.TotalSearchResults;

                if (results.Hits.Any())
                {
                    return results.Hits
                         .Select(i => new PropertyItem
                         {
                             PropertyId = i.Document.PageId,
                             DevelopmentId = i.Document.DevelopmentId,
                             PhaseId = i.Document.PhaseId,
                             ReleaseToInternet = i.Document.ReleaseToInternet,
                             ReleaseToInternetDate = i.Document.ReleaseToInternetDate,
                             PropertyEstimatedCompletion = i.Document.PropertyEstimatedCompletion,
                             PropertyEstimatedCompletionFrom = i.Document.PropertyEstimatedCompletionFrom,
                             PropertyStatus = i.Document.PropertyStatus,
                             PropertyReleaseStartDate = i.Document.PropertyReleaseStartDate.HasValue ? i.Document.PropertyReleaseStartDate.ToString() : string.Empty,
                             PropertyReleaseEndDate = i.Document.PropertyReleaseEndDate.HasValue ? i.Document.PropertyReleaseEndDate.ToString() : string.Empty,
                             PropertyPrice = i.Document.PropertyPrice,
                             PropertyType = i.Document.PropertyType,
                             PropertyNoOfBedrooms = i.Document.PropertyNoOfBedrooms,
                             PropertyStyle = i.Document.PropertyStyle,
                             PropertyFloor = i.Document.PropertyFloor,
                             PropertyNumber = i.Document.PropertyNumber,
                             PropertyNoOfBathrooms = i.Document.PropertyNoOfBathrooms,
                             PropertySquareFootage = i.Document.PropertySquareFootage,
                             PropertyShowPrice = i.Document.PropertyShowPrice,
                             PropertySiteCode = i.Document.PropertySiteCode,
                             PropertyPlotCode = i.Document.PropertyPlotCode,
                             DynamicsPropertyId = i.Document.PropertyId,
                             HelpToBuy = i.Document.HelpToBuy
                         });
                }
            }

            return new List<PropertyItem>();
        }

        private IQueryable<PropertiesSearchResultItem> FilterPropertiesOnCompletionStatus(IQueryable<PropertiesSearchResultItem> queryable, IPropertiesQuery query)
        {
            if (query.ExcludeNotCompleted.HasValue && query.ExcludeNotCompleted.Value)
            {
                var status = Constants.Property.EstimatedCompletionStatus.ToString();
                return queryable.Where(x => string.Compare(x.PropertyEstimatedCompletionFrom, status, StringComparison.InvariantCultureIgnoreCase) == 0);
            }
            return queryable;
        }

        private IQueryable<PropertiesSearchResultItem> FilterPropertiesOnReservedStatus(IQueryable<PropertiesSearchResultItem> queryable, IPropertiesQuery query)
        {
            if (query.ExcludeReserved.HasValue && query.ExcludeReserved.Value)
            {
                var status = Constants.Property.ReservedStatus.ToString();
                return queryable.Where(x => !(string.Compare(x.PropertyStatus, status, StringComparison.InvariantCultureIgnoreCase) == 0));
            }
            return queryable;
        }

        private IQueryable<PropertiesSearchResultItem> FilterPropertiesOnShowPrice(IQueryable<PropertiesSearchResultItem> queryable, IPropertiesQuery query)
        {
            if (query.HasShowPrice.HasValue)
            {
                var showPriceFlagValue = query.HasShowPrice.ToString();
                return queryable.Where(x => string.Compare(x.PropertyShowPrice, showPriceFlagValue, StringComparison.InvariantCultureIgnoreCase) == 0);
            }
            return queryable;
        }

        private IQueryable<PropertiesSearchResultItem> FilterPropertiesOnItemCount(IQueryable<PropertiesSearchResultItem> queryable, IPropertiesQuery query)
        {
            if (query.Count)
            {
                return queryable.Take(0);
            }
            return queryable;
        }

        private IQueryable<PropertiesSearchResultItem> FilterPropertiesOnReleaseToInternet(IQueryable<PropertiesSearchResultItem> queryable, IPropertiesQuery query)
        {
            if (query.IsReleaseToInternet != null)
            {
                var nulldate = DateTime.MinValue.Date;
                var dateTimeNow = DateTime.UtcNow.Date;
                var releaseToInternetFlagValue = query.IsReleaseToInternet.ToString();
                return queryable.Where(x => string.Compare(x.ReleaseToInternet, releaseToInternetFlagValue, StringComparison.CurrentCultureIgnoreCase) == 0).
                    Where(x => x.PropertyReleaseStartDate == null || x.PropertyReleaseStartDate <= nulldate || x.PropertyReleaseStartDate <= dateTimeNow).
                    Where(x => x.PropertyReleaseEndDate == null || x.PropertyReleaseEndDate <= nulldate || x.PropertyReleaseEndDate >= dateTimeNow);
            }
            return queryable;
        }

        private static IQueryable<PropertiesSearchResultItem> FilterPropertiesOnReleaseToInternetDate(
            IQueryable<PropertiesSearchResultItem> queryable, IPropertiesQuery query)
        {
            return query.ReleaseToInternetDate.HasValue
                ? queryable.Where(i => i.ReleaseToInternetDate > query.ReleaseToInternetDate.Value)
                : queryable;
        }

        protected virtual IProviderSearchContext GetSearchContext(SitecoreIndexableItem item)
        {
            return SearchIndexResolver.GetIndex(item).CreateSearchContext();
        }

        private IQueryable<PropertiesSearchResultItem> CreateAndInitializeQuery(IProviderSearchContext context)
        {
            return SearchService.CreateAndInitializeQuery(context);
        }

        private static IQueryable<PropertiesSearchResultItem> FilterPropertiesOnDevelopment(IQueryable<PropertiesSearchResultItem> queryable, IPropertiesQuery query)
        {
            return string.IsNullOrWhiteSpace(query.DevelopmentId) ? queryable : queryable.Where(i => i.DevelopmentId.Equals(query.DevelopmentId));
        }

        private static IQueryable<PropertiesSearchResultItem> FilterPropertiesOnPhase(IQueryable<PropertiesSearchResultItem> queryable, IPropertiesQuery query)
        {
            return string.IsNullOrWhiteSpace(query.PhaseId) ? queryable : queryable.Where(i => i.PhaseId.Equals(query.PhaseId));
        }

        private static IQueryable<PropertiesSearchResultItem> FilterPropertiesOnItemId(IQueryable<PropertiesSearchResultItem> queryable, IPropertiesQuery query)
        {
            return query.ItemId.IsNull ? queryable : queryable.Where(i => query.ItemId == i.PageId);
        }

        private static IQueryable<PropertiesSearchResultItem> FilterPropertiesOnPropertyIds(IQueryable<PropertiesSearchResultItem> queryable, IPropertiesQuery query)
        {
            return query.PropertiesIds.Any() ? queryable.Where(i => query.PropertiesIds.Contains(i.PropertyId)) : queryable;
        }

        private static IQueryable<PropertyTradingStandardsSearchResult> FilterPropertiesOnPropertyIds(IQueryable<PropertyTradingStandardsSearchResult> queryable, IPropertyTradingStandardsQuery query)
        {
            return queryable.Where(i => query.ItemId == i.ItemId);
        }

        private static IQueryable<PropertiesSearchResultItem> FilterPropertiesOnPrice(IQueryable<PropertiesSearchResultItem> queryable, IPropertiesQuery query)
        {
            if (string.IsNullOrWhiteSpace(query.SelectedPrice))
            {
                return queryable;
            }

            if (query.SelectedPrice.Contains(Constants.SearchFilters.PricePlus))
            {
                var cleanPrice = query.SelectedPrice.Replace(Constants.SearchFilters.PricePlus, string.Empty);
                double.TryParse(cleanPrice, out var price);

                return queryable.Where(i => i.PropertyPrice != null && i.PropertyPrice >= price);
            }

            double.TryParse(query.SelectedPrice, out var selectedPrice);
            return queryable.Where(i => i.PropertyPrice != null && i.PropertyPrice <= selectedPrice);
        }

        private static IQueryable<PropertiesSearchResultItem> FilterPropertiesOnNoOfBedrooms(IQueryable<PropertiesSearchResultItem> queryable, IPropertiesQuery query)
        {
            if (string.IsNullOrWhiteSpace(query.SelectedNoOfBedrooms))
            {
                return queryable;
            }

            int.TryParse(query.SelectedNoOfBedrooms, out var noOfBedrooms);

            return noOfBedrooms == 0
                ? queryable.Where(i => i.PropertyNoOfBedrooms != null && i.PropertyNoOfBedrooms == noOfBedrooms)
                : queryable.Where(i => i.PropertyNoOfBedrooms != null && i.PropertyNoOfBedrooms >= noOfBedrooms);
        }

        private static IQueryable<PropertiesSearchResultItem> FilterPropertiesOnPropertyType(IQueryable<PropertiesSearchResultItem> queryable, IPropertiesQuery query)
        {
            return string.IsNullOrWhiteSpace(query.SelectedPropertyType)
                ? queryable
                : queryable.Where(i => i.PropertyType == query.SelectedPropertyType);
        }


        private static IQueryable<PropertiesSearchResultItem> OrderPropertiesByPrice(IQueryable<PropertiesSearchResultItem> queryable)
        {
            return queryable.OrderBy(i => i.PropertyPrice);
        }

        private IQueryable<PropertiesSearchResultItem> FilterPropertiesOnHelpToBuy(IQueryable<PropertiesSearchResultItem> queryable, IPropertiesQuery query)
        {
            if (!string.IsNullOrWhiteSpace(query.HelpToBuy))
            {
                var statusHelpToBuy = Constants.Property.HelpToBuyStatus.ToString();
                return queryable.Where(x => string.Compare(x.HelpToBuy, statusHelpToBuy, StringComparison.InvariantCultureIgnoreCase) == 0);
            }
            return queryable;
        }

        private IQueryable<PropertiesSearchResultItem> FilterPropertiesOnStatus(IQueryable<PropertiesSearchResultItem> queryable, IPropertiesQuery query)
        {
            return !string.IsNullOrWhiteSpace(query.PropertyStatus) ? queryable.Where(i => query.PropertyStatus.Equals(i.PropertyStatus, StringComparison.InvariantCultureIgnoreCase)) : queryable;
        }

        private IQueryable<PropertiesSearchResultItem> FilterPropertiesOnHasPrice(IQueryable<PropertiesSearchResultItem> queryable, IPropertiesQuery query)
        {
            return query.PropertyHasPrice ? queryable.Where(i => i.PropertyPrice != null && i.ReleaseToInternet == bool.TrueString) : queryable;
        }

        private static SearchSettingsBase GetSettings()
        {
            return new SearchSettingsBase
            {
                Root = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.DynamicsData.PropertiesFolder), false),
                Templates = new[] { Templates.DynamicsData.Property.ID }
            };
        }
    }
}