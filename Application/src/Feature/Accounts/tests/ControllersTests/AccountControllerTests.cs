using BG.Feature.Accounts.Controllers;
using BG.Feature.Accounts.Services;
using BG.Feature.Accounts.Tests.Helpers;
using BG.Foundation.ADB2C.Manager;
using BG.Foundation.ADB2C.Models;
using BG.Foundation.Common.Services;
using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.ExternalWebAPI.Services;
using BG.Foundation.SessionManager.Models;
using BG.Foundation.SessionManager.Services;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;
using Xunit;

namespace BG.Feature.Accounts.Tests.ControllersTests
{
    public class AccountControllerTests : IDisposable
    {
        private const string ExpUrl = "/identity/externallogincallback?returnurl=/";
        private const string RedirectDeleteAccountUrl = "/api/logout";

        private const string jsSnippetId = "0000-0000-0000-0000";
        private const string jsSnippetIn = "<script type=\"application/ld+json\">'userId':'{{ADB2C-ID}}')</script>";
        private readonly string jsSnippetOut = $"<script type=\"application/ld+json\">'userId':'{jsSnippetId}')</script>";

        private readonly IAccountService _substituteAccountService;
        private readonly IAdb2CClaimsManager _adb2CClaimsManager;
        private readonly IODataServices<ContactInformation> _substituteIoDataServices;
        private readonly ISessionManagerService _sessionManagerService;
        private readonly IUserProfileService _userProfileService;
        private readonly Db _db;

        // Will run before each test
        public AccountControllerTests()
        {
            _db = new Db();
            _db.Configuration.Settings["Berkeley_ResetPasswordPolicyId"] = "B2C_1A_PasswordReset";
            _db.Configuration.Settings["Berkeley_SignInPolicyId"] = "B2C_1A_SignIn";
            _db.Configuration.Settings["Berkeley_SignUpPolicyId"] = "B2C_1A_SignUp";
            _db.Configuration.Settings["Berkeley_DeleteAccountPolicyId"] = "B2C_1A_DeleteAccount";
            _db.Configuration.Settings["SitePageUrlSettingsItem"] = "/Home";

            _substituteAccountService = Substitute.For<IAccountService>();
            _adb2CClaimsManager = Substitute.For<IAdb2CClaimsManager>();
            _substituteIoDataServices = Substitute.For<IODataServices<ContactInformation>>();
            _sessionManagerService = Substitute.For<ISessionManagerService>();
            _userProfileService = Substitute.For<IUserProfileService>();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposing || _db == null)
            {
                return;
            }
            _db.Dispose();
        }

