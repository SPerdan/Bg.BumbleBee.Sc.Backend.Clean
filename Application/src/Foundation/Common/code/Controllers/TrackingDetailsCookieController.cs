using BG.Foundation.Utilities.Utils;
using BG.Foundation.JsonResults.Controllers;
using Sitecore.Diagnostics;
using System;
using System.Web.Mvc;
using BG.Foundation.QueryStringsManager.Utils;
using BG.Foundation.Common.Helpers;
using BG.Foundation.Common.Services;

namespace BG.Foundation.Common.Controllers
{
    [RoutePrefix("api")]
    public class TrackingDetailsCookieController : JsonController
    {
        private readonly ITrackingDetailsCookieService _trackingDetailsCookieService;
        internal static IRequestParser RestrictionsBasedIp { get; set; } = new RequestParser();

        public TrackingDetailsCookieController(ITrackingDetailsCookieService trackingDetailsCookieService)
        {
            _trackingDetailsCookieService = trackingDetailsCookieService;
        }

        [Route("updateapplicationscope/{userName}/{hashKey}")]
        [HttpGet]
        public string UpdateApplicationScope(string userName = "", string hashKey = "")
        {
            try
            {                
                if (ApiHelper.Proceed(userName, hashKey))
                {
                    _trackingDetailsCookieService.UpdateApplicationScope();
                    return Foundation.Common.Constants.Success;
                }
            }
            catch (Exception e)
            {
                Log.Error("TrackingDetailsCookieController - An Error occured while trying to update UTM parametes application scope.", e, this);
            }
            return string.Empty;
        }

        [Route("checkutmexceptions")]
        [HttpGet]
        public JsonResult CheckUTMExceptions()
        {
            try
            {
                var queryString = QueryStringsHelper.ExcludeWebsiteQueryString(Request.QueryString);
                var result = new { track = !string.IsNullOrWhiteSpace(queryString) ? _trackingDetailsCookieService.IgnoreTrackingUtm(queryString) : false };
                return JsonSuccess(result);
            }
            catch (Exception e)
            {
                Log.Error("TrackingDetailsCookieController - An Error occured while trying to update UTM parametes application scope.", e, this);
                return JsonFailure();
            }
        }
    }
}