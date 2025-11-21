using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.JsonResults.Models;
using BG.Foundation.QueryStringsManager.Utils;
using System;
using System.Web.Mvc;

namespace BG.Foundation.JsonResults.CustomAttributes
{
    public class ApiAuthorizeAttribute : AuthorizeAttribute
    {
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            if (Authorize())
            {
                return;
            }

            HandleUnauthorizedRequest(filterContext);
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            var result = new JsonDotNetResult
            {
                Data = new JsonResponseModel<object>
                {
                    Status = BumbleBeeScSettings.Constants.HttpStatusCode.Unauthorized
                },
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };

            filterContext.Result = result;
        }

        private bool Authorize()
        {
            try
            {
                var previewQs = QueryStringsHelper.RequestQueryString(WebsiteQueryStrings.PreviewDevice.Description());
                if (!string.IsNullOrWhiteSpace(previewQs) && MachineHelper.MachineIsContentManagement())
                {
                    return true;
                }

                return Sitecore.Context.User.IsAuthenticated;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}