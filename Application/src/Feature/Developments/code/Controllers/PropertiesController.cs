using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Services;
using BG.Feature.Developments.Utils;
using BG.Foundation.JsonResults.Controllers;
using BG.Foundation.QueryStringsManager.Utils;
using BG.Foundation.Utilities.Extensions;
using Sitecore.Data;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace BG.Feature.Developments.Controllers
{
    public class PropertiesController : JsonController
    {
        private readonly IPropertiesService _propertiesService;

        private readonly IPropertiesSearchService _propertiesSearchService;

        private readonly IDevelopmentsService _developmentsService;

        public PropertiesController(IPropertiesService propertiesService,
            IPropertiesSearchService propertiesSearchService,
            IDevelopmentsService developmentsService)
        {
            _propertiesService = propertiesService;
            _propertiesSearchService = propertiesSearchService;
            _developmentsService = developmentsService;
        }

        // GET: Properties
        public JsonResult Properties(int noOfItemsPerPage, string dataSourcePageId, string status = "", string selectedPrice = "", string selectedNoOfBedrooms = "", string selectedPropertyType = "")
        {
            try
            {
                var escapedSelectedPrice = SiteHtmlHelper.InputEscapedText(selectedPrice);
                var escapedSelectedNoOfBedrooms = SiteHtmlHelper.InputEscapedText(selectedNoOfBedrooms);
                var escapedSelectedPropertyType = SiteHtmlHelper.InputEscapedText(selectedPropertyType);

                var relatedDynamicsItem = _developmentsService.GetRelatedDynamicsItem(dataSourcePageId);
                IEnumerable<PropertyItem> searchResults = null;
                if (relatedDynamicsItem != null)
                {
                    var query = Helper.BuildPropertiesQuery(relatedDynamicsItem);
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
                    dataSourcePageId, noOfItemsPerPage);
                return JsonSuccess(results);
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(PropertiesController));
                return JsonFailure();
            }
        }

        public ActionResult GetPropertyDescription()
        {
            var developmentId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.DevelopmentId);
            var propertyId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.PropertyId);

            var model = new PropertyDescription();

            if (ShortID.TryParse(developmentId, out var developmentPageId) &&
                ShortID.TryParse(propertyId, out var propertyPageId))
            {
                model = _propertiesService.GetPropertyDescription(propertyPageId.ToID(), developmentPageId.ToID());
            }

            return View("~/Views/Feature/Developments/PropertyDescription.cshtml", model);
        }

        public ActionResult GetPropertyBrowserTitle()
        {
            var developmentId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.DevelopmentId);
            var propertyId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.PropertyId);

            var model = new PropertyDescription();

            if (ShortID.TryParse(developmentId, out var developmentPageId) &&
                ShortID.TryParse(propertyId, out var propertyPageId))
            {
                model = _propertiesService.GetPropertyDescription(propertyPageId.ToID(), developmentPageId.ToID());
            }

            return View("~/Views/Feature/Developments/PropertyBrowserTitle.cshtml", model);
        }

        public ActionResult GetPropertyFeatureArticle()
        {
            var developmentId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.DevelopmentId);
            var propertyId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.PropertyId);

            var model = new PropertyFeatureArticle();

            if (ShortID.TryParse(developmentId, out var developmentPageId) && ShortID.TryParse(propertyId, out var propertyPageId))
            {
                model = _propertiesService.GetPropertyFeatureArticle(developmentPageId.ToID(), propertyPageId.ToID());
            }

            return View("~/Views/Feature/Developments/PropertyFeatureArticle.cshtml", model);
        }
    }
}