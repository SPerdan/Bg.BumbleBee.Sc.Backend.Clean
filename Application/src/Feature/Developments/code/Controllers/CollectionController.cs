using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Models.CollectionMapsSearch;
using BG.Feature.Developments.Services;
using BG.Feature.Developments.Utils;
using BG.Foundation.JsonResults.Controllers;
using BG.Foundation.QueryStringsManager.Utils;
using BG.Foundation.Utilities.Extensions;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using static BG.Feature.Developments.Constants;

namespace BG.Feature.Developments.Controllers
{
    public class CollectionController : JsonController
    {
        private readonly IPropertiesService _propertiesService;

        private readonly IPropertiesSearchService _propertiesSearchService;

        private readonly ICollectionMapsSearchService _collectionMapsSearchService;

        public CollectionController(IPropertiesService propertiesService,
            IPropertiesSearchService propertiesSearchService,
            ICollectionMapsSearchService collectionMapsSearchService)
        {
            _propertiesService = propertiesService;
            _propertiesSearchService = propertiesSearchService;
            _collectionMapsSearchService = collectionMapsSearchService;
        }

        // GET: Properties of a Collection
        public JsonResult CollectionOfProperties(int noOfItemsPerPage, string dataSourcePageId, string status = "", string selectedPrice = "", string selectedNoOfBedrooms = "", string selectedPropertyType = "", string developmentItemId="")
        {
            try
            {
                var escapedSelectedPrice = SiteHtmlHelper.InputEscapedText(selectedPrice);
                var escapedSelectedNoOfBedrooms = SiteHtmlHelper.InputEscapedText(selectedNoOfBedrooms);
                var escapedSelectedPropertyType = SiteHtmlHelper.InputEscapedText(selectedPropertyType);
                var currentDb = Sitecore.Context.Database;
                var collectionItem = currentDb.GetItem(dataSourcePageId);
                var collectionId = collectionItem[DynamicsData.CollectionIdFieldName];
                var developmentId = collectionItem[DynamicsData.DevelopmentIdFieldName];
                var propertyIds = new List<string>();
                var queryColl = Helper.BuildCollectionMapQuery(collectionId);
                var collectionMapSearchResults = _collectionMapsSearchService.SearchCollectionMapsService(queryColl);
                foreach (var collectionMappingItem in collectionMapSearchResults)
                {
                    propertyIds.Add(collectionMappingItem.PropertyId);
                }
                IEnumerable<PropertyItem> searchResults = null;
                if (propertyIds.Any())
                {
                    var query = Helper.BuildCollectionQuery(developmentId, propertyIds);
                    query.IsReleaseToInternet = true;
                    query.ExcludeNotCompleted = status == Constants.DevelopmentsListStatus.ReadyToMove;
                    query.SelectedPrice = escapedSelectedPrice;
                    query.SelectedNoOfBedrooms = escapedSelectedNoOfBedrooms;
                    query.SelectedPropertyType = escapedSelectedPropertyType;
                    if (status == Constants.DevelopmentsListStatus.HelpToBuy)
                    {
                        query.HelpToBuy = Constants.Property.HelpToBuyStatus;
                    }
                    
                    searchResults = _propertiesSearchService.SearchProperties(query).ToList();
                }
                
                var results = _propertiesService.PropertiesTableData(searchResults,
                    developmentItemId, noOfItemsPerPage);
                return JsonSuccess(results);

            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(CollectionController));
                return JsonFailure();
            }
        }
    }
}