using BG.Foundation.Common.Models;
using BG.Foundation.Common.Services;
using BG.Foundation.CookiesManager.Services;
using BG.Foundation.QueryStringsManager.Utils;
using BG.Foundation.SessionManager.Services;
using BG.Project.BGWebsite.Pipelines;
using NSubstitute;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Pipelines.HttpRequest;
using Sitecore.Sites;
using Sitecore.Web;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using Xunit;
using static BG.Foundation.Common.Constants;

namespace BG.Project.BGWebsite.Tests.PipelinesTests
{
    public class PerformOperationsPerRequestTests : IDisposable
    {
        private readonly Db _db;

        private const string LocalUrl = "http://dev.berkeley.local/sitecore/content/Item";
        private const string WebDbName = "web";
        private const string MasterDbName = "master";

        private readonly ID _developmentId = ID.NewID;
        private readonly ID _propertyId = ID.NewID;
        private const string SiteCode = "123abc";
        private const string PlotCode = "myPlotCode123";
        private const string PlotNumber = "12345";
        private const string DevelopmentName = "Grand-Union";

        public PerformOperationsPerRequestTests()
        {
            _db = new Db(WebDbName);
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
        public void PerformOperationsPerRequest_NullContextSite_NoValue()
        {
            var requestArgs = SetHttpRequestArgs(LocalUrl, string.Empty, false);
            var processor = new PerformOperationsPerRequest();

            processor.Process(requestArgs);
            Assert.Null(Context.Site);
        }

        [Fact]
        public void PerformOperationsPerRequest_MasterDatabase_NoValue()
        {
            var requestArgs = SetHttpRequestArgs(LocalUrl, string.Empty, false);

            var fakeSiteContext = SetFakeContext(MasterDbName);
            using (new SiteContextSwitcher(fakeSiteContext))
            {
                var processor = new PerformOperationsPerRequest();

                processor.Process(requestArgs);
                Assert.NotEqual(WebDbName, Context.Database.Name);
            }
        }

        [Fact]
        public void PerformOperationsPerRequest_NullItemPath_NoValue()
        {
            var requestArgs = SetHttpRequestArgs(LocalUrl, string.Empty, false);

            var fakeSiteContext = SetFakeContext(WebDbName);
            using (new SiteContextSwitcher(fakeSiteContext))
            {
                Context.Database = fakeSiteContext.Database;
                var processor = new PerformOperationsPerRequest();

                processor.Process(requestArgs);
                Assert.Null(requestArgs.Url);
            }
        }

        [Fact]
        public void PerformOperationsPerRequest_NullCurrentItem_NoValue()
        {
            const string url = LocalUrl + "/test";
            var requestArgs = SetHttpRequestArgs(url, string.Empty, true);

            var fakeSiteContext = SetFakeContext(WebDbName);
            using (new SiteContextSwitcher(fakeSiteContext))
            {
                var nullCurrentItem = _db.GetItem(requestArgs.Url.ItemPath);
                Context.Database = _db.Database;
                var processor = new PerformOperationsPerRequest();

                processor.Process(requestArgs);
                Assert.Null(nullCurrentItem);
            }
        }

        [Fact]
        public void PerformOperationsPerRequest_IgnoreTrackingUtm_False()
        {
            // Arrange
            const string queryString = "blah=999&tracking=zzz&test=123";
            var trackingQueryModel = new TrackingQueryModel();
            trackingQueryModel.ParameterValues.Add("test", TrackingQueryParameterValues.Any);
            var _sessionManagerService = Substitute.For<ISessionManagerService>();
            _sessionManagerService.GetApplicationValue<TrackingQueryModel>(TrackingQueryParameterValues.ApplicationVariable).Returns(trackingQueryModel);
            var substituteCookiesService = Substitute.For<ICookiesService>();
            var trackingDetailsCookieService = new TrackingDetailsCookieService(_sessionManagerService, substituteCookiesService);

            // Act
            var result = trackingDetailsCookieService.IgnoreTrackingUtm(queryString);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void PerformOperationsPerRequest_SetTrackingDetails_NoValue()
        {
            var dbItem = new DbItem("Item", ID.NewID)
            {
                { FieldIDs.LayoutField, SetLayout(_db) }
            };

            _db.Add(dbItem);

            const string queryString = "test=123";
            var requestArgs = SetHttpRequestArgs(LocalUrl, queryString, true);

            var fakeSiteContext = SetFakeContext(WebDbName);
            using (new SiteContextSwitcher(fakeSiteContext))
            {
                Context.Item = _db.GetItem(dbItem.FullPath);
                Context.Database = _db.Database;

                var processor = new PerformOperationsPerRequest();

                var cookie = new HttpCookie(Foundation.CookiesManager.Constants.CookieSettings.OneTrust.OptanonConsent.Name, "groups=C0001:1,C0003:1,C0002:0,C0004:0,C0005:0");
                requestArgs.HttpContext.Request.Cookies.Add(cookie);

                ITrackingDetailsCookieService trackingDetailsCookieService = Substitute.For<ITrackingDetailsCookieService>();
                trackingDetailsCookieService.IgnoreTrackingUtm(queryString).Returns(true);
                var dependencyResolver = Substitute.For<IDependencyResolver>();
                dependencyResolver.GetService<ITrackingDetailsCookieService>().Returns(trackingDetailsCookieService);
                DependencyResolver.SetResolver(dependencyResolver);

                processor.Process(requestArgs);

                var expectedCookie = requestArgs.HttpContext.Response.Cookies.Get(Foundation.CookiesManager.Constants.CookieSettings.TrackingDetailsCookie.Name);

                Assert.NotNull(expectedCookie);
                Assert.Equal(queryString, expectedCookie.Value);
            }
        }

        [Fact]
        public void PerformOperationsPerRequest_PropertyIsReleasedToInternetAndHasCorrectData_NoValue()
        {
            var dbItem = new DbItem("Item", ID.NewID, Feature.Developments.Templates.Pages.PropertyPage.ID)
            {
                { FieldIDs.LayoutField, SetLayout(_db) }
            };

            _db.Add(dbItem);

            var queryString = SetItemsAndReturnQueryString(false);
            var requestArgs = SetHttpRequestArgs(LocalUrl, queryString, true);

            var fakeSiteContext = SetFakeContext(WebDbName);
            using (new SiteContextSwitcher(fakeSiteContext))
            {
                Context.Database = _db.Database;
                Context.Item = _db.GetItem(dbItem.ID);

                var processor = new PerformOperationsPerRequest();

                processor.Process(requestArgs);

                var propertyItem = _db.GetItem(_propertyId);
                var developmentItem = _db.GetItem(_developmentId);
                Assert.NotNull(developmentItem);
                Assert.Equal(DevelopmentName, developmentItem.Name.Replace(Constants.CharactersSettings.WhitespaceCharacter, Constants.CharactersSettings.DashCharacter).RemoveSpecialCharacters(false));
                Assert.NotNull(propertyItem);
                Assert.Equal(SiteCode, propertyItem.Fields[Feature.Developments.Templates.DynamicsData.Property.Fields.SiteCode].Value);
                Assert.Equal(PlotCode, propertyItem.Fields[Feature.Developments.Templates.DynamicsData.Property.Fields.PlotCode].Value);
                Assert.Equal(PlotNumber, propertyItem.Fields[Feature.Developments.Templates.DynamicsData.Property.Fields.Number].Value);
            }
        }

        [Fact]
        public void PerformOperationsPerRequest_PropertyIsReleasedToInternetAndHasCorrectDataWrongParams_NoValue()
        {
            var dbItem = new DbItem("Item", ID.NewID, Feature.Developments.Templates.Pages.PropertyPage.ID)
            {
                { FieldIDs.LayoutField, SetLayout(_db) }
            };

            _db.Add(dbItem);
            _db.Configuration.Settings["RequestErrors.UseServerSideRedirect"] = "true";

            var queryString = SetItemsAndReturnQueryString(true, "1223-sss");
            var requestArgs = SetHttpRequestArgs(LocalUrl, queryString, true);

            var fakeSiteContext = SetFakeContext(WebDbName);
            using (new SiteContextSwitcher(fakeSiteContext))
            {
                Context.Database = _db.Database;
                Context.Item = _db.GetItem(dbItem.ID);

                var processor = new PerformOperationsPerRequest();

                processor.Process(requestArgs);

                var propertyItem = _db.GetItem(_propertyId);
                var developmentItem = _db.GetItem(_developmentId);
                Assert.NotNull(developmentItem);
                Assert.NotNull(propertyItem);
            }
        }

        [Fact]
        public void PerformOperationsPerRequest_PropertyIsReleasedToInternetAndHasCorrectDataWrongPropertyId_NoValue()
        {
            var dbItem = new DbItem("Item", ID.NewID, Feature.Developments.Templates.Pages.PropertyPage.ID)
            {
                { FieldIDs.LayoutField, SetLayout(_db) }
            };

            _db.Add(dbItem);
            _db.Configuration.Settings["RequestErrors.UseServerSideRedirect"] = "true";

            var queryString = SetItemsAndReturnQueryString(true);
            var requestArgs = SetHttpRequestArgs(LocalUrl, queryString, true);

            var fakeSiteContext = SetFakeContext(WebDbName);
            using (new SiteContextSwitcher(fakeSiteContext))
            {
                Context.Database = _db.Database;
                Context.Item = _db.GetItem(dbItem.ID);

                var processor = new PerformOperationsPerRequest();

                processor.Process(requestArgs);

                var propertyItem = _db.GetItem(_propertyId);
                var developmentItem = _db.GetItem(_developmentId);
                Assert.NotNull(developmentItem);
                Assert.NotNull(propertyItem);
            }
        }

        private static FakeSiteContext SetFakeContext(string databaseName)
        {
            return new FakeSiteContext(new StringDictionary
            {
                ["database"] = databaseName,
                ["name"] = "BKWebsite"
            });
        }

        private static HttpRequestArgs SetHttpRequestArgs(string url, string queryString, bool setUrl)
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

            HttpContext.Current = httpContext;

            var requestArgs = new HttpRequestArgs(new HttpContextWrapper(httpContext), HttpRequestType.End);

            if (!setUrl)
            {
                return requestArgs;
            }

            var property = requestArgs.GetType().GetProperty("Url", BindingFlags.Public | BindingFlags.Instance);
            property?.SetValue(requestArgs, new RequestUrl(httpRequest));

            return requestArgs;
        }

        private static string SetLayout(Db db)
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
            db.Add(layoutItem);

            // mock layout field
            var templateLayout = $@" <r xmlns:xsd=""http://www.w3.org/2001/XMLSchema""><d id=""{deviceId}"" l=""{layoutId}"" /></r>";

            var renderingItemId = new ID();
            var renderingUniqueItemId = new ID();

            var itemDelta = $@" <r xmlns:p=""p"" xmlns:s=""s"" p:p=""1""><d id=""{deviceId}"">
                        <r uid=""{renderingUniqueItemId}"" s:id=""{renderingItemId}"" s:ph=""Main"" /></d></r>";

            var layout = XmlDeltas.ApplyDelta(templateLayout, itemDelta);

            Context.Device = db.GetItem(deviceId);

            return layout;
        }