        [Fact]
        public void SignInSignUp_Default_ResponseNotNull()
        {
            // Create test item
            var dbItem = new DbItem("Item", ID.NewID);
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            // setup substitutes
            _substituteAccountService.GetRenderingContextItem().Returns(item);
            var signInSignUpAccountController = new AccountController(_substituteAccountService, _adb2CClaimsManager, _substituteIoDataServices, _sessionManagerService, _userProfileService);

            // Act
            var result = signInSignUpAccountController.SignInSignUp();

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void ExternalCallback_SignInSignUp_ReturnsValue()
        {
            AccountsHelper.SetFakeHttpContext();

            const string returnUrl = "/";

            const string policyName = "B2C_1A_SignIn";
            var claims = AccountsHelper.MockPreviousAction(policyName);
            _adb2CClaimsManager.GetPreviousAction(claims).ReturnsForAnyArgs(policyName);

            var userProfile = AccountsHelper.MockUserProfile();
            _adb2CClaimsManager.GetUserProfileFromClaims(claims).ReturnsForAnyArgs(userProfile);

            var dynamicsProfile = AccountsHelper.MockDynamicsProfile(userProfile, true);
            _substituteIoDataServices.Load(userProfile.ContactId).ReturnsForAnyArgs(dynamicsProfile);

            _sessionManagerService.WhenForAnyArgs(x => x.SetSessionValue(ref dynamicsProfile,
                    Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey))
                .Do(x => HttpContext.Current.Session.Add
                    (Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey, dynamicsProfile));

            _sessionManagerService.SetSessionValue(ref dynamicsProfile,
                Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey);

            _userProfileService.SetUserProfile(policyName, userProfile).ReturnsForAnyArgs(dynamicsProfile);

            var sessionValue = (ContactInformation)HttpContext.Current.Session[Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey];

            // Act
            var accountController = new AccountController(_substituteAccountService, _adb2CClaimsManager, _substituteIoDataServices, _sessionManagerService, _userProfileService);
            var result = accountController.ExternalCallback(returnUrl, string.Empty, string.Empty);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(sessionValue.ADB2CID, dynamicsProfile.ADB2CID);
            Assert.Equal(sessionValue.UserProperties.Count(), dynamicsProfile.UserProperties.Count());
        }

        [Fact]
        public void ExternalCallback_SignInSignUp_ThrowsException()
        {
            AccountsHelper.SetFakeHttpContext();

            const string returnUrl = "/";

            const string policyName = "B2C_1A_SignIn";
            var claims = AccountsHelper.MockPreviousAction(policyName);
            _adb2CClaimsManager.GetPreviousAction(claims).ReturnsForAnyArgs(policyName);

            var userProfile = AccountsHelper.MockUserProfile();
            _adb2CClaimsManager.GetUserProfileFromClaims(claims).ReturnsForAnyArgs(userProfile);

            var dynamicsProfile = AccountsHelper.MockDynamicsProfile(userProfile);
            _substituteIoDataServices.Load(userProfile.ContactId).ReturnsForAnyArgs(dynamicsProfile);

            _sessionManagerService.WhenForAnyArgs(x => x.SetSessionValue(ref dynamicsProfile,
                    Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey))
                .Do(x => HttpContext.Current.Session.Add
                    (Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey, dynamicsProfile));

            _sessionManagerService.SetSessionValue(ref dynamicsProfile,
                Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey);

            _userProfileService.SetUserProfile(policyName, userProfile).ThrowsForAnyArgs(new Exception());

            var sessionValue = (ContactInformation)HttpContext.Current.Session[Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey];

            var siteContext = AccountsHelper.SetFakeSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                AccountsHelper.SetSearchReferencedItems(Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterSignIn, _db);
                // Act
                var accountController = new AccountController(_substituteAccountService, _adb2CClaimsManager, _substituteIoDataServices, _sessionManagerService, _userProfileService);
                AccountsHelper.SetAccountControllerWithOwinContext(accountController, ExpUrl, true);
                var result = accountController.ExternalCallback(returnUrl, string.Empty, string.Empty);

                // Assert
                Assert.NotNull(result);
                Assert.Equal(sessionValue.ADB2CID, dynamicsProfile.ADB2CID);
                Assert.Equal(sessionValue.UserProperties.Count(), dynamicsProfile.UserProperties.Count());
            }
        }

        [Fact]
        public void ExternalCallback_Default_RedirectToSignUp()
        {
            var accountController = new AccountController(_substituteAccountService, _adb2CClaimsManager, _substituteIoDataServices, _sessionManagerService, _userProfileService);

            // Act
            var result = accountController.ExternalCallback("/", string.Empty, string.Empty);

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void SignIn_Default_ReturnsCallBackWhenAuthenticated()
        {
            // Create test item
            var dbItem = new DbItem("Item", ID.NewID);

            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            // setup substitutes
            _substituteAccountService.GetRenderingContextItem().Returns(item);
            var siteContext = AccountsHelper.SetFakeSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                AccountsHelper.SetSearchReferencedItems(Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterSignIn, _db);

                var signInSignUpAccountController = new AccountController(_substituteAccountService, _adb2CClaimsManager, _substituteIoDataServices, _sessionManagerService, _userProfileService)
                {
                    ControllerContext = AccountsHelper.SetControllerContext(true)
                };

                // Act
                signInSignUpAccountController.SignIn();

                // Assert
                Assert.True(signInSignUpAccountController.Request.IsAuthenticated);
            }
        }

