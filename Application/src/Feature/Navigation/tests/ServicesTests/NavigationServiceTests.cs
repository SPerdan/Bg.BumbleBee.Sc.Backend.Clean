using BG.Feature.Navigation.Models.MhpPropertiesSearch;
using BG.Feature.Navigation.Repositories;
using BG.Feature.Navigation.Services;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.SessionManager.Services;
using BG.Foundation.Utilities.Utils;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Mvc.Presentation;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using Xunit;

namespace BG.Feature.Navigation.Tests.ServicesTests
{
    public class NavigationServiceTests : IDisposable
    {
        private readonly Db _db;
        private readonly ISessionManagerService _sessionManagerService;
        private readonly INavigationRepository _substituteNavigationRepository;
        private readonly IMyHomePlusPropertySearchService _substituteMyHomePlusPropertySearchService;
        private readonly NavigationService _navigationService;

        private FakeSiteContext SiteContext { get; }

        // Will run before each test
        public NavigationServiceTests()
        {
            _db = new Db();
            _sessionManagerService = Substitute.For<ISessionManagerService>();
            _substituteNavigationRepository = Substitute.For<INavigationRepository>();
            _substituteMyHomePlusPropertySearchService = Substitute.For<IMyHomePlusPropertySearchService>();
            _navigationService = new NavigationService(_substituteNavigationRepository, _sessionManagerService,
                _substituteMyHomePlusPropertySearchService);
            _db.Configuration.Settings[Foundation.Utilities.Constants.SettingsItems.MhpUserRole] = "extranet\\MyHomePlus User";

            SiteContext = SetFakeContext();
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
        public void GetPrimaryMenu_Default_ReturnsNotNullFromNavigationSettings()
        {
            // Arrange
            // Create test items
            //mock ip 
            MultilistFieldHelper.RestrictionsBasedIp = new RequestParserTests();

            //db fields
            var dbPageTitleField = new DbField("Page Title", Templates.Breadcrumbs.Fields.MenuTitle)
            {
                Name = "Page Title",
                Value = "Page title"
            };
            var publicField = new DbField("publicField", Templates.PageTemplatesIds.Fields.Public)
            {
                Name = "publicField",
                Value = "1"
            };
            var dbWhiteListRegexField = new DbField("whiteListIpRegex", Templates.PageTemplatesIds.Fields.WhitelistIPRegexRule)
            {
                Name = "whiteListIpRegexField",
                Value = @"^127\.0\.0\.1"
            };
            var dbLinkField = new DbField("Link", Templates.NavigationSettings.Fields.LinkID)
            {
                Value = "www.google.com"
            };
            //Level 3 pages
            var dbGrandChildItem = new DbItem("Test Item Grandchild", ID.NewID, Foundation.BaseTemplates.Templates.BgWebsite.Page.ID)
            {
                dbPageTitleField,publicField
            };
            var dbGrandChildItem2 = new DbItem("Test Item Grandchild", ID.NewID, Foundation.BaseTemplates.Templates.BgWebsite.Page.ID)
            {
                dbPageTitleField,publicField
            };
            //Level 2 pages
            var dbGrandChildItemExternal = new DbItem("Page1", ID.NewID, Templates.PageTemplatesIds.RedirectPageTemplateID)
            {
                dbLinkField,
            };
            var dbChildItem = new DbItem("Test Item Child", ID.NewID, Foundation.BaseTemplates.Templates.BgWebsite.Page.ID)
            {
               dbWhiteListRegexField,
               dbGrandChildItem,dbGrandChildItem2,dbGrandChildItemExternal
            };
            var dbChildItem2 = new DbItem("Test Item Child2", ID.NewID, Foundation.BaseTemplates.Templates.BgWebsite.Page.ID)
            {
                dbPageTitleField,dbWhiteListRegexField
            };
            var dbChildItem3 = new DbItem("Test Item Child3", ID.NewID, Foundation.BaseTemplates.Templates.BgWebsite.Page.ID);

            //cardItem fields
            var dbCardImageField1 = new DbField("CardImage1", Templates.NavigationSettings.Fields.SubmenuCardImage1)
            {
                Type = "ImageField",
                Value = "https://cdn.berkeleygroup.co.uk/showmedia.cfm?iMediaID=3693&sMediaSubType=image1&resolution=1920&dpr=1"
            };

            var dbCardLinkField1 = new DbLinkField("CardLink1", Templates.NavigationSettings.Fields.SubmenuCardLink1)
            {
                Target = "_blank",
                Url = "www.google.com",
                LinkType = "external"

            };
            var dbCardImageField2 = new DbField("CardImage2", Templates.NavigationSettings.Fields.SubmenuCardImage2)
            {
                Type = "ImageField",
                Value = "https://cdn.berkeleygroup.co.uk/showmedia.cfm?iMediaID=3693&sMediaSubType=image1&resolution=1920&dpr=1"
            };

            var dbCardLinkField2 = new DbLinkField("CardLink2", Templates.NavigationSettings.Fields.SubmenuCardLink2)
            {
                Url = "www.google.com",
                LinkType = "external",

            };
            var dbCardImageField3 = new DbField("CardImage3", Templates.NavigationSettings.Fields.SubmenuCardImage3)
            {
                Type = "ImageField",
                Value = "https://cdn.berkeleygroup.co.uk/showmedia.cfm?iMediaID=3693&sMediaSubType=image1&resolution=1920&dpr=1"
            };

            var dbCardLinkField3 = new DbLinkField("CardLink3", Templates.NavigationSettings.Fields.SubmenuCardLink3)
            {
                Target = "_blank",
                Url = "www.google.com",
                LinkType = "external"

            };
            //Level 1 pages
            var dbItem = new DbItem("Test Item", ID.NewID, Foundation.BaseTemplates.Templates.BgWebsite.MainPage.ID)
            {
                dbChildItem,dbChildItem2,
                dbCardImageField1,dbCardLinkField1, dbCardImageField2,dbCardLinkField2, dbCardImageField3,dbCardLinkField3
            };

            var dbItemExternal = new DbItem("Page1", ID.NewID, Templates.PageTemplatesIds.RedirectPageTemplateID)
            {
                dbLinkField
            };
            var dbItem2 = new DbItem("Test Item2", ID.NewID, Foundation.BaseTemplates.Templates.BgWebsite.MainPage.ID)
            {
                dbChildItem3
            };

            _db.Add(dbItem);
            _db.Add(dbItemExternal);
            _db.Add(dbItem2);
            var item = _db.GetItem(dbItem.ID);
            var item2 = _db.GetItem(dbItemExternal.ID);
            var item3 = _db.GetItem(dbItem2.ID);
            Context.Item = item;
            var sourceItems = new List<Item> { item, item2, item3 };

            // setup substitutes

            _substituteNavigationRepository.GetItemsFromNavigationSettings().Returns(sourceItems);

            // Act
            var result = _navigationService.GetPrimaryMenu();

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetPrimaryMenuSpecialTemplates_Default_ReturnsNotNullFromNavigationSettings()
        {
            // Arrange
            // Create test items

            //db Fields
            var dbPageTitleField = new DbField("Page Title", Templates.Breadcrumbs.Fields.MenuTitle)
            {
                Name = "Page Title",
                Value = "Page title"
            };
            var publicField = new DbField("publicField", Templates.PageTemplatesIds.Fields.Public)
            {
                Name = "publicField",
                Value = "1"
            };
            var dbLinkField = new DbField("Link", Templates.NavigationSettings.Fields.LinkID)
            {
                Value = "www.google.com"
            };
            //Level 3 pages
            var dbGrandChildItem = new DbItem("Developments Item grandchild", ID.NewID,
                Foundation.BaseTemplates.Templates.BgWebsite.Page.ID);
            var dbFolder = new DbItem("Folder", ID.NewID, Foundation.BaseTemplates.Templates.Folders.Folder)
            {
                new DbItem("Test", ID.NewID, Templates.PageTemplatesIds.BasePageTemplateID)
            };

            //Level 2 pages
            var dbChildItem = new DbItem("Developments Item Child1", ID.NewID, Templates.PageTemplatesIds.DevelopmentsProjects)
            {
               dbPageTitleField, publicField,
               dbGrandChildItem,
               dbFolder
            };
            var dbChildItem2 = new DbItem("Developments Item Child2", ID.NewID, Templates.PageTemplatesIds.DevelopmentsProjects)
            {
               dbPageTitleField, publicField
            };

            var dbChildItemExternal = new DbItem("Page1", ID.NewID, Templates.PageTemplatesIds.RedirectPageTemplateID)
            {
                dbLinkField
            };

            //Level 1 pages
            var dbItem = new DbItem("Test Item", ID.NewID, Foundation.BaseTemplates.Templates.BgWebsite.MainPage.ID)
            {
                dbChildItem,dbChildItem2,dbChildItemExternal
            };

            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);
            var childItem = _db.GetItem(dbChildItem.ID);
            Context.Item = childItem;
            var sourceItems = new List<Item> { item };

            // setup substitutes
            _substituteNavigationRepository.GetItemsFromNavigationSettings().Returns(sourceItems);

            // Act
            var result = _navigationService.GetPrimaryMenu();

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetPrimaryMenu_Default_ReturnsNullFromNavigationSettings()
        {
            // setup substitutes
            _substituteNavigationRepository.GetItemsFromNavigationSettings().Throws(new Exception());

            // Act
            var result = _navigationService.GetPrimaryMenu();

            // Assert
            Assert.Empty(result);
        }

        [Theory]
        [InlineData(true, true)]
        [InlineData(true, false)]
        [InlineData(false, true)]
        [InlineData(false, false)]
        public void GetPrimaryMenu_ThirdLevelPageActive_ReturnsNotNullFromNavigationSettings(bool isItemUnderFolder, bool addExtraGrandChild)
        {
            // Arrange
            //mock ip 
            MultilistFieldHelper.RestrictionsBasedIp = new RequestParserTests();
            var sourceItems = SetThirdLevelStructure(isItemUnderFolder, addExtraGrandChild);
            const int maxExpectedValueThirdLevel = 1;
            var level3Count = 0;

            // setup substitutes
            _substituteNavigationRepository.GetItemsFromNavigationSettings().Returns(sourceItems);

            // Act
            var result = _navigationService.GetPrimaryMenu();
            foreach (var level1 in result)
            {
                foreach (var level2 in level1.SecondLevelList)
                {
                    level3Count = level2.ThirdLevelList.Count();
                }
            }

            // Assert
            Assert.NotNull(result);
            Assert.Equal(maxExpectedValueThirdLevel, level3Count);
        }

        [Fact]
        public void MapBreadcrumbItems_Default_ReturnsItems()
        {
            var dbItem = new DbItem("Page1", ID.NewID)
                {
                    new DbField("Menu Title", Templates.Breadcrumbs.Fields.MenuTitle)
                    {
                        Value = "Page 1 title"
                    }
                };
            var dbHome = new DbItem("Home", ID.NewID)
                {
                    dbItem
                };

            _db.Add(dbHome);

            var homeItem = _db.GetItem(dbHome.ID);
            var page1 = _db.GetItem(dbItem.ID);

            Context.Item = page1;

            var sourceItems = new List<Item> { homeItem, page1 };
            _substituteNavigationRepository.GetBreadcrumbItems(page1, page1).ReturnsForAnyArgs(sourceItems);

            using (new SiteContextSwitcher(SiteContext))
            {
                // Act
                var result = _navigationService.MapBreadcrumbItems();

                Assert.Equal(result.Count(), sourceItems.Count);
            }
        }

        [Fact]
        public void MapBreadcrumbItems_NoItems_ReturnsEmpty()
        {
            var dbItem = new DbItem("Page1", ID.NewID)
            {
                new DbField("Menu Title", Templates.Breadcrumbs.Fields.MenuTitle)
                {
                    Value = "Page 1 title"
                }
            };
            var dbHome = new DbItem("Home", ID.NewID)
            {
                dbItem
            };

            _db.Add(dbHome);

            var page1 = _db.GetItem(dbItem.ID);

            Context.Item = page1;

            _substituteNavigationRepository.GetBreadcrumbItems(page1, page1).ReturnsForAnyArgs(new List<Item>());

            using (new SiteContextSwitcher(SiteContext))
            {
                // Act
                var result = _navigationService.MapBreadcrumbItems();

                Assert.Empty(result);
            }
        }

        [Fact]
        public void MapBreadcrumbItems_MyHomePlusPropertyDetailsPageNoQueryStrings_ReturnsEmpty()
        {
            var dbPropDetailsPage = new DbItem("PropertyDetailsPage", ID.NewID, Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyDetailsPage)
            {
                new DbField("Menu Title", Templates.Breadcrumbs.Fields.MenuTitle)
                {
                    Value = "Page 1 title"
                }
            };

            _db.Add(dbPropDetailsPage);
            var propDetailsPage = _db.GetItem(dbPropDetailsPage.ID);

            Context.Item = propDetailsPage;

            using (new SiteContextSwitcher(SiteContext))
            {
                // Act
                var result = _navigationService.MapBreadcrumbItems();

                Assert.Empty(result);
            }
        }

        [Fact]
        public void MapBreadcrumbItems_MyHomePlusPropertyDetailsPageWithQueryStrings_NullProperty_ReturnsEmpty()
        {
            var dbPropDetailsPage = new DbItem("PropertyDetailsPage", ID.NewID, Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyDetailsPage)
            {
                new DbField("Menu Title", Templates.Breadcrumbs.Fields.MenuTitle)
                {
                    Value = "Page 1 title"
                }
            };

            _db.Add(dbPropDetailsPage);
            var propDetailsPage = _db.GetItem(dbPropDetailsPage.ID);

            const string queryString = "sitecode=ABC12&plotcode=P0123";
            HttpContext.Current = new HttpContext(
                new HttpRequest("", "http://tempuri.org", queryString),
                new HttpResponse(new StringWriter())
            );

            using (new SiteContextSwitcher(SiteContext))
            {
                Context.Item = propDetailsPage;

                // Act
                var result = _navigationService.MapBreadcrumbItems();

                Assert.Empty(result);
            }
        }

        [Fact]
        public void MapBreadcrumbItems_MyHomePlusPropertyDetailsPageWithQueryStrings_ReturnsItems()
        {
            var dbPropDetailsPage = new DbItem("PropertyDetailsPage", ID.NewID, Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyDetailsPage)
            {
                new DbField("Menu Title", Templates.Breadcrumbs.Fields.MenuTitle)
                {
                    Value = "Page 1 title"
                }
            };

            var dbPropertyItem = new DbItem("Property 1", ID.NewID);
            var dbDevelopments = new DbItem("Developments", ID.NewID);

            _db.Add(dbPropDetailsPage);
            _db.Add(dbPropertyItem);
            _db.Add(dbDevelopments);
            var propDetailsPage = _db.GetItem(dbPropDetailsPage.ID);
            var propertyItem = _db.GetItem(dbPropertyItem.ID);
            var developments = _db.GetItem(dbDevelopments.ID);

            var expectedItems = new List<Item> { developments, propertyItem, propDetailsPage };

            _substituteNavigationRepository.GetMyHomePlusRootItem(propertyItem).ReturnsForAnyArgs(developments);
            _substituteNavigationRepository.GetBreadcrumbItems(developments, propDetailsPage, true)
                .ReturnsForAnyArgs(expectedItems);
            _substituteMyHomePlusPropertySearchService.SearchProperty(new MhpPropertySearchQuery())
                .ReturnsForAnyArgs(propertyItem);

            const string queryString = "sitecode=ABC12&plotcode=P0123";
            HttpContext.Current = new HttpContext(
                new HttpRequest("", "http://tempuri.org", queryString),
                new HttpResponse(new StringWriter())
            );

            using (new SiteContextSwitcher(SiteContext))
            {
                Context.Item = propDetailsPage;

                // Act
                var result = _navigationService.MapBreadcrumbItems().ToList();

                Assert.NotEmpty(result);
                Assert.Equal(expectedItems.Count, result.Count);
            }
        }

        [Fact]
        public void MapBreadcrumbItems_MyHomePlusItem_ReturnsItems()
        {
            var dbDevelopmentPage = new DbItem("Development", ID.NewID, Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentPage)
            {
                new DbField("Menu Title", Templates.Breadcrumbs.Fields.MenuTitle)
                {
                    Value = "Page 1 title"
                }
            };

            var dbDevelopments = new DbItem("Developments", ID.NewID);

            _db.Add(dbDevelopmentPage);
            _db.Add(dbDevelopments);
            var developmentPage = _db.GetItem(dbDevelopmentPage.ID);
            var developments = _db.GetItem(dbDevelopments.ID);

            var expectedItems = new List<Item> { developments, developmentPage };

            _substituteNavigationRepository.GetMyHomePlusRootItem(developmentPage).ReturnsForAnyArgs(developments);
            _substituteNavigationRepository.GetBreadcrumbItems(developments, developmentPage)
                .ReturnsForAnyArgs(expectedItems);

            const string queryString = "sitecode=ABC12&plotcode=P0123";
            HttpContext.Current = new HttpContext(
                new HttpRequest("", "http://tempuri.org", queryString),
                new HttpResponse(new StringWriter())
            );

            using (new SiteContextSwitcher(SiteContext))
            {
                Context.Item = developmentPage;

                // Act
                var result = _navigationService.MapBreadcrumbItems().ToList();

                Assert.NotEmpty(result);
                Assert.Equal(expectedItems.Count, result.Count);
            }
        }

        [Fact]
        public void GetIconItem_Default_ReturnsItem()
        {
            var item = CreateIconItem();
            var renderingSourceItem = _db.GetItem(item.ID);

            // setup substitutes
            using (RenderingContext.EnterContext(new Rendering() { Item = renderingSourceItem }))
            {
                // Act
                var result = _navigationService.GetIconItem();

                // Assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetIconItem_Default_ReturnsNull()
        {
            // Act
            var result = _navigationService.GetIconItem();

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetProfileIconItem_Default_ReturnsItem()
        {
            var item = CreateIconItem();
            var renderingSourceItem = _db.GetItem(item.ID);

            // setup substitutes
            var contactInformation = new ContactInformation { FirstName = "John" };

            _sessionManagerService.GetSessionValue<ContactInformation>(Arg.Any<string>()).Returns(contactInformation);

            // setup substitutes
            using (RenderingContext.EnterContext(new Rendering() { Item = renderingSourceItem }))
            {
                // Act
                var result = _navigationService.GetMyHomeIconItem();

                // Assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetProfileIconItem_ContactInformation_IsNull()
        {
            // Act
            var result = _navigationService.GetMyHomeIconItem();

            // Assert
            Assert.NotNull(result);
            Assert.Null(result.UserFirstName);
        }

        [Fact]
        public void GetProfileIconItem_DataSource_IsNull()
        {
            // Act
            var result = _navigationService.GetMyHomeIconItem();

            // Assert
            Assert.NotNull(result);
            Assert.Null(result.Title);
            Assert.Null(result.IconId);
            Assert.Null(result.IconName);
        }

        private Item CreateIconItem()
        {
            // Arrange
            var dbIconFieldValue = new DbField("IconText", Templates.TopNavigationIcon.Fields.Text)
            {
                Value = "icon-test"
            };

            var dbIconItem = new DbItem("Item", ID.NewID) { dbIconFieldValue };

            _db.Add(dbIconItem);

            var iconItem = _db.GetItem(dbIconItem.ID);

            var dbIconField = new DbField("Icon", Templates.TopNavigationIcon.Fields.Icon)
            {
                Value = iconItem.ID.ToString()
            };

            var dbPageTitleField = new DbField("PageTitle", Templates.TopNavigationIcon.Fields.Title)
            {
                Value = "page title test"
            };

            var dbItem = new DbItem("Item", ID.NewID) { dbIconField, dbPageTitleField };

            _db.Add(dbItem);

            return _db.GetItem(dbItem.ID);
        }

        private static FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary
            {
                ["rootPath"] = "/sitecore/content",
                ["database"] = "master"
            });
        }

        private IEnumerable<Item> SetThirdLevelStructure(bool isUnderFolder, bool addExtraGrandChild)
        {
            var dbGrandChildItem = new DbItem("Grandchild1", ID.NewID, Foundation.BaseTemplates.Templates.BgWebsite.Page.ID)
            {
                new DbField("Page Title", Templates.Breadcrumbs.Fields.MenuTitle)
                {
                    Name = "Page Title",
                    Value = "Grandchild1"
                },
                new DbField("publicField", Templates.PageTemplatesIds.Fields.Public)
                {
                    Name = "publicField",
                    Value = "1"
                }
            };

            var childItem = new DbItem("Test Item Child", ID.NewID, ID.NewID)
            {
                new DbField("whiteListIpRegex", Templates.PageTemplatesIds.Fields.WhitelistIPRegexRule)
                {
                    Name = "whiteListIpRegexField",
                    Value = @"^127\.0\.0\.1"
                },
                isUnderFolder
                    ? new DbItem("YearFolder", ID.NewID, Foundation.BaseTemplates.Templates.Folders.NewsYearFolder)
                    {
                        dbGrandChildItem
                    }
                    : dbGrandChildItem,
            };

            if (addExtraGrandChild)
            {
                childItem.Add(new DbItem("Grandchild2", ID.NewID, Foundation.BumbleBeeScSettings.Templates.PageTemplatesIds.RedirectPageTemplateID));
            }

            var dbItem = new DbItem("Test Item", ID.NewID, Foundation.BaseTemplates.Templates.BgWebsite.MainPage.ID)
            {
                childItem
            };

            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);
            var grandChildItem = _db.GetItem(dbGrandChildItem.ID);
            Context.Item = grandChildItem;
            return new List<Item> { item };
        }
    }

    public class RequestParserTests : IRequestParser
    {
        public string GetIp()
        {
            return "127.0.0.1";
        }
    }
}
