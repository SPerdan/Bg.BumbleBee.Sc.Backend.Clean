using BG.Foundation.ADB2C.Models;
using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.QueryStringsManager.Utils;
using BG.Foundation.SessionManager.Services;
using BG.Project.BGWebsite.Pipelines;
using NSubstitute;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Pipelines.HttpRequest;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using System.Web.SessionState;
using Xunit;

namespace BG.Project.BGWebsite.Tests.PipelinesTests
{
    public class MhpUserPageAccessUnitTests : IDisposable
    {
        private readonly Db _db;
        private const string WebDbName = "web";
        private const string MasterDbName = "master";
        private const string LocalUrl = "http://dev.berkeley.local/sitecore/content/Item";
        private const string SiteCode = "A123";
        private const string PlotCode = "P0001";
        private static readonly Guid DevelopmentId = Guid.NewGuid();

        public MhpUserPageAccessUnitTests()
        {
            _db = new Db(WebDbName);
            var substituteSessionManagerService = Substitute.For<ISessionManagerService>();

            var dynamicsProfile = MockDynamicsProfile();
            substituteSessionManagerService.GetSessionValue<ContactInformation>(
                    Foundation.ExternalWebAPI.Constants.DynamicsOData.GeneralSetting.UserProfileSessionKey)
                .ReturnsForAnyArgs(dynamicsProfile);

            var dependencyResolver = Substitute.For<IDependencyResolver>();
            dependencyResolver.GetService<ISessionManagerService>().Returns(substituteSessionManagerService);
            DependencyResolver.SetResolver(dependencyResolver);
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
        public void MhpUserPageAccess_NullContextSite_NoValue()
        {
            var httpRequestArgs = SetHttpRequestArgs(LocalUrl, string.Empty);
            var processor = new MhpUserPageAccess();

            processor.Process(httpRequestArgs);

            Assert.Null(Context.Site);
        }

        [Fact]
        public void MhpUserPageAccess_MasterDatabase_NoValue()
        {
            var httpRequestArgs = SetHttpRequestArgs(LocalUrl, string.Empty);

            var fakeSiteContext = SetFakeContext(MasterDbName);
            using (new SiteContextSwitcher(fakeSiteContext))
            {
                var processor = new MhpUserPageAccess();

                processor.Process(httpRequestArgs);

                Assert.NotEqual(WebDbName, Context.Database.Name);
            }
        }

        [Fact]
        public void MhpUserPageAccess_DynamicPage_Returns()
        {
            var queryString = $"sitecode={SiteCode}&plotcode={PlotCode}";
            var dbItem = new DbItem("Upgrades", ID.NewID, Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyDetailsPage);
            _db.Add(dbItem);

            SetMyHomeItem();

            var contextItem = _db.GetItem(dbItem.ID);

            var httpRequestArgs = SetHttpRequestArgs(LocalUrl, queryString);
            var fakeSiteContext = SetFakeContext(MasterDbName);

            using (new SiteContextSwitcher(fakeSiteContext))
            {
                Context.Item = contextItem;
                Context.Database = _db.Database;

                var processor = Substitute.For<MhpUserPageAccess>();

                processor.Process(httpRequestArgs);

                var siteCode = QueryStringsHelper.RequestQueryString(WebsiteQueryStrings.SiteCode.Description());
                var plotCode = QueryStringsHelper.RequestQueryString(WebsiteQueryStrings.PlotCode.Description());

                Assert.Equal(SiteCode, siteCode);
                Assert.Equal(PlotCode, plotCode);
            }
        }

        [Fact]
        public void MhpUserPageAccess_PropertyPage_Returns()
        {
            var dbItem = new DbItem("PropertyItem", ID.NewID, Foundation.BaseTemplates.Templates.MyHomePlusPages
                .MyHomePlusPropertyPage)
            {
                new DbField("Site Code", Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.SiteCode)
                {
                    Value = SiteCode
                },
                new DbField("Plot Code", Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.PlotCode)
                {
                    Value = PlotCode
                }
            };
            _db.Add(dbItem);

            SetMyHomeItem();

            var contextItem = _db.GetItem(dbItem.ID);

            var httpRequestArgs = SetHttpRequestArgs(LocalUrl, string.Empty);
            var fakeSiteContext = SetFakeContext(MasterDbName);

            using (new SiteContextSwitcher(fakeSiteContext))
            {
                Context.Item = contextItem;
                Context.Database = _db.Database;

                var processor = Substitute.For<MhpUserPageAccess>();

                processor.Process(httpRequestArgs);

                var plotCode = QueryStringsHelper.RequestQueryString(WebsiteQueryStrings.PlotCode.Description());

                Assert.Equal(Context.Item, contextItem);
                Assert.Empty(plotCode);
            }
        }

        [Fact]
        public void MhpUserPageAccess_DevelopmentPage_NoDynamicsId_Returns()
        {
            var dbDynamicsId = ID.NewID;
            var dbDynamicsDev = new DbItem("Dynamics Development", dbDynamicsId);
            var dbItem = new DbItem("DevelopmentItem", ID.NewID, Foundation.BaseTemplates.Templates.MyHomePlusPages
                .MyHomePlusDevelopmentPage)
            {
                new DbField("Development", Foundation.BaseTemplates.Templates.MyHomePlusDevelopmentPage.Fields.DynamicsDevelopmentFieldId)
                {
                    Value = dbDynamicsId.ToString()
                }
            };

            _db.Add(dbDynamicsDev);
            _db.Add(dbItem);

            SetMyHomeItem();

            var contextItem = _db.GetItem(dbItem.ID);

            var httpRequestArgs = SetHttpRequestArgs(LocalUrl, string.Empty);
            var fakeSiteContext = SetFakeContext(MasterDbName);

            using (new SiteContextSwitcher(fakeSiteContext))
            {
                Context.Item = contextItem;
                Context.Database = _db.Database;

                var processor = Substitute.For<MhpUserPageAccess>();

                processor.Process(httpRequestArgs);

                var plotCode = QueryStringsHelper.RequestQueryString(WebsiteQueryStrings.PlotCode.Description());

                Assert.Equal(Context.Item, contextItem);
                Assert.Empty(plotCode);
            }
        }

        [Fact]
        public void MhpUserPageAccess_DevelopmentPage_WithDynamicsId_Returns()
        {
            ID.TryParse(DevelopmentId, out var devId);
            var dbDynamicsId = ID.NewID;
            var dbDynamicsDev = new DbItem("Dynamics Development", dbDynamicsId)
            {
                new DbField("Dynamics Development Id", Foundation.BaseTemplates.Templates.DynamicsData.Development.Fields.DevelopmentID)
                {
                    Value = devId.ToShortID().ToString()
                }
            };
            var dbItem = new DbItem("DevelopmentItem", ID.NewID, Foundation.BaseTemplates.Templates.MyHomePlusPages
                .MyHomePlusDevelopmentPage)
            {
                new DbField("Development", Foundation.BaseTemplates.Templates.MyHomePlusDevelopmentPage.Fields.DynamicsDevelopmentFieldId)
                {
                    Value = dbDynamicsId.ToString()
                }
            };
            _db.Add(dbDynamicsDev);
            _db.Add(dbItem);

            SetMyHomeItem();

            var contextItem = _db.GetItem(dbItem.ID);

            var httpRequestArgs = SetHttpRequestArgs(LocalUrl, string.Empty);
            var fakeSiteContext = SetFakeContext(MasterDbName);

            using (new SiteContextSwitcher(fakeSiteContext))
            {
                Context.Item = contextItem;
                Context.Database = _db.Database;

                var processor = Substitute.For<MhpUserPageAccess>();

                processor.Process(httpRequestArgs);

                var plotCode = QueryStringsHelper.RequestQueryString(WebsiteQueryStrings.PlotCode.Description());

                Assert.Equal(Context.Item, contextItem);
                Assert.Empty(plotCode);
            }
        }

        private static HttpRequestArgs SetHttpRequestArgs(string url, string queryString)
        {
            var httpRequest = new HttpRequest(string.Empty, url, queryString)
            {
                Browser = new HttpBrowserCapabilities
                {
                    Capabilities = new Dictionary<string, string> { ["browser"] = "chrome" }
                }
            };
            var httpResponse = new HttpResponse(new StringWriter());
            var httpContext = new HttpContext(httpRequest, httpResponse);

            var sessionContainer =
                new HttpSessionStateContainer("id",
                    new SessionStateItemCollection(),
                    new HttpStaticObjectsCollection(),
                    10,
                    true,
                    HttpCookieMode.AutoDetect,
                    SessionStateMode.InProc,
                    false);
            httpContext.Items["AspSession"] =
                typeof(HttpSessionState)
                    .GetConstructor(
                        BindingFlags.NonPublic | BindingFlags.Instance,
                        null,
                        CallingConventions.Standard,
                        new[] { typeof(HttpSessionStateContainer) },
                        null)
                    ?.Invoke(new object[] { sessionContainer });

            HttpContext.Current = httpContext;

            return new HttpRequestArgs(new HttpContextWrapper(httpContext), HttpRequestType.End);
        }

        private static FakeSiteContext SetFakeContext(string databaseName)
        {
            return new FakeSiteContext(new StringDictionary
            {
                ["database"] = databaseName,
                ["name"] = "BKWebsite",
                ["rootPath"] = "/sitecore/content/Home"
            });
        }

        private static ContactInformation MockDynamicsProfile()
        {
            var objectId = ID.NewID.ToString();

            return new ContactInformation
            {
                ADB2CID = objectId,
                Address1 = "test address",
                FirstName = "first name",
                LastName = "last name",
                CurrentUserProfile = new UserProfile
                {
                    ContactId = ID.NewID.ToString(),
                    Email = "a@a.com",
                    IsNewUser = false,
                    ObjectId = objectId
                },
                UserProperties =
                    new List<UserProperty>
                    {
                        new UserProperty
                        {
                            ContractSalesPrice = "250000",
                            DevelopmentId = DevelopmentId,
                            EstBuildCompletionDate = DateTime.Now.AddDays(30),
                            FinancePlotNumber = PlotCode,
                            MarketingPlotNumber = "M: 123",
                            NoOfBedrooms = "3",
                            PurchaseId = Guid.NewGuid(),
                            PurchaseStatus = 614020006,
                            SiteCode = SiteCode,
                            SquareFeet = 2370
                        }
                    }
            };
        }

        private void SetMyHomeItem()
        {
            var dbMyHomeId = ID.NewID;
            var dbMyHomeItem = new DbItem("MyHome", dbMyHomeId)
            {
                new DbLinkField("linkFieldName", Foundation.BaseTemplates.Templates.MyHomePage.Fields.HelpLink)
                {
                    LinkType = "internal",
                    TargetID = ID.NewID,
                    Text = "test",
                    Title = "test"
                }
            };

            var dbHomeItem = new DbItem("Home", ID.NewID)
            {
                new DbField("MyHome", Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.MyHome)
                {
                    Value = dbMyHomeId.ToString()
                }
            };

            _db.Add(dbMyHomeItem);
            _db.Add(dbHomeItem);
        }
    }
}
