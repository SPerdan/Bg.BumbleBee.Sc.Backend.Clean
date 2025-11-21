using BG.Feature.Navigation.Repositories;
using BG.Feature.Navigation.Tests.Helpers;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Mvc.Presentation;
using Sitecore.Sites;
using System;
using Xunit;

namespace BG.Feature.Navigation.Tests.RepositoriesTests
{
    public class NavigationRepositoryTests : IDisposable
    {
        private readonly Db _db;
        private readonly NavigationRepository _navigationRepository;

        // Will run before each test
        public NavigationRepositoryTests()
        {
            _db = new Db();

            _navigationRepository = new NavigationRepository();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            // clean up code
            _db.Dispose();
        }      

        [Fact]
        public void GetItemsFromNavigationSettings_Default_ReturnsItem()
        {
            // Arrange
            var publicField = new DbField("publicField", Templates.PageTemplatesIds.Fields.Public)
            {
                Name = "publicField",
                Value = "1"
            };

            var dbLinkedItem = new DbItem("test", ID.NewID) { publicField };

            var dbMultiListField = new DbField(Templates.NavigationSettings.ID)
            {
                Value = dbLinkedItem.ID.ToString(),
                Type = "MultilistField"
            };

            var dbDataSourceItem = new DbItem("Home Item", ID.NewID)
            {
                dbMultiListField
            };

            _db.Add(dbLinkedItem);
            _db.Add(dbDataSourceItem);

            var dataSourceItem = _db.GetItem(dbDataSourceItem.ID);
            var siteContext = GetSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
	            //Inject expected item in Context
	            using (RenderingContext.EnterContext(new Rendering() {Item = dataSourceItem, DataSource = dataSourceItem.ID.ToString()}))
	            {
		            // Act
		            var result = _navigationRepository.GetItemsFromNavigationSettings();

		            // Assert
		            Assert.Single(result);
	            }
            }
        }

        [Fact]
        public void GetItemsFromNavigationSettings_Default_ReturnsNull()
        {
            // Act
            // No Rendering initialized, exception occurs in tested method
            var result = _navigationRepository.GetItemsFromNavigationSettings();

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetBreadcrumbItems_Default_ReturnsItems()
        {
            // Arrange
            GetBreadcrumbActiveItem();
            var siteContext = GetSiteContext();
            // Act
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _navigationRepository.GetBreadcrumbItems(Context.Item.Parent, Context.Item);

                //Assert
                Assert.NotNull(result);
                Assert.NotEmpty(result);
            }
        }

        [Fact]
        public void GetBreadcrumbItems_NullRootItem_ReturnsEmpty()
        {
            // Arrange
            GetBreadcrumbActiveItem();
            var siteContext = GetSiteContext();
            // Act
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _navigationRepository.GetBreadcrumbItems(null, Context.Item);

                //Assert
                Assert.Empty(result);
            }
        }

        [Fact]
        public void GetBreadcrumbItems_MyHomePlusPropertyDetailsPage_ReturnsItems()
        {
            // Arrange
            GetBreadcrumbActiveItem(true);
            var siteContext = GetSiteContext();
            // Act
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _navigationRepository.GetBreadcrumbItems(Context.Item.Parent, Context.Item, true);

                //Assert
                Assert.NotNull(result);
                Assert.NotEmpty(result);
            }
        }

        [Fact]
        public void GetSubmenuDataSourceItem_Default_ReturnsItem()
        {
            // Arrange
            var menuItemPath = Constants.SubmenuDevelopmentPaths.CommercialUnitsMenuSettingsPath;
            NavigationHelper.SetSubMenuSettingPath(_db);

            var siteContext = GetSiteContext();
            // Act
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _navigationRepository.GetSubmenuDataSourceItem(menuItemPath);

                //Assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetMyHomePlusRootItem_Default_ReturnsItem()
        {
            var mhpItemId = ID.NewID;
            var dbDevelopmentsItem = new DbItem("Developments", ID.NewID, Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentsPage)
            {
                new DbItem("MHPItem", mhpItemId)
            };
            _db.Add(dbDevelopmentsItem);
            var item = _db.GetItem(mhpItemId);

            var result = _navigationRepository.GetMyHomePlusRootItem(item);

            Assert.NotNull(result);
            Assert.Equal(_db.GetItem(dbDevelopmentsItem.ID), result);
        }

        [Fact] public void GetMyHomePlusRootItem_ThrowsException_ReturnsNull()
        {
            var result = _navigationRepository.GetMyHomePlusRootItem(null);

            Assert.Null(result);
        }

        [Fact]
        public void GetSubmenuDataSourceItem_Default_ReturnsNull()
        {
            var result = _navigationRepository.GetSubmenuDataSourceItem("");

            //Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetDevelopmentPhoneNumber_Default_ReturnsValue()
        {
            // Arrange
            var dataSourceItem = NavigationHelper.SetDevelopmentItem(_db);

            var siteContext = GetSiteContext();
            // Act
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _navigationRepository.GetDevelopmentPhoneNumber(dataSourceItem);

                //Assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetMenuItemsSettingsFromPageRenderings_Default_ReturnsValue()
        {
            // Arrange
            var dbItem = new DbItem("Item", ID.NewID)
            {
                {
                    FieldIDs.LayoutField, NavigationHelper.SetLayout(_db)
                }
            };
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            // Act
            using (RenderingContext.EnterContext(new Rendering { Item = item }))
            {
                var result = _navigationRepository.GetMenuItemsSettingsFromPageRenderings(item);

                //Assert
                Assert.NotNull(result);
            }
        }

        private static FakeSiteContext GetSiteContext()
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary()
            {
                ["database"] = "master",
                ["name"] = "Bg",
                ["rootPath"] = "/sitecore/content/BGTenant/GroupWebsite",
                ["startItem"] = "/Home"
            });
        }

        private void GetBreadcrumbActiveItem(bool isSpecialItem = false)
        {
            var homeId = ID.NewID;
            var page1Id = ID.NewID;
            var dbItem = new DbItem("Page1", page1Id);
            
            var dbHome = new DbItem("Home", homeId)
            {
                dbItem
            };

            var specialItemId = ID.NewID;
            if (isSpecialItem)
            {
                var dbSpecialItem = new DbItem("MyHomePlusPropertyDetailsPage", specialItemId);
                dbHome.Add(dbSpecialItem);
            }
            var dbGroupWebsite = new DbItem("GroupWebsite", ID.NewID) { dbHome };

            var dbBgTenant = new DbItem("BGTenant", ID.NewID) { dbGroupWebsite };


            _db.Add(dbBgTenant);
            var page1Item = _db.GetItem(dbItem.ID);
            Context.Item = isSpecialItem ? _db.GetItem(specialItemId) : page1Item;
        }
    }
}
