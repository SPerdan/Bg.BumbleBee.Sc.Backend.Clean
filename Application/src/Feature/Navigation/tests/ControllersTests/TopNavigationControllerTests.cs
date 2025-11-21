using BG.Feature.Navigation.Controllers;
using BG.Feature.Navigation.Models;
using BG.Feature.Navigation.Services;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using NSubstitute;
using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;
using Xunit;

namespace BG.Feature.Navigation.Tests.ControllersTests
{
    public class TopNavigationControllerTests : IDisposable
    {
        private readonly Db _db;
        private readonly INavigationService _substituteNavigationService;

        public TopNavigationControllerTests()
        {
            _db = new Db();
            _substituteNavigationService = Substitute.For<INavigationService>();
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
        public void TopNavigation_Default_ResponseNotNull()
        {
            // setup substitutes
            var substituteNavigationService = Substitute.For<INavigationService>();
            substituteNavigationService.GetPrimaryMenu().Returns(new List<TopNavigationElementModel>());

            var topNavigationController = new TopNavigationController(substituteNavigationService);

            // Act
            var result = topNavigationController.TopNavigation();

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void TopNavigationImage_Default_ResponseNotNull()
        {
            // Arrange
            // Create test items
            var dbItem = new DbItem("Test Image Item", ID.NewID);
            _db.Add(dbItem);
            var renderingSourceItem = _db.GetItem(dbItem.ID);

            // setup substitutes
            var topNavigationController = new TopNavigationController(_substituteNavigationService);

            using (RenderingContext.EnterContext(new Rendering() {Item = renderingSourceItem}))
            {
                // Act
                var result = topNavigationController.TopNavigationImage();

                // Assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetBreadcrumbs_Default_ResponseNotNull()
        {
            // Arrange
            var homeId = ID.NewID;
            var page1Id = ID.NewID;
            var dbPageTitleField = new DbField("Page Title", Templates.Breadcrumbs.Fields.MenuTitle)
            {
                Name = "Page Title",
                Value = "Page 1 title"
            };
            var dbItem = new DbItem("Page1", page1Id)
            {
                dbPageTitleField
            };
            var dbHome = new DbItem("Home", homeId)
            {
                dbItem
            };

            _db.Add(dbHome);

            var homeItem = _db.GetItem(dbHome.ID);
            var page1 = _db.GetItem(dbItem.ID);
            var sourceItems = new List<Item> { homeItem, page1 };
            Context.Item = page1;
            var modelList = new List<BreadcrumbsModel>();
            foreach (var item in sourceItems)
            {
                var model = new BreadcrumbsModel
                {
                    Title = item.Name, 
                    Url = item.Url(), 
                    Active = Context.Item.ID.Equals(page1.ID)
                };

                modelList.Add(model);
            }

            // setup substitutes
            _substituteNavigationService.MapBreadcrumbItems().Returns(modelList);

            var topNavigationController = new TopNavigationController(_substituteNavigationService);

            // Act
            var result = topNavigationController.GetBreadcrumbs();

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void TopNavigationIcon_Default_ResponseNotNull()
        {
            var iconItemId = ID.NewID;
            var dbIconField = new DbField("Icon", Templates.TopNavigationIcon.Fields.Icon)
            {
                Value = iconItemId.ToString()
            };
            var dbPageTitleField = new DbField(Templates.TopNavigationIcon.Fields.Title)
            {
                Name = "test",
                Value = "test alt name"
            };
            var dbItem = new DbItem("Item", ID.NewID) { dbIconField, dbPageTitleField };
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            // setup substitutes
            

            var model = new TopNavigationIconModel
            {
                Title = item.Fields[Templates.TopNavigationIcon.Fields.Title].Value,
                IconName = ItemExtensions.GetItemById(dbIconField.ID).Fields[Templates.TopNavigationIcon.Fields.Text]
                    .Value
            };

            _substituteNavigationService.GetIconItem().Returns(model);

            var topNavigationController = new TopNavigationController(_substituteNavigationService);

            // Act
            var result = topNavigationController.TopNavigationIcon();

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void TopNavigationProfileIcon_Default_ReturnsValue()
        {
            var model = new TopNavigationProfileIconModel
            {
                DefaultUrl = "http://myurl.com",
                IconId = ID.NewID.ToString(),
                IconName = "Profile Icon",
                ProfileLabel = "My Profile",
                SecondaryUrl = "http://mysecondurl.com",
                Title = "My Title",
                UserFirstName = "John",
                UserProfileExist = true
            };

            _substituteNavigationService.GetMyHomeIconItem().ReturnsForAnyArgs(model);
            var topNavigationController = new TopNavigationController(_substituteNavigationService);

            // Act
            var result = topNavigationController.TopNavigationProfileIcon();

            // Assert
            Assert.NotNull(result);
        }
    }
}

