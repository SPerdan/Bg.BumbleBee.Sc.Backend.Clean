using BG.Feature.Navigation.Repositories;
using BG.Feature.Navigation.Services;
using BG.Foundation.Common.Repositories;
using BG.Foundation.Common.Services;
using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.ExternalWebAPI.Services;
using BG.Foundation.SessionManager.Services;
using NSubstitute;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Security.Accounts;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Xunit;
using static BG.Feature.Navigation.Templates;

namespace BG.Feature.Navigation.Tests.ServicesTests
{
    public class DisplayOfBreadcrumbsTests : IDisposable
    {
        private readonly Db _db;
        private readonly NavigationService _navigationService;
        private readonly ISessionManagerService _sessionManagerService;
        private readonly INavigationRepository _substituteNavigationRepository;
        private readonly IMyHomePlusPropertySearchService _substituteMyHomePlusPropertySearchService;
        private readonly IODataServices<ContactInformation> _substituteODataServices;
        private readonly IGenericApiHandlerService _substituteGenericApiHandlerService;
        private readonly ISessionManagerService _substituteSessionManagerService;
        private readonly IUserProfileRepository _substituteUserProfileRepository;
        private readonly ILanguageSwitcherService _langSwitcherService;
        private readonly IAdminPlusPropertyService _substituteAdminPlusPropertyService;

        private const string MhUserRole = @"extranet\MyHome User";
        private const string MhpUserRole = @"extranet\MyHomePlus User";
        private Sitecore.FakeDb.DbItem savedPropertiesItem;
        private const string developmentsTitle = "Developments";
        private const string homeTitle = "Home";

        public DisplayOfBreadcrumbsTests()
        {
            _db = new Db();
            _db.Configuration.Settings["SitePageUrlSettingsItem"] = "/Home";
            _sessionManagerService = Substitute.For<ISessionManagerService>();
            _substituteNavigationRepository = new NavigationRepository();
            _substituteMyHomePlusPropertySearchService = Substitute.For<IMyHomePlusPropertySearchService>();
            _navigationService = new NavigationService(_substituteNavigationRepository, _sessionManagerService,
               _substituteMyHomePlusPropertySearchService);

            _db.Configuration.Settings["MhUserRole"] = MhUserRole;
            _db.Configuration.Settings["MhpUserRole"] = MhpUserRole;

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
            if (!disposing || _db == null)
            {
                return;
            }
            _db.Dispose();
        }

        [Fact]
        public void CheckBreadcrumbsForMhpUser()
        {
            var siteContext = SetFakeContext(String.Empty);
            _db.Add(CreatingSitecoreTreeList());
            using (new SiteContextSwitcher(siteContext))
            {
                var items = GetBreadcrumbs(true);
                Assert.Contains(items, x => x.Title.Equals(developmentsTitle));
            }
        }

        [Fact]
        public void CheckBreadcrumbsForMhUser()
        {
            var siteContext = SetFakeContext("/Home");
            _db.Add(CreatingSitecoreTreeList());
            using (new SiteContextSwitcher(siteContext))
            { 
                var items = GetBreadcrumbs(false);
                Assert.Contains(items, x => x.Title.Equals(homeTitle));
            }
        }

        private IEnumerable<Models.BreadcrumbsModel> GetBreadcrumbs(bool isMhpUser)
        {   
            var savedPropertiesItem = _db.GetItem(this.savedPropertiesItem.ID);
                       
            using (new UserSwitcher(@"extranet\Test", true))
            {
                Sitecore.Context.User.RuntimeSettings.IsVirtual = true;

                var userProfileService = new UserProfileService(_substituteODataServices,
                    _substituteGenericApiHandlerService, _substituteSessionManagerService,
                    _substituteUserProfileRepository, _langSwitcherService, _substituteAdminPlusPropertyService);

                userProfileService.AssignRoleToUser(isMhpUser);
                var userRole = Role.FromName(MhUserRole);

                Context.Item = savedPropertiesItem;
                return _navigationService.MapBreadcrumbItems();
            }
        }

        private DbItem CreatingSitecoreTreeList()
        {
            savedPropertiesItem = new DbItem("SavedProperties", ID.NewID, BG.Foundation.BaseTemplates.Templates.MyHomePages.SavedPropertiesPage);

            var developmentsId = ID.NewID;
            var myHomeTemplateId = new ID("{F6331ACA-C068-4FCE-8C9B-A69DE3229D65}");
            var dbItem = new DbItem("BGTenant", new ID())
            {
                new DbItem("GroupWebsite", new ID())
                {
                    new DbItem(homeTitle, new ID())
                    {
                        new DbField("MhpRedirectAfterSignIn", Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.MhpRedirectAfterSignIn)
                        {
                            Value = developmentsId.ToString()
                        },
                        new DbItem("my-home", new ID(), myHomeTemplateId)
                        {    
                            savedPropertiesItem,
                            new DbItem(developmentsTitle, developmentsId)
                        },
                    }
                }
            };

            return dbItem;
        }

        private static FakeSiteContext SetFakeContext(string rootPath)
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary
            {
                ["rootPath"] = "/sitecore/content/BGTenant/GroupWebsite" + rootPath,
                ["database"] = "master",
                ["language"] = "en",
                ["dictionaryPath"] = "/sitecore/content/BGTenant/GroupWebsite/Home/Data/Dictionary"
            });
        }
    }
}
