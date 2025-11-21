using BG.Feature.Developments.Models.DynamicsPhasesSearch;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Models.CollectionMapsSearch;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.BumbleBeeScSettings.Repositories;
using BG.Foundation.EntityFramework.Models;
using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using BG.Foundation.QueryStringsManager.Utils;
using System.Web;

namespace BG.Feature.Developments.Utils
{
    public static class Helper
    {
        public static string ComputePropertiesPriceRange(IEnumerable<PropertyItem> properties, bool excludeReservedForPrice = false)
        {
            var priceRange = GetPriceRange(properties, excludeReservedForPrice);
            if (priceRange == null)
            {
                return null;
            }

            var minPrice = priceRange.Minimum != null ? (decimal)priceRange.Minimum : 0m;
            var maxPrice = priceRange.Maximum != null ? (decimal)priceRange.Maximum : 0m;

            var priceRangeString = minPrice == maxPrice
                ? SiteExtensions.FormatPrice(minPrice)
                : $"{SiteExtensions.FormatPrice(minPrice)} - {SiteExtensions.FormatPrice(maxPrice)}";
            return priceRangeString;
        }

        public static PriceRange GetPriceRange(IEnumerable<PropertyItem> properties, bool excludeReservedForPrice)
        {
            var propertiesList = excludeReservedForPrice ? properties.Where(p => p.PropertyStatus != Constants.Property.ReservedStatus).ToList() : properties.ToList();
            if (!propertiesList.Any())
            {
                return null;
            }

            return new PriceRange()
            {
                Minimum = propertiesList.Min(p => p.PropertyPrice),
                Maximum = propertiesList.Max(p => p.PropertyPrice)
            };
        }

        public static bool IsPropertyReleased(Item property)
        {
            if (property == null || property.TemplateID != Templates.DynamicsData.Property.ID)
            {
                return false;
            }

            bool.TryParse(property.Fields[Templates.DynamicsData.Property.Fields.ReleaseToInternet]?.Value,
                out var releaseToInternet);
            var hasReleaseStartDate = DateTime.TryParse(property.Fields[Templates.DynamicsData.Property.Fields.ReleaseStartDate]?.Value,
                out var releaseStartDate);
            var hasReleaseEndDate = DateTime.TryParse(property.Fields[Templates.DynamicsData.Property.Fields.ReleaseEndDate]?.Value,
                out var releaseEndDate);

            return releaseToInternet &&
                   (!hasReleaseStartDate || releaseStartDate.ToUniversalTime().Date <= DateTime.UtcNow.Date) &&
                   (!hasReleaseEndDate || DateTime.UtcNow.Date <= releaseEndDate.ToUniversalTime().Date);
        }

        public static Item GetRelatedPageForItem(Item item, ID relatedItemTemplate)
        {
            var linkedItems = GetItemReferralItems(item).ToList();

            return linkedItems.Any() ? linkedItems.FirstOrDefault(i => i.TemplateID == relatedItemTemplate) : null;
        }

        public static IDynamicsPhasesQuery BuildDynamicsPhasesQuery(string fieldValue)
        {
            var query = new DynamicsPhasesQuery()
            {
                PhaseId = fieldValue
            };

            return query;
        }

        public static IEnumerable<Item> GetItemReferralItems(Item item)
        {
            if (item == null)
            {
                return new List<Item>();
            }

            // Get all items referring to the item
            var links = Globals.LinkDatabase.GetReferrers(item);

            // and filter the referrers - we don't need to include masters
            var result = links?.Where(link => link.SourceDatabaseName == Context.Database.Name)
                .Select(link => Context.Database.Items[link.SourceItemID])
                .Where(i => i != null && item.Name != Foundation.BumbleBeeScSettings.Constants.SitecoreTerms.StandardValue);

            return result;
        }

        public static IPropertiesQuery BuildPropertiesQuery(Item item)
        {
            var query = new PropertiesQuery();
            if (item?.TemplateID == Templates.DynamicsData.Development.ID)
            {
                query.DevelopmentId = item?.Fields[Templates.DynamicsData.Development.Fields.DevelopmentID]?.Value;
            }
            else if (item?.TemplateID == Templates.DynamicsData.Phase.ID)
            {
                query.PhaseId = item?.Fields[Templates.DynamicsData.Phase.Fields.PhaseID].Value;
            }
            return query;
        }

        public static IPropertiesQuery BuildCollectionQuery(string developmentId, IEnumerable<string> PropertiesIds)
        {
            var query = new PropertiesQuery();
            
            query.DevelopmentId = developmentId;
            query.PropertiesIds = PropertiesIds;
            
            return query;
        }

        public static ICollectionMapsQuery BuildCollectionMapQuery(string collectionId)
        {
            var query = new CollectionMapsQuery();

            query.CollectionId = collectionId;

            return query;
        }
        public static IPropertiesQuery BuildDevelopmentPropertiesQuery(string dynamicsDevelopmentId)
        {
            return new PropertiesQuery
            {
                DevelopmentId = dynamicsDevelopmentId
            };
        }


        public static Item GetRelatedDynamicsItem(Item dataSourcePage)
        {
            IBaseSitecoreRepository baseRepository = new BaseSitecoreRepository();
            var relatedDynamicsItem = baseRepository.GetDropLinkItem(dataSourcePage,
                dataSourcePage.TemplateID == Templates.Pages.DevelopmentPage.ID
                    ? Templates.Pages.DevelopmentPage.Fields.RelatedDevelopment
                    : Templates.Pages.PhasePage.Fields.RelatedPhase);

            return relatedDynamicsItem;
        }

