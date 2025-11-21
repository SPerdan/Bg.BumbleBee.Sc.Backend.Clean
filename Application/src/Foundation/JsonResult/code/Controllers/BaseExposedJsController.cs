using System;
using System.Net;
using System.Web.Mvc;

namespace BG.Foundation.JsonResults.Controllers
{
    public class BaseExposedJsController : JsonController
    {
        // GET: BaseExposed
        public bool IsAuthenticated()
        {
            var securityToken = Sitecore.Configuration.Settings.GetSetting(BG.Foundation.BumbleBeeScSettings.Constants.SitecoreExposedApi.SecurityTokenSetting);
            if (string.IsNullOrEmpty(securityToken))
            {
                ControllerContext.HttpContext.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return false;//security token should not be available on CD server
            }
            try
            {
                var request = HttpContext.Request;
                var token = request.Headers[BG.Foundation.BumbleBeeScSettings.Constants.SitecoreExposedApi.SecurityTokenHeader];
                if (securityToken.Equals(token))
                {
                    return true;
                }
            }
            catch (Exception)
            {
                ControllerContext.HttpContext.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return false;
            }
            ControllerContext.HttpContext.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            return false;
        }
         
    }
}