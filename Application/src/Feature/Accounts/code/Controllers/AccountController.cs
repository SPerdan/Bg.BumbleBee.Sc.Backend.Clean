using BG.Feature.Accounts.Services;
using BG.Foundation.ADB2C.Manager;
using BG.Foundation.ADB2C.Models;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Common.CustomAttributes;
using BG.Foundation.Common.Services;
using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.ExternalWebAPI.Services;
using BG.Foundation.QueryStringsManager.Utils;
using BG.Foundation.SessionManager.Services;
using Microsoft.Owin.Security;
using Sitecore.Diagnostics;
using System;
using System.Linq;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;

namespace BG.Feature.Accounts.Controllers
{
    [RoutePrefix("api")]
    public class AccountController : Controller
    {
        private static readonly string SignInPolicyId = Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.SignInPolicyId);
        private static readonly string SignUpPolicyId = Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.SignUpPolicyId);
        private static readonly string DeleteAccountPolicyId = Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.DeleteAccountPolicyId);
        private static readonly string ChangePasswordPolicyId = Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.ChangePassPolicySettingName);

        private readonly IAccountService _accountService;
        private readonly IAdb2CClaimsManager _adb2CClaimsManager;
        private readonly IODataServices<ContactInformation> _oDataServices;
        private readonly ISessionManagerService _sessionManagerService;
        private readonly IUserProfileService _userProfileService;

        public AccountController(IAccountService accountService,
            IAdb2CClaimsManager adb2CClaimsManager,
            IODataServices<ContactInformation> oDataServices,
            ISessionManagerService sessionManagerService,
            IUserProfileService userProfileService)
        {
            _accountService = accountService;
            _adb2CClaimsManager = adb2CClaimsManager;
            _oDataServices = oDataServices;
            _sessionManagerService = sessionManagerService;
            _userProfileService = userProfileService;
        }

        // GET: Account
        public ActionResult SignInSignUp()
        {
            _accountService.RedirectLoggedInUser();

            var model = _accountService.GetRenderingContextItem();
            return View("~/Views/Feature/Accounts/SignInSignUpAccount.cshtml", model);
        }

        [Route("signin")]
        [HttpGet]
        public void SignIn()
        {
            var returnUrl = QueryStringsHelper.RequestQueryString(WebsiteQueryStrings.ReturnUrl.Description());
            var dashboardUrl = ItemExtensions.GetPageUrlFromReferencedItem(Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.MyHome,
                Foundation.BumbleBeeScSettings.Constants.Paths.SitePageUrlSettingsItem);
            var returnToPreviousUrl = returnUrl.Equals(dashboardUrl) ? string.Empty : returnUrl;
            var redirectAfterSignIn = ItemExtensions.GetPageUrlFromReferencedItem(Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterSignIn,
                Foundation.BumbleBeeScSettings.Constants.Paths.SitePageUrlSettingsItem);
            var mhpRedirectAfterSignIn = ItemExtensions.GetPageUrlFromReferencedItem(Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.MhpRedirectAfterSignIn,
                Foundation.BumbleBeeScSettings.Constants.Paths.SitePageUrlSettingsItem);

            if (Request.IsAuthenticated)
            {
                var sessionUserProfile = _sessionManagerService.GetSessionValue<ContactInformation>(
                    Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey);
                if (sessionUserProfile?.UserProperties != null && sessionUserProfile.UserProperties.Any())
                {
                    Response.Redirect(mhpRedirectAfterSignIn);
                    return;
                }

                Response.Redirect(redirectAfterSignIn);
                return;
            }

            var redirectUri = $"/identity/externallogincallback?returnurl={HttpUtility.UrlEncode(Url.Action("ExternalCallback", "Account", new { callbackUrl = redirectAfterSignIn, mhpCallbackUrl = mhpRedirectAfterSignIn, previousUrl = returnToPreviousUrl }))}";

            HttpContext.GetOwinContext().Authentication
                .Challenge(new AuthenticationProperties { RedirectUri = redirectUri }, SignInPolicyId);
        }

        [Route("signup")]
        [HttpGet]
        public void SignUp()
        {
            var dashboardPageUrl = ItemExtensions.GetPageUrlFromReferencedItem(Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterSignUp, Foundation.BumbleBeeScSettings.Constants.Paths.SitePageUrlSettingsItem);

            if (!Request.IsAuthenticated)
            {
                var redirectUri = $"/identity/externallogincallback?returnurl={Url.Action("ExternalCallback", "Account", new { callbackUrl = dashboardPageUrl })}";

                HttpContext.GetOwinContext().Authentication
                    .Challenge(new AuthenticationProperties { RedirectUri = redirectUri }, SignUpPolicyId);
            }
            else
            {
                Response.Redirect(dashboardPageUrl);
            }
        }

        [CustomAuthorize]
        public ActionResult DeleteUserAccount()
        {
            return View("~/Views/Feature/Accounts/DeleteAccount.cshtml");
        }

        [Authorize]
        [Route("deleteaccount")]
        [HttpGet]
        public void DeleteAccount()
        {
            var callbackUrl = ItemExtensions.GetPageUrlFromReferencedItem(Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterLogout, Foundation.BumbleBeeScSettings.Constants.Paths.SitePageUrlSettingsItem);

            if (Request.IsAuthenticated)
            {
                var redirectUri = $"/identity/externallogincallback?returnurl={Url.Action("ExternalCallback", "Account", new { callbackUrl })}";

                HttpContext.GetOwinContext().Authentication
                    .Challenge(new AuthenticationProperties { RedirectUri = redirectUri }, DeleteAccountPolicyId);
            }
            else
            {
                Response.Redirect(callbackUrl);
            }
        }

        [CustomAuthorize]
        public ActionResult UpdatePassword()
        {
            return View("~/Views/Feature/Accounts/ChangePassword.cshtml");
        }

        [Authorize]
        [Route("changepassword")]
        public void ChangePassword()
        {
            var returnUrl = ItemExtensions.GetPageUrlFromReferencedItem(
                Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterChangingPassword,
                Foundation.BumbleBeeScSettings.Constants.Paths.SitePageUrlSettingsItem);

            if (Request.IsAuthenticated)
            {
                var redirectUri = $"/identity/externallogincallback?returnurl={Url.Action("ExternalCallback", "Account", new { callbackUrl = returnUrl })}";

                HttpContext.GetOwinContext().Authentication
                    .Challenge(new AuthenticationProperties { RedirectUri = redirectUri }, ChangePasswordPolicyId);
            }
            else
            {
                Response.Redirect(returnUrl);
            }
        }

        [Route("externalcallback")]
        [Authorize]
        public ActionResult ExternalCallback(string callbackUrl, string mhpCallbackUrl, string previousUrl)
        {
            //the policy name will tell us the previous action from where the user returned (sign in, sign up, delete user, etc)
            var policyName = _adb2CClaimsManager.GetPreviousAction(ClaimsPrincipal.Current?.Claims);
            var profile = _adb2CClaimsManager.GetUserProfileFromClaims(ClaimsPrincipal.Current?.Claims);

            //Sign In and SignUp
            if (policyName.Equals(SignInPolicyId, StringComparison.CurrentCultureIgnoreCase) || policyName.Equals(SignUpPolicyId, StringComparison.InvariantCultureIgnoreCase))
            {
                bool? loggedIn = true;
                _sessionManagerService.SetSessionValue(ref loggedIn, Constants.CodeSettings.LoginEvent);

                return Redirect(SignInSignUpExternalCallback(policyName, callbackUrl, mhpCallbackUrl, previousUrl, profile));
            }

            //Delete
            if (policyName.Equals(DeleteAccountPolicyId, StringComparison.CurrentCultureIgnoreCase))
            {
                return Redirect(DeleteExternalCallback(callbackUrl, profile));
            }

            //Change Password
            if (policyName.Equals(ChangePasswordPolicyId, StringComparison.CurrentCultureIgnoreCase))
            {
                return Redirect(ChangePasswordExternalCallback(callbackUrl, profile));
            }

            return Redirect(callbackUrl);
        }

        public string InjectUserIDJsonPacket()
        {
            var userIDJSSnippet = string.Empty;
            var loggedIn = _sessionManagerService.GetSessionValue<bool?>(Constants.CodeSettings.LoginEvent);

            try
            {
                if (Request.IsAuthenticated && (loggedIn != null && loggedIn == true))
                {
                    _sessionManagerService.RemoveSessionValue(Constants.CodeSettings.LoginEvent);

                    var rawJSSnippetItem = Sitecore.Context.Database.GetItem(Templates.LoginDataLayerTracking.ID);

                    if (rawJSSnippetItem != null)
                    {
                        var rawJSSnippet = rawJSSnippetItem.Fields[Templates.LoginDataLayerTracking.Fields.JSSnippet].Value.Trim();
                        var profile = _adb2CClaimsManager.GetUserProfileFromClaims(ClaimsPrincipal.Current?.Claims);

                        if (profile != null)
                        {
                            userIDJSSnippet = rawJSSnippet.Replace(Constants.CodeSettings.ADB2CIDToken, profile.ObjectId.ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error($"Error creating UserID Json JS Snippet - InjectUserIDJsonPacket() - {ex.Message}", this);
            }

            return userIDJSSnippet;
        }

        private string SignInSignUpExternalCallback(string policyName, string callbackUrl, string mhpCallbackUrl, string previousUrl, UserProfile profile)
        {
            if (string.IsNullOrWhiteSpace(mhpCallbackUrl))
            {
                mhpCallbackUrl = Constants.Account.FallBackUrl;
            }

            try
            {
                var dynamicsProfile = _userProfileService.SetUserProfile(policyName, profile);

                var userCallbackUrl = dynamicsProfile.UserProperties != null && dynamicsProfile.UserProperties.Any()
                    ? mhpCallbackUrl
                    : callbackUrl;

                return !string.IsNullOrWhiteSpace(previousUrl) ? previousUrl : userCallbackUrl;
            }
            catch (Exception ex)
            {
                Log.Error($"Error in External Callback with return url {callbackUrl} - {ex.Message}", this);

                return ItemExtensions.GetReturnUrlAfterException(Request.IsAuthenticated);
            }
        }

        private string DeleteExternalCallback(string callbackUrl, UserProfile profile)
        {
            try
            {
                using (_oDataServices)
                {
                    var sessionUserProfile = _sessionManagerService.GetSessionValue<ContactInformation>(
                        Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey);
                    if (profile.ContactId.Equals(sessionUserProfile.CurrentUserProfile.ContactId))
                    {
                        sessionUserProfile.ADB2CID = string.Empty;
                        _oDataServices.Update(sessionUserProfile,
                            sessionUserProfile.CurrentUserProfile.ContactId);
                        _accountService.RemoveAllUserReferences(profile);
                        callbackUrl = Constants.LogOut.LogOutUrl;
                    }
                }

                return callbackUrl;
            }
            catch (Exception ex)
            {
                Log.Error($"Error in External Callback - DeleteAccount with return url {callbackUrl}, Message - {ex.Message}  StackTrace: {ex.StackTrace}", ex, this);
                return Constants.LogOut.LogOutUrl;
            }
        }

        private string ChangePasswordExternalCallback(string callbackUrl, UserProfile profile)
        {
            try
            {
                using (_oDataServices)
                {
                    var dynamicsProfile = _oDataServices.Load(profile.ContactId);
                    dynamicsProfile.CurrentUserProfile = profile;
                    _sessionManagerService.SetSessionValue(ref dynamicsProfile,
                        Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey);
                }
            }
            catch (Exception ex)
            {
                Log.Error($"Error in External Callback with return url {callbackUrl} - {ex.Message}", this);

                return Constants.Account.FallBackUrl;
            }

            if (!string.IsNullOrWhiteSpace(callbackUrl))
            {
                _sessionManagerService.SetFeedbackMessageSession();
            }
            else
            {
                _sessionManagerService.SetFeedbackMessageSession(false);
                callbackUrl = Constants.Account.FallBackUrl;
            }

            return callbackUrl;
        }
    }
}