using BG.Foundation.ADB2C.Models;
using BG.Foundation.Common.Repositories;
using BG.Foundation.Common.Services;
using BG.Foundation.Common.Tests.Helpers;
using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.ExternalWebAPI.Services;
using BG.Foundation.MailNotifications.Models;
using BG.Foundation.SessionManager.Services;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Security.Accounts;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using Xunit;

namespace BG.Foundation.Common.Tests.ServicesTests
{
    public class UserProfileServiceTests : IDisposable
    {
        private readonly IODataServices<ContactInformation> _substituteODataServices;
        private readonly IGenericApiHandlerService _substituteGenericApiHandlerService;
        private readonly ISessionManagerService _substituteSessionManagerService;
        private readonly IUserProfileRepository _substituteUserProfileRepository;
        private readonly ILanguageSwitcherService _langSwitcherService;
        private readonly IAdminPlusPropertyService _substituteAdminPlusPropertyService;
        private readonly Db _db;

        private const string TestApiPath = "testApiPath";
        private const string SignInPolicyName = "B2C_1A_SignIn";
        private const string MhUserRole = @"extranet\MyHome User";
        private const string MhpUserRole = @"extranet\MyHomePlus User";

        private const string PropertyPlotCode = "P002";
        private const string PropertySiteCode = "A123";

        private const string Email = "test@test.com";

        public UserProfileServiceTests()
        {
            _db = new Db();
            _db.Configuration.Settings["Berkeley_SignInPolicyId"] = SignInPolicyName;
            _db.Configuration.Settings["ContactLookupApiPath"] = TestApiPath;
            _db.Configuration.Settings["MhUserRole"] = MhUserRole;
            _db.Configuration.Settings["MhpUserRole"] = MhpUserRole;
            _db.Configuration.Settings["ChineseLanguageIsoCode"] = "zh-CN";

            _substituteODataServices = Substitute.For<IODataServices<ContactInformation>>();
            _substituteGenericApiHandlerService = Substitute.For<IGenericApiHandlerService>();
            _substituteSessionManagerService = Substitute.For<ISessionManagerService>();
            _substituteUserProfileRepository = Substitute.For<IUserProfileRepository>();
            _langSwitcherService = Substitute.For<ILanguageSwitcherService>();
            _substituteAdminPlusPropertyService = Substitute.For<IAdminPlusPropertyService>();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db?.Dispose();
            }
        }

