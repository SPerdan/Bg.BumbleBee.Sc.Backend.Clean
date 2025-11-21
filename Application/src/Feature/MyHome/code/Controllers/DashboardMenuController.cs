using BG.Feature.MyHome.Services;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.SessionManager.Services;
using Microsoft.Owin.Security;
using Sitecore.Security.Authentication;
using System.Web;
using System.Web.Mvc;

namespace BG.Feature.MyHome.Controllers
{
    [RoutePrefix("api")]
    public class DashboardMenuController : Controller
    {
        private static readonly string SignInPolicyId = Sitecore.Configuration.Settings.GetSetting(Constants.AdB2CSettings.SignInPolicyId);

        private readonly ISessionManagerService _sessionManagerService;
        private readonly IDashboardMenuService _dashboardMenuService;

        public DashboardMenuController(ISessionManagerService sessionManagerService, IDashboardMenuService dashboardMenuService)
        {
            _sessionManagerService = sessionManagerService;
            _dashboardMenuService = dashboardMenuService;
        }

        public ActionResult GetDashboardMenu()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return new EmptyResult();
            }

            var model = _dashboardMenuService.GetDashboardMenuModel();
            return View("~/Views/Feature/MyHome/DashboardMenu.cshtml", model);
        }

        [Route("logout")]
        public void LogOut()
        {
            var dashboardPageUrl = ItemExtensions.GetPageUrlFromReferencedItem(Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterLogout, Foundation.BumbleBeeScSettings.Constants.Paths.SitePageUrlSettingsItem);

            if (Request.IsAuthenticated)
            {
                var callbackUrl = $"{ItemExtensions.ResolveDomain()}/identity/postexternallogout?ReturnUrl={dashboardPageUrl}";
                HttpContext.GetOwinContext().Authentication.SignOut(new AuthenticationProperties { RedirectUri = callbackUrl }, Constants.AdB2CSettings.IdentityProviderId, SignInPolicyId);
                _sessionManagerService.Abandon();
                AuthenticationManager.Logout();
            }
            else
            {
                Response.Redirect(dashboardPageUrl);
            }
        }
    }
}