        [Fact]
        public void SignIn_Default_ReturnsCallBackWhenNotAuthenticated()
        {
            // Create test item
            var dbItem = new DbItem("Item", ID.NewID);
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            // setup substitutes
            _substituteAccountService.GetRenderingContextItem().Returns(item);

            var siteContext = AccountsHelper.SetFakeSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                AccountsHelper.SetSearchReferencedItems(Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterSignIn, _db);
                var accountController = new AccountController(
                    _substituteAccountService, _adb2CClaimsManager, _substituteIoDataServices, _sessionManagerService, _userProfileService);
                AccountsHelper.SetAccountControllerWithOwinContext(accountController, ExpUrl, false);

                // Act
                accountController.SignIn();

                // Assert
                Assert.NotNull(accountController.Url);
            }
        }

        [Fact]
        public void SignUp_Default_ReturnsCallBackWhenAuthenticated()
        {
            // Create test item
            var dbItem = new DbItem("Item", ID.NewID);
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            // setup substitutes
            _substituteAccountService.GetRenderingContextItem().Returns(item);

            var siteContext = AccountsHelper.SetFakeSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                AccountsHelper.SetSearchReferencedItems(Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterSignUp, _db);
                var signInSignUpAccountController = new AccountController(_substituteAccountService, _adb2CClaimsManager, _substituteIoDataServices, _sessionManagerService, _userProfileService)
                {
                    ControllerContext = AccountsHelper.SetControllerContext(true)
                };

                // Act
                signInSignUpAccountController.SignUp();

                // Assert
                Assert.True(signInSignUpAccountController.Request.IsAuthenticated);
            }
        }

        [Fact]
        public void SignUp_Default_ReturnsCallBackWhenNotAuthenticated()
        {
            // Create test item
            var dbItem = new DbItem("Item", ID.NewID);
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            // setup substitutes
            _substituteAccountService.GetRenderingContextItem().Returns(item);

            var siteContext = AccountsHelper.SetFakeSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                AccountsHelper.SetSearchReferencedItems(Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterSignUp, _db);

                var accountController = new AccountController(_substituteAccountService,
                    _adb2CClaimsManager,
                    _substituteIoDataServices,
                    _sessionManagerService,
                    _userProfileService);
                AccountsHelper.SetAccountControllerWithOwinContext(accountController, ExpUrl, false);
                // Act
                accountController.SignUp();

                // Assert
                Assert.NotNull(accountController.Url);
            }
        }

        [Fact]
        public void UpdatePassword_Default_ReturnsViewResult()
        {
            //arrange
            var accountController = new AccountController(_substituteAccountService, _adb2CClaimsManager, _substituteIoDataServices, _sessionManagerService, _userProfileService);

            // act
            var result = accountController.UpdatePassword();

            // assert
            Assert.IsType<ViewResult>(result);
        }

        [Fact]
        public void ChangePassword_Default_ReturnsRedirectWhenNotAuthenticated()
        {
            //arrange
            var siteContext = AccountsHelper.SetFakeSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                AccountsHelper.SetSearchReferencedItems(
                    Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterChangingPassword, _db);

                var accountController = new AccountController(_substituteAccountService, _adb2CClaimsManager, _substituteIoDataServices, _sessionManagerService, _userProfileService)
                {
                    ControllerContext = AccountsHelper.SetControllerContext(false)
                };

                accountController.ChangePassword();
                // Assert
                Assert.False(accountController.Request.IsAuthenticated);
            }
        }

        [Fact]
        public void ChangePassword_Default_ReturnsCallbackWhenAuthenticated()
        {
            var siteContext = AccountsHelper.SetFakeSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                AccountsHelper.SetSearchReferencedItems(
                    Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterChangingPassword,
                    _db);

                var accountController = new AccountController(_substituteAccountService,
                    _adb2CClaimsManager, _substituteIoDataServices, _sessionManagerService, _userProfileService);
                AccountsHelper.SetAccountControllerWithOwinContext(accountController, ExpUrl, true);

                // Act
                accountController.ChangePassword();

                // Assert
                Assert.NotNull(accountController.Url);
            }
        }

        [Fact]
        public void ExternalCallback_ChangePassword_ReturnsNotNull()
        {
            //arrange
            AccountsHelper.SetFakeHttpContext();

            const string policyName = "B2C_1A_PasswordReset";
            const string returnUrl = "/";

            var model = new OperationStatus
            {
                Message = "Your operation was successful",
                Status = Foundation.SessionManager.Constants.StatusMessages.Success
            };

            _sessionManagerService.GetPositiveMessage().Returns(model.Message);

            var claims = new List<Claim>
            {
                new Claim(Foundation.ADB2C.Constants.Adb2CClaims.PolicyName, policyName)
            };
            _adb2CClaimsManager.GetPreviousAction(claims).ReturnsForAnyArgs(policyName);

            var userProfile = AccountsHelper.MockUserProfile();
            _adb2CClaimsManager.GetUserProfileFromClaims(claims).ReturnsForAnyArgs(userProfile);

            var dynamicsProfile = AccountsHelper.MockDynamicsProfile(userProfile);
            _substituteIoDataServices.Load(userProfile.ContactId).ReturnsForAnyArgs(dynamicsProfile);

            _sessionManagerService.WhenForAnyArgs(x => x.SetSessionValue(ref dynamicsProfile,
                    Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey))
                .Do(x => HttpContext.Current.Session.Add
                    (Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey, dynamicsProfile));

            _sessionManagerService.SetSessionValue(ref dynamicsProfile,
                Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey);

            _sessionManagerService.WhenForAnyArgs(x => x.SetFeedbackMessageSession())
                .Do(x => HttpContext.Current.Session.Add(Foundation.SessionManager.Constants.SessionKeys.OperationStatusKey, model));

            _sessionManagerService.SetFeedbackMessageSession();

            var sessionValue = (OperationStatus)HttpContext.Current.Session[Foundation.SessionManager.Constants.SessionKeys.OperationStatusKey];

            var accountController = new AccountController(_substituteAccountService,
                _adb2CClaimsManager, _substituteIoDataServices, _sessionManagerService, _userProfileService);

            // Act
            var result = accountController.ExternalCallback(returnUrl, string.Empty, string.Empty);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(Foundation.SessionManager.Constants.StatusMessages.Success, sessionValue.Status);
        }

        [Fact]
        public void ExternalCallback_ChangePassword_NegativeFeedback_ReturnsNotNull()
        {
            //arrange
            AccountsHelper.SetFakeHttpContext();

            const string policyName = "B2C_1A_PasswordReset";
            const string returnUrl = "/";

            var model = new OperationStatus
            {
                Message = "Your operation was not successful",
                Status = Foundation.SessionManager.Constants.StatusMessages.Failure
            };

            _sessionManagerService.GetNegativeMessage().Returns(model.Message);

            var claims = AccountsHelper.MockPreviousAction(policyName);
            _adb2CClaimsManager.GetPreviousAction(claims).ReturnsForAnyArgs(policyName);

            var userProfile = AccountsHelper.MockUserProfile();
            _adb2CClaimsManager.GetUserProfileFromClaims(claims).ReturnsForAnyArgs(userProfile);

            var dynamicsProfile = AccountsHelper.MockDynamicsProfile(userProfile);
            _substituteIoDataServices.Load(userProfile.ContactId).ReturnsForAnyArgs(dynamicsProfile);

            _sessionManagerService.WhenForAnyArgs(x => x.SetSessionValue(ref dynamicsProfile,
                    Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey))
                .Do(x => HttpContext.Current.Session.Add
                    (Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey, dynamicsProfile));

            _sessionManagerService.SetSessionValue(ref dynamicsProfile,
                Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey);

            _sessionManagerService.WhenForAnyArgs(x => x.SetFeedbackMessageSession())
                .Do(x => HttpContext.Current.Session.Add(Foundation.SessionManager.Constants.SessionKeys.OperationStatusKey, model));

            _sessionManagerService.SetFeedbackMessageSession();

            var sessionValue = (OperationStatus)HttpContext.Current.Session[Foundation.SessionManager.Constants.SessionKeys.OperationStatusKey];

            var accountController = new AccountController(_substituteAccountService,
                _adb2CClaimsManager, _substituteIoDataServices, _sessionManagerService, _userProfileService);

            // Act
            var result = accountController.ExternalCallback(returnUrl, string.Empty, string.Empty);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(Foundation.SessionManager.Constants.StatusMessages.Failure, sessionValue.Status);
        }

        [Fact]
        public void ExternalCallback_DeleteAccount_ReturnsNotNull()
        {
            //arrange
            AccountsHelper.SetFakeHttpContext();

            const string policyName = "B2C_1A_DeleteAccount";

            var claims = AccountsHelper.MockPreviousAction(policyName);
            _adb2CClaimsManager.GetPreviousAction(claims).ReturnsForAnyArgs(policyName);

            var userProfile = AccountsHelper.MockUserProfile();
            _adb2CClaimsManager.GetUserProfileFromClaims(claims).ReturnsForAnyArgs(userProfile);

            var dynamicsProfile = AccountsHelper.MockDynamicsProfile(userProfile);
            _substituteIoDataServices.Load(userProfile.ContactId).ReturnsForAnyArgs(dynamicsProfile);

            _sessionManagerService.WhenForAnyArgs(x => x.SetSessionValue(ref dynamicsProfile,
                    Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey))
                .Do(x => HttpContext.Current.Session.Add
                    (Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey, dynamicsProfile));

            _sessionManagerService.SetSessionValue(ref dynamicsProfile,
                Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey);

            var sessionUserProfile = dynamicsProfile;
            _sessionManagerService.GetSessionValue<ContactInformation>(
             Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey).ReturnsForAnyArgs(sessionUserProfile);

            sessionUserProfile.ADB2CID = string.Empty;
            _substituteIoDataServices.Update(sessionUserProfile, sessionUserProfile.CurrentUserProfile.ContactId);
            _substituteAccountService.RemoveAllUserReferences(sessionUserProfile.CurrentUserProfile);

            var accountController = new AccountController(_substituteAccountService,
                _adb2CClaimsManager, _substituteIoDataServices, _sessionManagerService, _userProfileService);

            // Act
            var result = accountController.ExternalCallback(RedirectDeleteAccountUrl, string.Empty, string.Empty);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(userProfile.ContactId, sessionUserProfile.CurrentUserProfile.ContactId);
            Assert.IsType<RedirectResult>(result);
            Assert.Equal(((RedirectResult)result).Url, RedirectDeleteAccountUrl);
        }

        [Fact]
        public void ExternalCallback_DeleteAccount_ThrowsException()
        {
            //arrange
            AccountsHelper.SetFakeHttpContext();

            const string policyName = "B2C_1A_DeleteAccount";

            var claims = AccountsHelper.MockPreviousAction(policyName);
            _adb2CClaimsManager.GetPreviousAction(claims).ReturnsForAnyArgs(policyName);

            var userProfile = AccountsHelper.MockUserProfile();
            _adb2CClaimsManager.GetUserProfileFromClaims(claims).ReturnsForAnyArgs(userProfile);

            var dynamicsProfile = AccountsHelper.MockDynamicsProfile(userProfile);
            _substituteIoDataServices.Load(userProfile.ContactId).ReturnsForAnyArgs(dynamicsProfile);

            _sessionManagerService.GetSessionValue<ContactInformation>(
                Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey).Throws(new Exception());
            var accountController = new AccountController(_substituteAccountService,
                _adb2CClaimsManager, _substituteIoDataServices, _sessionManagerService, _userProfileService);

            // Act
            var result = accountController.ExternalCallback(RedirectDeleteAccountUrl, string.Empty, string.Empty);

            //Assert
            Assert.NotNull(result);
            Assert.Equal(((RedirectResult)result).Url, RedirectDeleteAccountUrl);
        }

        [Fact]
        public void ExternalCallback_ChangePassword_ReturnsRedirectToFallBackUrl()
        {
            //arrange
            AccountsHelper.SetFakeHttpContext();

            const string policyName = "B2C_1A_PasswordReset";

            var claims = new List<Claim>
            {
                new Claim(Foundation.ADB2C.Constants.Adb2CClaims.PolicyName, policyName)
            };

            _adb2CClaimsManager.GetPreviousAction(claims).ReturnsForAnyArgs(policyName);

            var model = new OperationStatus
            {
                Message = "Your operation failed",
                Status = Foundation.SessionManager.Constants.StatusMessages.Failure
            };

            _sessionManagerService.GetNegativeMessage().Returns(model.Message);

            _sessionManagerService.WhenForAnyArgs(x => x.SetFeedbackMessageSession())
                .Do(x => HttpContext.Current.Session.Add(Foundation.SessionManager.Constants.SessionKeys.OperationStatusKey, model));

            _sessionManagerService.SetFeedbackMessageSession();

            var sessionValue = (OperationStatus)HttpContext.Current.Session[Foundation.SessionManager.Constants.SessionKeys.OperationStatusKey];

            var accountController = new AccountController(_substituteAccountService,
                _adb2CClaimsManager, _substituteIoDataServices, _sessionManagerService, _userProfileService);

            // Act
            var result = accountController.ExternalCallback(null, string.Empty, string.Empty);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(Foundation.SessionManager.Constants.StatusMessages.Failure, sessionValue.Status);
        }

        [Fact]
        public void DeleteUserAccount_Default_ReturnsViewResult()
        {
            //arrange
            var accountController = new AccountController(_substituteAccountService, _adb2CClaimsManager, _substituteIoDataServices, _sessionManagerService, _userProfileService);

            // act
            var result = accountController.DeleteUserAccount();

            // assert
            Assert.IsType<ViewResult>(result);
        }

        [Fact]
        public void DeleteAccount_Default_ReturnsRedirectWhenNotAuthenticated()
        {
            //arrange
            var siteContext = AccountsHelper.SetFakeSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                AccountsHelper.SetSearchReferencedItems(
                    Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterChangingPassword, _db);

                var accountController = new AccountController(_substituteAccountService, _adb2CClaimsManager, _substituteIoDataServices, _sessionManagerService, _userProfileService)
                {
                    ControllerContext = AccountsHelper.SetControllerContext(false)
                };

                accountController.DeleteAccount();
                // Assert
                Assert.False(accountController.Request.IsAuthenticated);
            }
        }

        [Fact]
        public void DeleteAccount_Default_ReturnsCallbackWhenAuthenticated()
        {
            var siteContext = AccountsHelper.SetFakeSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                AccountsHelper.SetSearchReferencedItems(
                    Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterChangingPassword,
                    _db);

                var accountController = new AccountController(_substituteAccountService,
                    _adb2CClaimsManager, _substituteIoDataServices, _sessionManagerService, _userProfileService);
                AccountsHelper.SetAccountControllerWithOwinContext(accountController, ExpUrl, true);

                // Act
                accountController.DeleteAccount();

                // Assert
                Assert.NotNull(accountController.Url);
            }
        }

        [Fact]
        public void InjectUserIDJsonPacket_Default_ReturnsJSSnippetWhenAuthenticated()
        {
            // Arrange
            _sessionManagerService.GetSessionValue<bool?>(Constants.CodeSettings.LoginEvent).Returns(true);

            var siteContext = AccountsHelper.SetFakeSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                AccountsHelper.SetJSSnippetInjectionItems(_db, jsSnippetIn);

                const string policyName = "B2C_1A_SignIn";
                var claims = AccountsHelper.MockPreviousAction(policyName);
                _adb2CClaimsManager.GetPreviousAction(claims).ReturnsForAnyArgs(policyName);

                var userProfile = AccountsHelper.MockUserProfile(jsSnippetId);
                _adb2CClaimsManager.GetUserProfileFromClaims(claims).ReturnsForAnyArgs(userProfile);

                var accountController = new AccountController(_substituteAccountService, _adb2CClaimsManager, _substituteIoDataServices, _sessionManagerService, _userProfileService);
                AccountsHelper.SetAccountControllerWithOwinContext(accountController, ExpUrl, true);

                // Act
                var actual = accountController.InjectUserIDJsonPacket();

                // Assert
                Assert.Equal(jsSnippetOut, actual);
            }
        }

        [Fact]
        public void InjectUserIDJsonPacket_ReturnsEmptyString_WhenNotAuthenticated()
        {
            var siteContext = AccountsHelper.SetFakeSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var accountController = new AccountController(_substituteAccountService, _adb2CClaimsManager, _substituteIoDataServices, _sessionManagerService, _userProfileService);
                AccountsHelper.SetAccountControllerWithOwinContext(accountController, ExpUrl, false);

                // Act
                var actual = accountController.InjectUserIDJsonPacket();

                // Assert
                Assert.Equal(string.Empty, actual);
            }
        }

        [Fact]
        public void InjectUserIDJsonPacket_ReturnsEmptyString_WhenJSSnippetNotFound()
        {
            var siteContext = AccountsHelper.SetFakeSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                const string policyName = "B2C_1A_SignIn";
                var claims = AccountsHelper.MockPreviousAction(policyName);
                _adb2CClaimsManager.GetPreviousAction(claims).ReturnsForAnyArgs(policyName);

                var userProfile = AccountsHelper.MockUserProfile(jsSnippetId);
                _adb2CClaimsManager.GetUserProfileFromClaims(claims).ReturnsForAnyArgs(userProfile);

                var accountController = new AccountController(_substituteAccountService, _adb2CClaimsManager, _substituteIoDataServices, _sessionManagerService, _userProfileService);
                AccountsHelper.SetAccountControllerWithOwinContext(accountController, ExpUrl, true);

                // Act
                var actual = accountController.InjectUserIDJsonPacket();

                // Assert
                Assert.Equal(string.Empty, actual);
            }
        }

        [Fact]
        public void InjectUserIDJsonPacket_ReturnsEmptyString_WhenProfileNotFound()
        {
            var siteContext = AccountsHelper.SetFakeSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                AccountsHelper.SetJSSnippetInjectionItems(_db, jsSnippetIn);

                const string policyName = "B2C_1A_SignIn";
                var claims = AccountsHelper.MockPreviousAction(policyName);
                _adb2CClaimsManager.GetPreviousAction(claims).ReturnsForAnyArgs(policyName);

                _adb2CClaimsManager.GetUserProfileFromClaims(claims).ReturnsForAnyArgs((UserProfile)null);

                var accountController = new AccountController(_substituteAccountService, _adb2CClaimsManager, _substituteIoDataServices, _sessionManagerService, _userProfileService);
                AccountsHelper.SetAccountControllerWithOwinContext(accountController, ExpUrl, true);

                // Act
                var actual = accountController.InjectUserIDJsonPacket();

                // Assert
                Assert.Equal(string.Empty, actual);
            }
        }
    }
}