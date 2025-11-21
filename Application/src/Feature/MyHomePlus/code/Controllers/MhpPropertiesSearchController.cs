using BG.Feature.MyHomePlus.Services;
using BG.Foundation.AzureSearch.Models.PropertiesSearch;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.JsonResults.Controllers;
using BG.Foundation.JsonResults.CustomAttributes;
using BG.Foundation.SessionManager.Services;
using Sitecore.Data;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace BG.Feature.MyHomePlus.Controllers
{
    public class MhpPropertiesSearchController : JsonController
    {
        private readonly IMhpPropertiesService _propertiesService;
        private readonly ISessionManagerService _sessionManagerService;

        public MhpPropertiesSearchController(IMhpPropertiesService propertiesService, ISessionManagerService sessionManagerService)
        {
            _propertiesService = propertiesService;
            _sessionManagerService = sessionManagerService;
        }

        [ApiAuthorize]
        public JsonResult Properties(int noOfItemsPerPage, string developmentId)
        {
            try
            {
                ShortID.TryParse(developmentId, out var devId);

                if (ID.IsNullOrEmpty(devId?.ToID()))
                {
                    var errorMessage = DictionaryHelper.Dictionary("/PropertiesSearchNoDevelopmentId",
                        "Development id can't be null!");
                    return JsonFailure(errorMessage);
                }

                var sessionUserProfile = _sessionManagerService.GetSessionValue<ContactInformation>(
                    Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey);

                if (sessionUserProfile?.UserProperties == null || !sessionUserProfile.UserProperties.Any())
                {
                    var errorMessage = DictionaryHelper.Dictionary("/PropertiesSearchNoPropertiesAssigned",
                        "User has no properties assigned");
                    return JsonFailure(errorMessage);
                }

                var listOfProps = sessionUserProfile.UserProperties.Select(userProperty => 
                    new KeyValuePair<string, string>(userProperty.SiteCode, userProperty.FinancePlotNumber)).ToList();

                var query = new PropertiesQuery
                {
                    DevelopmentId = devId?.ToID(),
                    PropertySiteCodesPlotCodes = listOfProps
                };

                var result = _propertiesService.GetPropertiesTableData(devId?.ToID(), noOfItemsPerPage, query, sessionUserProfile.UserProperties);
                return result != null  ? JsonSuccess(result) : JsonFailure();
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(MhpPropertiesSearchController));
                return JsonFailure();

            }
        }
    }
}