        private string SetItemsAndReturnQueryString(bool setWrongParams, string wrongPropertyId = "")
        {
            var dbPropertyItem = new DbItem("Property", _propertyId, Feature.Developments.Templates.DynamicsData.Property.ID)
            {
                new DbField("SiteCode", Feature.Developments.Templates.DynamicsData.Property.Fields.SiteCode)
                {
                    Value = SiteCode
                },
                new DbField("PlotCode", Feature.Developments.Templates.DynamicsData.Property.Fields.PlotCode)
                {
                    Value = PlotCode
                },
                new DbField("PlotNumber", Feature.Developments.Templates.DynamicsData.Property.Fields.Number)
                {
                    Value = PlotNumber
                },
                new DbField("ReleaseToInternet", Feature.Developments.Templates.DynamicsData.Property.Fields.ReleaseToInternet)
                {
                    Value = "True"
                }
            };

            var dbDevelopmentItem = new DbItem(DevelopmentName, _developmentId, Feature.Developments.Templates.Pages.DevelopmentPage.ID);

            _db.Add(dbPropertyItem);
            _db.Add(dbDevelopmentItem);

            var queryString = WebsiteQueryStrings.PropertyId.Description() + "=" + (setWrongParams ? wrongPropertyId : _propertyId.ToShortID().ToString()) + "&"
                + WebsiteQueryStrings.DevelopmentId.Description() + "=" + (setWrongParams ? ID.NewID.ToString() : _developmentId.ToShortID().ToString()) + "&"
                + WebsiteQueryStrings.SiteCode.Description() + "=" + SiteCode + "&"
                + WebsiteQueryStrings.PlotCode.Description() + "=" + PlotCode + "&"
                + WebsiteQueryStrings.PlotNumber.Description() + "=" + PlotNumber + "&"
                + WebsiteQueryStrings.DevelopmentName.Description() + "=" + DevelopmentName;

            return queryString;
        }
    }
}
