using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Common.Models;
using BG.Foundation.CookiesManager.Services;
using BG.Foundation.QueryStringsManager.Utils;
using BG.Foundation.SessionManager.Services;
using BG.Foundation.Utilities.Extensions;
using Sitecore.Data;
using Sitecore.Data.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace BG.Foundation.Common.Services
{
    public class TrackingDetailsCookieService : ITrackingDetailsCookieService
    {
        private readonly ISessionManagerService _sessionManagerService;
        private readonly ICookiesService _cookiesService;
        private List<string> _utmParameters;

        public TrackingDetailsCookieService(ISessionManagerService sessionManagerService, ICookiesService cookiesService)
        {
            _sessionManagerService = sessionManagerService;
            _cookiesService = cookiesService;
            _utmParameters = GetUtmParamList();
        }

        public bool IgnoreTrackingUtm(string param)
        {
            bool status = true;
            var trackingQueryModel = GetTrackingQueryParameterValuesList();
            var requestParams = Sitecore.Web.WebUtil.ParseQueryString(param);
            foreach (var requestParam in requestParams)
            {
                var paramName = requestParam.Key?.ToLower();
                var paramValue = requestParam.Value?.ToLower()?.Trim();
                if (paramName == null || paramValue == null)
                {
                    continue;
                }
                if (trackingQueryModel.ParameterValues.TryGetValue(requestParam.Key.ToLower(), out var trackingParamValue) && CheckUtmValue(trackingParamValue, paramValue))
                {
                    status = false;
                    break;
                }
            }
            return status;
        }

        public void UpdateApplicationScope()
        {
            var trackingQueryModel = GetTrackingQueryModel();
            _sessionManagerService.SetApplicationValue(ref trackingQueryModel, Constants.TrackingQueryParameterValues.ApplicationVariable);
        }

        private bool CheckUtmValue(string trackingParamValue, string paramValue)
        {
            return trackingParamValue.Equals(Constants.TrackingQueryParameterValues.Any, StringComparison.OrdinalIgnoreCase) || trackingParamValue.Equals(paramValue, StringComparison.OrdinalIgnoreCase);
        }

        private TrackingQueryModel GetTrackingQueryParameterValuesList()
        {           
            var trackingQueryModel = _sessionManagerService.GetApplicationValue<TrackingQueryModel>(Constants.TrackingQueryParameterValues.ApplicationVariable);
            if (trackingQueryModel != null)
            {
                return trackingQueryModel;
            }
            trackingQueryModel = GetTrackingQueryModel();
            _sessionManagerService.SetApplicationValue(ref trackingQueryModel, Constants.TrackingQueryParameterValues.ApplicationVariable);
            return trackingQueryModel;
        }

        private TrackingQueryModel GetTrackingQueryModel()
        {
            var trackingQueryModel = new TrackingQueryModel();

            var path = Sitecore.Configuration.Settings.GetSetting(Constants.TrackingQueryParameterValues.Path);
            var item = ItemExtensions.GetItemByPath(path);
            if (item != null && item.TemplateID == Templates.TrackingQueryParameter.ID)
            {
                var nameValueList = item[Templates.TrackingQueryParameter.Fields.TrackingQueryParameterValues];
                if (!string.IsNullOrWhiteSpace(nameValueList))
                {
                    var parsedQueryString = Sitecore.Web.WebUtil.ParseQueryString(nameValueList);
                    if (parsedQueryString != null)
                    {
                        string decodedParam;
                        foreach (var param in parsedQueryString)
                        {
                            decodedParam = HttpUtility.UrlDecode(param.Value, Encoding.UTF8);
                            trackingQueryModel.ParameterValues.Add(param.Key.ToLower(), decodedParam);
                        }
                    }
                }
            }
            return trackingQueryModel;
        }

        public string GetUtmParams()
        {
            var cookieValue = _cookiesService.GetCookieValue(CookiesManager.Constants.CookieSettings.TrackingDetailsCookie.Name);
            if (!string.IsNullOrWhiteSpace(cookieValue))
            {
                return SiteHtmlHelper.InputEscapedText(cookieValue, CookiesManager.Constants.CookieSettings.TrackingDetailsCookie.RegexRuleForTrackingCookie);
            }

            if (!_cookiesService.CheckIfCookieExists(CookiesManager.Constants.CookieSettings.TrackingDetailsCookie.Name))
            {
                var queryString = HttpContext.Current.Request.QueryString;
                var externalQueryStrings = QueryStringsHelper.ExcludeWebsiteQueryString(queryString);
                if (IgnoreTrackingUtm(externalQueryStrings) && RequestHasUtmParams())
                {
                    return SiteHtmlHelper.InputEscapedText(externalQueryStrings, CookiesManager.Constants.CookieSettings.TrackingDetailsCookie.RegexRuleForTrackingCookie);
                }
            }
            return string.Empty;
        }

        private bool RequestHasUtmParams()
        {
            var allKeys = HttpContext.Current.Request.QueryString.AllKeys.ToList();
            var intersection = allKeys.Intersect(_utmParameters, StringComparer.OrdinalIgnoreCase);
            return intersection.Count() == _utmParameters.Count();
        }

        private List<string> GetUtmParamList()
        {
            var utmParameters = _sessionManagerService.GetApplicationValue<List<string>>(Constants.TrackingQueryParameterValues.UtmParameters);
            if (utmParameters != null && utmParameters.Any())
            {
                return utmParameters;
            }
            else
            {
                utmParameters = new List<string>();
                var folder = ItemExtensions.GetItemById(Constants.TrackingQueryParameterValues.UtmParametersFolderId);
                if (folder != null && folder.HasChildren && folder.Children.Any(a => a.TemplateID == Templates.UtmParams.ID))
                {
                    foreach (Item child in folder.Children)
                    {
                        if (child.TemplateID == Templates.UtmParams.ID)
                        {
                            utmParameters.Add(child[Templates.UtmParams.Fields.Value]);
                        }
                    }
                    if (utmParameters.Any())
                    {
                        _sessionManagerService.SetApplicationValue(ref utmParameters, Constants.TrackingQueryParameterValues.UtmParameters);
                    }
                }
            }
            return utmParameters;
        }
    }
}