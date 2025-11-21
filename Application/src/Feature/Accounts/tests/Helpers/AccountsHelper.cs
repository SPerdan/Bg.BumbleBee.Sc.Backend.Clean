using BG.Feature.Accounts.Controllers;
using BG.Foundation.ADB2C.Models;
using BG.Foundation.ExternalWebAPI.Models;
using Microsoft.Owin;
using NSubstitute;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.SessionState;

namespace BG.Feature.Accounts.Tests.Helpers
{
    public static class AccountsHelper
    {
        public static ControllerContext SetControllerContext(bool isAuthenticated)
        {
            var fakeControllerContext = Substitute.For<ControllerContext>();
            var fakeRequest = Substitute.For<HttpRequestBase>();
            var context = Substitute.For<HttpContextBase>();

            fakeRequest.IsAuthenticated.ReturnsForAnyArgs(isAuthenticated);
            context.Request.Returns(fakeRequest);

            fakeControllerContext.HttpContext.ReturnsForAnyArgs(context);

            return fakeControllerContext;
        }

        public static void SetFakeHttpContext()
        {
            var httpRequest = new HttpRequest(string.Empty, "http://localhost/", string.Empty)
            {
                Browser = new HttpBrowserCapabilities
                {
                    Capabilities = new Dictionary<string, string> { ["browser"] = "chrome" }
                },
                ContentEncoding = new UTF8Encoding()
            };

            var httpResponse = new HttpResponse(new StringWriter());

            var fakeContext = new HttpContext(httpRequest, httpResponse);
            var sessionContainer =
                new HttpSessionStateContainer("id",
                    new SessionStateItemCollection(),
                    new HttpStaticObjectsCollection(),
                    10,
                    true,
                    HttpCookieMode.AutoDetect,
                    SessionStateMode.InProc,
                    false);
            fakeContext.Items["AspSession"] =
                typeof(HttpSessionState)
                    .GetConstructor(
                        BindingFlags.NonPublic | BindingFlags.Instance,
                        null,
                        CallingConventions.Standard,
                        new[] { typeof(HttpSessionStateContainer) },
                        null)
                    ?.Invoke(new object[] { sessionContainer });

            HttpContext.Current = fakeContext;
        }

        public static FakeSiteContext SetFakeSiteContext()
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary()
            {
                ["rootPath"] = "/sitecore/content/BGTenant/GroupWebsite",
                ["database"] = "master",
                ["name"] = "websiteName"
            });
        }

        public static void SetSearchReferencedItems(ID fieldId, Db _db)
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
                            { FieldIDs.LayoutField, SetLayout(_db) }
                        }
                    }
                }
            };
            _db.Add(dbItem);
        }

        public static void SetJSSnippetInjectionItems(Db _db, string jsSnippet)
        {
            var dbItem = new DbItem("BGTenant", new ID())
            {
                new DbItem("InjectedUserIDJsonPacket", Templates.LoginDataLayerTracking.ID)
                {
                    new DbField("JS", Templates.LoginDataLayerTracking.Fields.JSSnippet)
                    {
                        Value = jsSnippet
                    }
                }
            };
            _db.Add(dbItem);
        }

        public static void SetAccountControllerWithOwinContext(AccountController accountController, string expectedUrl, bool isAuthenticated)
        {
            var owinContext = Substitute.For<IOwinContext>();
            var fakeControllerContext = Substitute.For<ControllerContext>();
            var fakeRequest = Substitute.For<HttpRequestBase>();
            var context = Substitute.For<HttpContextBase>();

            var data = new Dictionary<string, object>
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

            accountController.ControllerContext = new ControllerContext(context, new RouteData(), accountController);
            accountController.Url = Substitute.For<UrlHelper>();
            accountController.Url.Action(Arg.Any<string>(), Arg.Any<string>(), new RouteData()).ReturnsForAnyArgs(expectedUrl);
            accountController.ControllerContext.HttpContext.Items["owin.Environment"] = data;
        }

        public static List<Claim> MockPreviousAction(string policyName)
        {
            return new List<Claim>
            {
                new Claim(Foundation.ADB2C.Constants.Adb2CClaims.PolicyName, policyName)
            };
        }

        public static UserProfile MockUserProfile(string guidId = "")
        {
            var contactId = ID.NewID.ToString();
            var objectId = ID.NewID.ToString();

            if (!string.IsNullOrEmpty(guidId))
            {
                objectId = guidId;
            }

            return new UserProfile()
            {
                ContactId = contactId,
                Email = "a@a.com",
                IsNewUser = false,
                ObjectId = objectId
            };
        }

        public static ContactInformation MockDynamicsProfile(UserProfile userProfile, bool hasProperties = false)
        {
            return new ContactInformation()
            {
                ADB2CID = userProfile.ObjectId,
                Address1 = "test address",
                FirstName = "first name",
                LastName = "last name",
                CurrentUserProfile = userProfile,
                UserProperties = !hasProperties ?
                    new List<UserProperty>() :
                    new List<UserProperty>
                    {
                        new UserProperty
                        {
                            ContractSalesPrice = "250000",
                            DevelopmentId = Guid.NewGuid(),
                            EstBuildCompletionDate = DateTime.Now.AddDays(30),
                            FinancePlotNumber = "123",
                            MarketingPlotNumber = "M: 123",
                            NoOfBedrooms = "3",
                            PurchaseId = Guid.NewGuid(),
                            PurchaseStatus = 614020006,
                            SiteCode = "S007",
                            SquareFeet = 2370
                        }
                    }
            };
        }

        private static string SetLayout(Db _db)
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