        public static IPropertiesQuery GetPropertiesQuery(Item item)
        {
            var relatedDynamicsItem = GetRelatedDynamicsItem(item);
            return relatedDynamicsItem != null ? BuildPropertiesQuery(relatedDynamicsItem) : new PropertiesQuery();
        }

        public static string[] SplitStringByChar(this string str, string specificationChar)
        {
            return str.Split(new[] { specificationChar }, StringSplitOptions.RemoveEmptyEntries);
        }

        private static bool IsPriceMatch(double? propertyPrice, string searchedPrice)
        {
            if (!string.IsNullOrWhiteSpace(searchedPrice) && propertyPrice.HasValue)
            {
                if (searchedPrice.Contains(Constants.SearchFilters.PricePlus))
                {
                    var cleanPrice = searchedPrice.Replace(Constants.SearchFilters.PricePlus, string.Empty);
                    double.TryParse(cleanPrice, out var price);

                    if (propertyPrice.Value < price)
                    {
                        return false;
                    }
                }
                else
                {
                    double.TryParse(searchedPrice, out var selectedPrice);
                    if (propertyPrice.Value >= selectedPrice)
                    {
                        return false;
                    }
                }

            }

            return true;
        }

        private static bool IsBedroomsMatch(int? propertyNoOfBedrooms, int? searchNoOfBedrooms)
        {
            if (propertyNoOfBedrooms.HasValue && searchNoOfBedrooms.HasValue)
            {
                if (searchNoOfBedrooms.Value == 0)
                {
                    if (searchNoOfBedrooms.Value != propertyNoOfBedrooms.Value)
                        return false;
                }
                else
                {
                    if (searchNoOfBedrooms.Value > propertyNoOfBedrooms.Value)
                        return false;
                }
            }

            return true;
        }

        private static bool IsTypeMatch(string propertyType, string searchType)
        {
            if (!string.IsNullOrWhiteSpace(propertyType) &&
                !string.IsNullOrWhiteSpace(searchType) &&
                string.Compare(propertyType, searchType, StringComparison.InvariantCultureIgnoreCase) != 0)
            {
                return false;
            }

            return true;
        }

        public static bool IsPropertyMatch(this PropertyItem propertyItem, SavedSearches search)
        {
            if (!propertyItem.PropertyPrice.HasValue && !string.IsNullOrWhiteSpace(search.Price)
                || !propertyItem.PropertyNoOfBedrooms.HasValue && search.Bedrooms.HasValue
                || string.IsNullOrWhiteSpace(propertyItem.PropertyType) && string.IsNullOrWhiteSpace(search.PropertyType))
            {
                return false;
            }

            return IsPriceMatch(propertyItem.PropertyPrice, search.Price)
                   && IsBedroomsMatch(propertyItem.PropertyNoOfBedrooms, search.Bedrooms)
                   && IsTypeMatch(propertyItem.PropertyType, search.PropertyType);
        }

        public static string GetDevelopmentTelephoneNumber()
        {
            var telephoneNumber = string.Empty;
            var developmentId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.DevelopmentId);
            if (!string.IsNullOrWhiteSpace(developmentId) && ShortID.TryParse(developmentId, out var developmentShortId))
            {
                var item = ItemExtensions.GetItemById(new ID(developmentShortId.ToString()));
                if (item != null)
                {
                    telephoneNumber = item[Templates.CallTracking.Fields.PhoneNumber];
                    if (!string.IsNullOrWhiteSpace(telephoneNumber))
                    {
                        telephoneNumber = telephoneNumber.Trim();
                    }
                }
            }
            return telephoneNumber;
        }

        public static Item GetIfaContactItem(string id)
        {
            if (ID.TryParse(id, out var itemId))
            {
                var ifaContact = ItemExtensions.GetItemById(itemId);
                if (ifaContact != null)
                {
                    return ifaContact;
                }
            }
            return null;
        }

        public static bool IsAvailabilityFilter()
        {
            var availability = HttpContext.Current.Request.Params[Constants.CountyPageFilterRequestParams.Availability.Name] ?? string.Empty;
            return availability.Equals(Constants.CountyPageFilterRequestParams.Values.On, StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsPricingFilter()
        {
            var pricing = HttpContext.Current.Request.Params[Constants.CountyPageFilterRequestParams.Pricing.Name] ?? string.Empty;
            return pricing.Equals(Constants.CountyPageFilterRequestParams.Values.On, StringComparison.OrdinalIgnoreCase);
        }

        public static string GetAvailabilityFilter()
        {
            var availability = HttpContext.Current.Request.Params[Constants.CountyPageFilterRequestParams.Availability.Name] ?? string.Empty;
            return availability.Equals(Constants.CountyPageFilterRequestParams.Values.On, StringComparison.OrdinalIgnoreCase) ? Constants.CountyPageFilterRequestParams.Values.On : "";
        }

        public static string GetPricingFilter()
        {
            var pricing = HttpContext.Current.Request.Params[Constants.CountyPageFilterRequestParams.Pricing.Name] ?? string.Empty;
            return pricing.Equals(Constants.CountyPageFilterRequestParams.Values.On, StringComparison.OrdinalIgnoreCase) ? Constants.CountyPageFilterRequestParams.Values.On : "";
        }
    }
}