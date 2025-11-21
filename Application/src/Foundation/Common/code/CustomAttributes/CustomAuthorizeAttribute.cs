using System;
using Sitecore;
using System.Web.Mvc;

namespace BG.Foundation.Common.CustomAttributes
{
    public class CustomAuthorizeAttribute : AuthorizeAttribute
    {
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            if (IsPageModeNotNormal())
            {
                return;
            }

            if (Context.User.IsAuthenticated)
            {
                return;
            }
            HandleUnauthorizedRequest(filterContext);
        }


        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            filterContext.Result = new HttpUnauthorizedResult();
        }

        private static bool IsPageModeNotNormal()
        {
            try
            {
                return !Context.PageMode.IsNormal;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}