        [Fact]
        public void SetUserProfile_Default_ReturnsValue()
        {
            var mockProfile = SetUserProfile(Email);

            const string subject = "Welcome from the Berkeley Group Portal";
            const string from = "test-sitecore-email@berkeleygroup.co.uk";
            const string bodyRichText = "bodyRichText test";
            const string bodyText = "bodyText test";

            var emailMessage = new EmailMessage
            {
                BodyRichText = bodyRichText,
                BodyText = bodyText,
                Subject = subject
            };
            
            var userProps = GetUserProperties();
            var adminProps = GetAdminPlusProperties();

            var dbStructure = UserProfileHelper.SetDefaultStructure(subject, from, bodyRichText, bodyText);
            _db.Add(dbStructure);

            _substituteGenericApiHandlerService.Post<List<UserProperty>>(TestApiPath, Email).ReturnsForAnyArgs(userProps);
            _substituteAdminPlusPropertyService.GetAdminPlusUserProperties(Email).ReturnsForAnyArgs(adminProps);

            _substituteODataServices.Load(string.Empty).ReturnsForAnyArgs(new ContactInformation());
            _substituteUserProfileRepository.GetWelcomeEmailModelData(mockProfile).ReturnsForAnyArgs(emailMessage);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var userProfileService = new UserProfileService(_substituteODataServices,
                    _substituteGenericApiHandlerService, _substituteSessionManagerService,
                    _substituteUserProfileRepository, _langSwitcherService, _substituteAdminPlusPropertyService);

                var result = userProfileService.SetUserProfile(SignInPolicyName, mockProfile);

                Assert.NotNull(result);
                Assert.Equal(Email, result.CurrentUserProfile.Email);
            }
        }

        [Fact]
        public void SetUserProfile_Default_SetLanguageCookie()
        {
            var mockProfile = SetUserProfile(Email);

            const string subject = "Welcome from the Berkeley Group Portal";
            const string from = "test-sitecore-email@berkeleygroup.co.uk";
            const string bodyRichText = "bodyRichText test";
            const string bodyText = "bodyText test";

            var emailMessage = new EmailMessage
            {
                BodyRichText = bodyRichText,
                BodyText = bodyText,
                Subject = subject
            };

            var userProps = GetUserProperties();
            var adminProps = GetAdminPlusProperties();

            var dbStructure = UserProfileHelper.SetDefaultStructure(subject, from, bodyRichText, bodyText);
            _db.Add(dbStructure);

            _substituteODataServices.Load(string.Empty).ReturnsForAnyArgs(new ContactInformation());
            _substituteUserProfileRepository.GetWelcomeEmailModelData(mockProfile).ReturnsForAnyArgs(emailMessage);

            _substituteGenericApiHandlerService.Post<List<UserProperty>>(TestApiPath, Email).ReturnsForAnyArgs(userProps);
            _substituteAdminPlusPropertyService.GetAdminPlusUserProperties(Email).ReturnsForAnyArgs(adminProps);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var userProfileService = new UserProfileService(_substituteODataServices,
                    _substituteGenericApiHandlerService, _substituteSessionManagerService,
                    _substituteUserProfileRepository, _langSwitcherService, _substituteAdminPlusPropertyService);

                var result = userProfileService.SetUserProfile(SignInPolicyName, mockProfile);

                Assert.NotNull(result);
                _langSwitcherService.Received(1).SetMhpLanguageCookie("zh-CN");
            }
        }

        [Fact]
        public void SetUserProfile_GetWelcomeEmailModelData_ThrowsException()
        {
            var mockProfile = SetUserProfile(Email);

            var userProps = GetUserProperties();
            var adminProps = GetAdminPlusProperties();

            _substituteGenericApiHandlerService.Post<List<UserProperty>>(TestApiPath, Email).ReturnsForAnyArgs(userProps);
            _substituteAdminPlusPropertyService.GetAdminPlusUserProperties(Email).ReturnsForAnyArgs(adminProps);
            _substituteODataServices.Load(string.Empty).ReturnsForAnyArgs(new ContactInformation());
            _substituteUserProfileRepository.GetWelcomeEmailModelData(mockProfile).ThrowsForAnyArgs(new Exception());

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var userProfileService = new UserProfileService(_substituteODataServices,
                    _substituteGenericApiHandlerService, _substituteSessionManagerService,
                    _substituteUserProfileRepository, _langSwitcherService, _substituteAdminPlusPropertyService);

                var result = userProfileService.SetUserProfile(SignInPolicyName, mockProfile);

                Assert.NotNull(result);
                Assert.Equal(Email, result.CurrentUserProfile.Email);
            }
        }

        [Fact]
        public void SetUserProfile_NoProps_ReturnsEmptyProps()
        {
            var mockProfile = SetUserProfile(Email);

            _substituteGenericApiHandlerService.Post<List<UserProperty>>(TestApiPath, Email).ReturnsForAnyArgs(new List<UserProperty>());
            _substituteAdminPlusPropertyService.GetAdminPlusUserProperties(Email).ReturnsForAnyArgs(new List<AdminPlusProperty>());
            _substituteODataServices.Load(string.Empty).ReturnsForAnyArgs(new ContactInformation());
            _substituteUserProfileRepository.GetWelcomeEmailModelData(mockProfile).ThrowsForAnyArgs(new Exception());

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var userProfileService = new UserProfileService(_substituteODataServices,
                    _substituteGenericApiHandlerService, _substituteSessionManagerService,
                    _substituteUserProfileRepository, _langSwitcherService, _substituteAdminPlusPropertyService);

                var result = userProfileService.SetUserProfile(SignInPolicyName, mockProfile);

                Assert.NotNull(result);
                Assert.Equal(Email, result.CurrentUserProfile.Email);
                Assert.Null(result.UserProperties);
            }
        }

        [Fact]
        public void AssignRoleToUser_AssignMhRoleTrue_ReturnsVoid()
        {
            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            using (new UserSwitcher(@"extranet\Test", true))
            {
                Sitecore.Context.User.RuntimeSettings.IsVirtual = true;

                var userProfileService = new UserProfileService(_substituteODataServices,
                    _substituteGenericApiHandlerService, _substituteSessionManagerService,
                    _substituteUserProfileRepository, _langSwitcherService, _substituteAdminPlusPropertyService);

                userProfileService.AssignRoleToUser(true);

                var userRole = Role.FromName(MhUserRole);
                Assert.False(Sitecore.Context.User.Roles.Contains(userRole));
            }
        }

        [Fact]
        public void AssignRoleToUser_AssignMhRoleFalse_ReturnsVoid()
        {
            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            using (new UserSwitcher(@"extranet\Test", true))
            {
                Sitecore.Context.User.RuntimeSettings.IsVirtual = true;

                var userProfileService = new UserProfileService(_substituteODataServices,
                    _substituteGenericApiHandlerService, _substituteSessionManagerService,
                    _substituteUserProfileRepository, _langSwitcherService, _substituteAdminPlusPropertyService);

                userProfileService.AssignRoleToUser(false);

                var userRole = Role.FromName(MhUserRole);
                Assert.True(Sitecore.Context.User.Roles.Contains(userRole));
            }
        }

        private static FakeSiteContext SetFakeContext()
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary
            {
                ["rootPath"] = "/sitecore/content",
                ["database"] = "master",
                ["language"] = "en"
            });
        }

        private static List<UserProperty> GetUserProperties()
        {
            return new List<UserProperty>
            {
                new UserProperty
                {
                    FinancePlotNumber = PropertyPlotCode,
                    SiteCode = PropertySiteCode,
                    DevelopmentId = Guid.NewGuid()
                },
                new UserProperty
                {
                    FinancePlotNumber = "P123",
                    SiteCode = "D1233",
                    DevelopmentId = Guid.NewGuid()
                }
            };
        }

        private static List<AdminPlusProperty> GetAdminPlusProperties()
        {
            return new List<AdminPlusProperty>
            {
                new AdminPlusProperty
                {
                    Action = true,
                    BuyingGuide = false,
                    FillingCabinet = new List<AdminPlusFilingCabinet> {new AdminPlusFilingCabinet { Documents = new List<AdminPlusDocument>() } },
                    LanguageCode = "zh-CN",
                    LivingGuide = true,
                    OptionsAndChoices = true,
                    SiteCode = PropertySiteCode,
                    PlotCode = PropertyPlotCode
                }
            };
        }

        private static UserProfile SetUserProfile(string email)
        {
            return new UserProfile
            {
                ContactId = ID.NewID.ToShortID().ToString(),
                Email = email,
                IsNewUser = true,
                ObjectId = ID.NewID.ToShortID().ToString()
            };
        }
    }
}
