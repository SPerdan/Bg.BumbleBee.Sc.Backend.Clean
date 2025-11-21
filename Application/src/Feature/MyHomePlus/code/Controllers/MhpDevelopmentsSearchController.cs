using BG.Feature.MyHomePlus.Models.DevelopmentsSearch;
using BG.Feature.MyHomePlus.Services;
using BG.Foundation.AzureSearch.Models.PropertiesSearch;
using BG.Foundation.AzureSearch.Services.Mhp;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.JsonResults.Controllers;
using BG.Foundation.JsonResults.CustomAttributes;
using BG.Foundation.SessionManager.Services;
using Sitecore.ContentSearch.Utilities;
using Sitecore.Data;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace BG.Feature.MyHomePlus.Controllers
{
    public class MhpDevelopmentsSearchController : JsonController
    {
        private readonly IMhpDevelopmentsSearchService _developmentsSearchService;
        private readonly IMhpDevelopmentsService _developmentsService;
        private readonly ISessionManagerService _sessionManagerService;
        private readonly IDictionaryExtensions _dictionaryExtensions;
        private readonly IMhpPropertiesSearchService _propertiesSearchService;

        public MhpDevelopmentsSearchController(IMhpDevelopmentsSearchService developmentsSearchService,
            IMhpDevelopmentsService developmentsService,
            ISessionManagerService sessionManagerService,
            IDictionaryExtensions dictionaryExtensions,
            IMhpPropertiesSearchService propertiesSearchService)
        {
            _developmentsSearchService = developmentsSearchService;
            _developmentsService = developmentsService;
            _sessionManagerService = sessionManagerService;
            _dictionaryExtensions = dictionaryExtensions;
            _propertiesSearchService = propertiesSearchService;
        }

        [ApiAuthorize]
        public JsonResult Developments()
        {
            try
            {
                var sessionUserProfile = _sessionManagerService.GetSessionValue<ContactInformation>(
                       Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey);

                if (sessionUserProfile?.UserProperties == null || !sessionUserProfile.UserProperties.Any())
                {
                    return JsonFailure(_dictionaryExtensions.Dictionary("/MyHomePlus/MhpErrorNoDevelopments",
                        "There are no developments assigned to your user."));
                }

                var results = SearchDevelopments(sessionUserProfile.UserProperties);
                return JsonSuccess(results);
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(MhpDevelopmentsSearchController));
                return JsonFailure();
            }
        }

        [ApiAuthorize]
        public JsonResult Development(string developmentId)
        {
            try
            {
                var development = _developmentsService.GetDevelopmentById(developmentId);
                return JsonSuccess(development);
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(MhpDevelopmentsSearchController));
                return JsonFailure();
            }
        }

        private DevelopmentsResults SearchDevelopments(IEnumerable<UserProperty> userProperties)
        {
            var devIds = new List<string>();
            var userProps = userProperties.ToList();
            foreach (var userProp in userProps)
            {
                if (ID.TryParse(userProp.DevelopmentId, out var propId) && propId != ID.Null)
                {
                    devIds.Add(IdHelper.NormalizeGuid(propId));
                }
            }

            if (!devIds.Any())
            {
                return new DevelopmentsResults();
            }

            var query = new DevelopmentsSearchQuery { DevelopmentsIds = devIds };
            var developmentIds = _developmentsSearchService.SearchDevelopments(query).ToList();
            var finalDevelopmentsList = new List<string>();

            if (!developmentIds.Any())
            {
                return new DevelopmentsResults
                {
                    Items = new List<DynamicsDevelopments>
                    {
                        new DynamicsDevelopments
                        {
                            DevelopmentIds = finalDevelopmentsList
                        }
                    }
                };
            }

            foreach (var development in developmentIds)
            {
                Guid.TryParse(development.DynamicsDevelopmentId, out var dynamicsDevId);
                var listOfProps = userProps.Where(x => x.DevelopmentId.Equals(dynamicsDevId)).Select(userProperty =>
                    new KeyValuePair<string, string>(userProperty.SiteCode, userProperty.FinancePlotNumber)).ToList();

                if (ID.IsNullOrEmpty(development.DevelopmentId) || !listOfProps.Any())
                {
                    continue;
                }

                var propertiesQuery = new PropertiesQuery
                {
                    DevelopmentId = development.DevelopmentId,
                    PropertySiteCodesPlotCodes = listOfProps
                };

                _propertiesSearchService.SearchDevelopmentProperties(propertiesQuery, out var count);
                if (count > 0)
                {
                    finalDevelopmentsList.Add(IdHelper.NormalizeGuid(development.DevelopmentId));
                }
            }

            return new DevelopmentsResults
            {
                Items = new List<DynamicsDevelopments>
                {
                    new DynamicsDevelopments
                    {
                        DevelopmentIds = finalDevelopmentsList
                    }
                }
            };
        }
    }
}