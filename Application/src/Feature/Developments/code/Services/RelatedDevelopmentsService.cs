using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Utils;
using BG.Foundation.AzureSearch.Models.GeoLocation;
using BG.Foundation.AzureSearch.Services.GeoLocation;
using Sitecore;
using Sitecore.Configuration;
using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.Developments.Services
{
    public class RelatedDevelopmentsService : IRelatedDevelopmentsService
    {
        private readonly IDevelopmentsRepository _developmentsRepository;
        private readonly IGeoLocationSearchService _geoLocationSearchService;
        private readonly IDevelopmentsService _developmentsService;
        private readonly IPropertiesSearchService _propertiesSearchService;
        private readonly IPropertiesService _propertiesService;

        public RelatedDevelopmentsService(IDevelopmentsRepository developmentsRepository,
            IGeoLocationSearchService geoLocationSearchService,
            IDevelopmentsService developmentsService,
            IPropertiesSearchService propertiesSearchService,
            IPropertiesService propertiesService)
        {
            _developmentsRepository = developmentsRepository;
            _geoLocationSearchService = geoLocationSearchService;
            _developmentsService = developmentsService;
            _propertiesSearchService = propertiesSearchService;
            _propertiesService = propertiesService;
        }

        public RelatedDevelopments GetRelatedDevelopments()
        {
            var model = new RelatedDevelopments();

            var dataSourceItem = _developmentsRepository.GetRenderingDataSourceItem();
            var location = _developmentsRepository.GetDevelopmentCoordinates();

            if (location == null)
            {
                return model;
            }

            var isDevelopment = Context.Item.TemplateID == Templates.Pages.DevelopmentPage.ID;
            var developmentItem = isDevelopment ? Context.Item : Context.Item.Parent;

            var radiusInKm = GetRadiusInKm();
            var results = _geoLocationSearchService.GetSpatialResultsByDistance(location, radiusInKm, developmentItem.ID, Context.Language.Name);

            IEnumerable<DevelopmentBaseData> relatedDevelopments = null;

            if (results != null && results.Any())
            {
                relatedDevelopments = PopulateResults(results, developmentItem);
            }

            model.Developments = relatedDevelopments;
            model.DataSourceItem = dataSourceItem;

            return model;
        }

        private IEnumerable<DevelopmentBaseData> PopulateResults(IEnumerable<GeoLocationSearchResultItem> results, Item currentDevelopmentPage)
        {
            var relatedDevelopments = new List<DevelopmentBaseData>();
            int.TryParse(Settings.GetSetting(Constants.GeoLocation.MaxRelatedDevelopments), out var maxResults);

            List<PropertyItem> currentDevelopmentPropertiesItems;

            var currentDevelopmentDynamicsItem = _developmentsService.GetRelatedDynamicsItem(currentDevelopmentPage);
            if (currentDevelopmentDynamicsItem != null)
            {
                var currentDevelopmentQuery = Helper.BuildPropertiesQuery(currentDevelopmentDynamicsItem);
                currentDevelopmentQuery.HasShowPrice = true;
                currentDevelopmentQuery.ExcludeReserved = true;
                currentDevelopmentQuery.IsReleaseToInternet = true;
                currentDevelopmentPropertiesItems = _propertiesSearchService.SearchProperties(currentDevelopmentQuery).ToList();
            }
            else
            {
                return new List<DevelopmentBaseData>();
            }

            foreach (var result in results)
            {
                if (relatedDevelopments.Count >= maxResults || string.IsNullOrWhiteSpace(result.DynamicsRelatedDevelopmentId))
                {
                    continue;
                }

                var relatedDevelopmentPage = _developmentsRepository.GetItem(result.DevelopmentId);
                if (relatedDevelopmentPage == null)
                {
                    continue;
                }

                var relatedDevelopmentQuery = Helper.BuildDevelopmentPropertiesQuery(result.DynamicsRelatedDevelopmentId);
                relatedDevelopmentQuery.HasShowPrice = true;
                relatedDevelopmentQuery.ExcludeReserved = true;
                relatedDevelopmentQuery.IsReleaseToInternet = true;
                var relatedDevelopmentPropertiesItems = _propertiesSearchService.SearchProperties(relatedDevelopmentQuery).ToList();

                var relatedDevelopmentItem = _developmentsRepository.GetDevelopmentBaseData(relatedDevelopmentPage);

                if (relatedDevelopmentItem == null || ExcludeDevelopmentBasedOnPriceRange(relatedDevelopmentPropertiesItems, currentDevelopmentPropertiesItems))
                {
                    continue;
                }

                relatedDevelopmentItem.PriceRange = _propertiesService.GetPropertiesPriceRange(relatedDevelopmentPropertiesItems);
                relatedDevelopments.Add(relatedDevelopmentItem);
            }

            return relatedDevelopments;
        }

        public double GetRadiusInKm()
        {
            var radiusInMilesSetting = Settings.GetSetting(Constants.GeoLocation.GeoLocationRadiusInMiles);

            double.TryParse(radiusInMilesSetting, out var radiusInMiles);

            return radiusInMiles * Constants.GeoLocation.MileValue;
        }

        public bool ExcludeDevelopmentBasedOnPriceRange(IEnumerable<PropertyItem> relatedDevelopmentPropertiesItems, IEnumerable<PropertyItem> currentDevelopmentPropertiesItems)
        {
            //
            var relatedDevelopmentPropertyItems = relatedDevelopmentPropertiesItems.ToList();
            var currentDevelopmentPropertyItems = currentDevelopmentPropertiesItems.ToList();

            var currentDevelopmentMaxPrice = currentDevelopmentPropertyItems != null && currentDevelopmentPropertyItems.Any()
                ? currentDevelopmentPropertyItems.Max(p => ConvertPropertyPrice(p.PropertyPrice))
                : 0m;

            // No property prices present
            if (currentDevelopmentMaxPrice == 0m)
            {
                return false;
            }

            var relatedDevelopmentMinPrice = relatedDevelopmentPropertyItems != null && relatedDevelopmentPropertyItems.Any()
                ? relatedDevelopmentPropertyItems.Min(p => ConvertPropertyPrice(p.PropertyPrice))
                : 0m;

            // Exclude related developments which are at least 20% more expensive
            return relatedDevelopmentMinPrice > currentDevelopmentMaxPrice * 1.2m;
        }

        private static decimal ConvertPropertyPrice(double? propertyPrice)
        {
            return propertyPrice != null ? (decimal)propertyPrice : 0m;
        }
    }
}