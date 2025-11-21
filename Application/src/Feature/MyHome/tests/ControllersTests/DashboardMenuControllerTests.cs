using BG.Feature.MyHome.Controllers;
using BG.Feature.MyHome.Services;
using BG.Foundation.SessionManager.Services;
using Microsoft.Owin;
using NSubstitute;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using Xunit;

namespace BG.Feature.MyHome.Tests.ControllersTests
{
    public class DashboardMenuControllerTests : IDisposable
    {
        private readonly Db _db;

        public DashboardMenuControllerTests()
        {
            _db = new Db();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing && _db != null)
            {
                _db.Dispose();
            }
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void GetDashboard_IsAuthenticated_ResponseNotNull(bool isAuthenticated)
        {
            // Arrange
            var substituteSessionManagerService = Substitute.For<ISessionManagerService>();
            var substituteDashboardMenuService = Substitute.For<IDashboardMenuService>();

            var context = Substitute.For<HttpContextBase>();

            var dashboardMenuController = new DashboardMenuController(substituteSessionManagerService, substituteDashboardMenuService);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                dashboardMenuController.ControllerContext = new ControllerContext(context, new RouteData(), dashboardMenuController);
                dashboardMenuController.User.Identity.IsAuthenticated.ReturnsForAnyArgs(isAuthenticated);

                // Act
                var result = dashboardMenuController.GetDashboardMenu();

                // Assert
                if (!isAuthenticated)
                {
                    Assert.IsType<EmptyResult>(result);
                }

                Assert.NotNull(result);
            }
        }    

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void Logout_Default_ReturnsCallback(bool isAuthenticated)
        {
            // Arrange
            var substituteSessionManagerService = Substitute.For<ISessionManagerService>();
            var substituteDashboardMenuService = Substitute.For<IDashboardMenuService>();
            var dashboardMenuController = new DashboardMenuController(substituteSessionManagerService, substituteDashboardMenuService);

            const string expUrl = "/logout";

            var owinContext = Substitute.For<IOwinContext>();
            var fakeControllerContext = Substitute.For<ControllerContext>();
            var fakeRequest = Substitute.For<HttpRequestBase>();
            var context = Substitute.For<HttpContextBase>();

            var data = new Dictionary<string, object>()
            {
                {"server.LocalIpAddress", "127.0.0.1"},
                {"server.RemoteIpAddress",  "127.0.0.1"},
                {"server.IsLocal", true }
            };

            owinContext.Environment.ReturnsForAnyArgs(data);
            fakeRequest.IsAuthenticated.ReturnsForAnyArgs(isAuthenticated);

            context.Items["owin.Environment"] = data;
            context.GetOwinContext().ReturnsForAnyArgs(owinContext);
            context.Request.Returns(fakeRequest);

            fakeControllerContext.HttpContext.ReturnsForAnyArgs(context);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                SetSearchReferencedItems(Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterSignUp);

                dashboardMenuController.ControllerContext = new ControllerContext(context, new RouteData(), dashboardMenuController);
                dashboardMenuController.Url = Substitute.For<UrlHelper>();
                dashboardMenuController.Url.Action(Arg.Any<string>(), Arg.Any<string>(), new RouteData()).ReturnsForAnyArgs(expUrl);
                dashboardMenuController.ControllerContext.HttpContext.Items["owin.Environment"] = data;

                // Act
                dashboardMenuController.LogOut();

                // Assert
                Assert.NotNull(dashboardMenuController.Url);
            }
        }

        private static FakeSiteContext SetFakeContext()
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary()
            {
                ["rootPath"] = "/sitecore/content/BGTenant/GroupWebsite",
                ["database"] = "master",
                ["name"] = "websiteName"
            });
        }

        private void SetSearchReferencedItems(ID fieldId)
        {
            var referencedId = ID.NewID;

            var dbItem = new DbItem("BGTenant", new ID())
            {
                new DbItem("GroupWebsite", new ID())
                {
                    new DbField("RedirectUrl",fieldId)
                    {
                        Value = referencedId.ToString()
                    },
                    new DbItem("Home",new ID())
                    {
                        new DbItem("TargetPage", referencedId, ID.NewID)
                        {
                            { FieldIDs.LayoutField, SetLayout() }
                        }
                    }
                }
            };
            _db.Add(dbItem);
        }

        private string SetLayout()
        {
            // Arrange
            var deviceId = new ID();
            var layoutId = new ID();

            // set Layout
            var layoutItem = new DbItem("Layout", ItemIDs.LayoutRoot, TemplateIDs.MainSection)
            {
                ParentID = ItemIDs.RootID,
                Children =
                {
                    new DbItem("Devices", ItemIDs.DevicesRoot, TemplateIDs.Node)
                    {
                        new DbItem("Default", deviceId, TemplateIDs.Device)
                        {
                            {DeviceFieldIDs.Default, "1"}
                        }
                    },
                    new DbItem("Layouts", ItemIDs.Layouts, TemplateIDs.Node)
                    {
                        new DbItem("Default", layoutId, TemplateIDs.Layout)
                    }
                }
            };

            // add layout in db
            _db.Add(layoutItem);

            // mock layout field
            var templateLayout = $@" <r xmlns:xsd=""http://www.w3.org/2001/XMLSchema""><d id=""{deviceId}"" l=""{layoutId}"" /></r>";

            var renderingItemId = new ID();
            var renderingUniqueItemId = new ID();

            var itemDelta = $@" <r xmlns:p=""p"" xmlns:s=""s"" p:p=""1""><d id=""{deviceId}"">
                        <r uid=""{renderingUniqueItemId}"" s:id=""{renderingItemId}"" s:ph=""Main"" /></d></r>";

            var layout = XmlDeltas.ApplyDelta(templateLayout, itemDelta);

            Context.Device = _db.GetItem(deviceId);

            return layout;
        }
    }
}
