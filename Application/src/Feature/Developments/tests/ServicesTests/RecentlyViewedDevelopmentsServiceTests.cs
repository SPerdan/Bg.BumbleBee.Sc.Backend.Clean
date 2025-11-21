using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Services;
using NSubstitute;
using NSubstitute.ReturnsExtensions;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using Xunit;

namespace BG.Feature.Developments.Tests.ServicesTests
{
    public class RecentlyViewedDevelopmentsServiceTests : IDisposable
    {
        Db _db { get; }

        private readonly IDevelopmentsRepository _developmentsRepository;
        private readonly IDevelopmentsService _developmentsService;
        private readonly IPropertiesSearchService _propertiesSearchService;
        private readonly IPropertiesService _propertiesService;
        private RecentlyViewedDevelopmentsService _recentlyViewedDevelopmentsService;

        public RecentlyViewedDevelopmentsServiceTests()
        {
            _db = new Db();
            _developmentsRepository = Substitute.For<IDevelopmentsRepository>();
            _developmentsService = Substitute.For<IDevelopmentsService>();
            _propertiesSearchService = Substitute.For<IPropertiesSearchService>();
            _propertiesService = Substitute.For<IPropertiesService>();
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
        public void GetRecentlyViewDevelopments_Default_ReturnsValue()
        {
            var currentItemDb = new DbItem("Development", ID.NewID, Templates.Pages.DevelopmentPage.ID);
            var recentlyViewedId = ID.NewID;
            var recentlyViewedItemDb = new DbItem("Development2", recentlyViewedId, Templates.Pages.DevelopmentPage.ID);
            var recentlyViewedDynamicsItemDb = new DbItem("DynamicsDev", ID.NewID, ID.NewID);

            _db.Add(currentItemDb);
            _db.Add(recentlyViewedItemDb);
            _db.Add(recentlyViewedDynamicsItemDb);

            var recentlyViewedItem = _db.GetItem(recentlyViewedId);
            var recentlyViewedDynamicsItem = _db.GetItem(recentlyViewedDynamicsItemDb.ID);
            var currentItem = _db.GetItem(currentItemDb.ID);

            var baseModel = new DevelopmentBaseData();

            _developmentsRepository.GetRecentlyViewedDevelopmentListFromCookie(currentItemDb.ID.ToString()).ReturnsForAnyArgs(new List<ID> { recentlyViewedId });
            _developmentsRepository.GetItem(recentlyViewedId).Returns(recentlyViewedItem);
            _developmentsRepository.GetRecentlyViewedDevelopment(recentlyViewedItem).ReturnsForAnyArgs(baseModel);
            _developmentsService.GetRelatedDynamicsItem(recentlyViewedItem).ReturnsForAnyArgs(recentlyViewedDynamicsItem);
            _propertiesSearchService.SearchProperties(new PropertiesQuery()).ReturnsForAnyArgs(new List<PropertyItem>());
            _propertiesService.GetPropertiesPriceRange(new List<PropertyItem>()).ReturnsForAnyArgs("No Released Prices.");

            var fakeSiteContext = SetFakeContext();
            using (new SiteContextSwitcher(fakeSiteContext))
            {
                Context.Item = currentItem;
                _recentlyViewedDevelopmentsService = new RecentlyViewedDevelopmentsService(_developmentsRepository, _developmentsService, _propertiesSearchService, _propertiesService);

                var result = _recentlyViewedDevelopmentsService.GetRecentlyViewDevelopments();

                var resultList = result.ToList();

                Assert.NotNull(result);
                Assert.NotEmpty(resultList);
                Assert.Single(resultList);
            }
        }

        [Fact]
        public void GetRecentlyViewDevelopments_NoRecentlyViewedItems_ReturnsEmptyList()
        {
            var currentItemDb = new DbItem("Phase", ID.NewID, Templates.Pages.PhasePage.ID);
            _db.Add(currentItemDb);

            var currentItem = _db.GetItem(currentItemDb.ID);

            _developmentsRepository.GetRecentlyViewedDevelopmentListFromCookie(currentItemDb.ID.ToString()).ReturnsNullForAnyArgs();

            var fakeSiteContext = SetFakeContext();
            using (new SiteContextSwitcher(fakeSiteContext))
            {
                Context.Item = currentItem;
                _recentlyViewedDevelopmentsService = new RecentlyViewedDevelopmentsService(_developmentsRepository, _developmentsService, _propertiesSearchService, _propertiesService);

                var result = _recentlyViewedDevelopmentsService.GetRecentlyViewDevelopments();

                Assert.NotNull(result);
                Assert.Empty(result);
            }
        }

        [Fact]
        public void GetRecentlyViewDevelopments_NoRecentlyViewedItemsInDb_ReturnsEmptyList()
        {
            var currentItemDb = new DbItem("Phase", ID.NewID, Templates.Pages.PhasePage.ID);
            _db.Add(currentItemDb);

            var currentItem = _db.GetItem(currentItemDb.ID);

            _developmentsRepository.GetRecentlyViewedDevelopmentListFromCookie(currentItemDb.ID.ToString()).ReturnsForAnyArgs(new List<ID> { ID.NewID });

            var fakeSiteContext = SetFakeContext();
            using (new SiteContextSwitcher(fakeSiteContext))
            {
                Context.Item = currentItem;
                _recentlyViewedDevelopmentsService = new RecentlyViewedDevelopmentsService(_developmentsRepository, _developmentsService, _propertiesSearchService, _propertiesService);

                var result = _recentlyViewedDevelopmentsService.GetRecentlyViewDevelopments();

                Assert.NotNull(result);
                Assert.Empty(result);
            }
        }

        [Fact]
        public void GetRecentlyViewDevelopments_NullDevelopmentModel_ReturnsEmptyList()
        {
            var currentItemDb = new DbItem("Development", ID.NewID, Templates.Pages.DevelopmentPage.ID);
            var recentlyViewedId = ID.NewID;
            var recentlyViewedItemDb = new DbItem("Development2", recentlyViewedId, Templates.Pages.DevelopmentPage.ID);
            var recentlyViewedDynamicsItemDb = new DbItem("DynamicsDev", ID.NewID, ID.NewID);

            _db.Add(currentItemDb);
            _db.Add(recentlyViewedItemDb);
            _db.Add(recentlyViewedDynamicsItemDb);

            var recentlyViewedItem = _db.GetItem(recentlyViewedId);
            var currentItem = _db.GetItem(currentItemDb.ID);

            _developmentsRepository.GetRecentlyViewedDevelopmentListFromCookie(currentItemDb.ID.ToString()).ReturnsForAnyArgs(new List<ID> { recentlyViewedId });
            _developmentsRepository.GetItem(recentlyViewedId).Returns(recentlyViewedItem);
            _developmentsRepository.GetRecentlyViewedDevelopment(recentlyViewedItem).ReturnsNullForAnyArgs();

            var fakeSiteContext = SetFakeContext();
            using (new SiteContextSwitcher(fakeSiteContext))
            {
                Context.Item = currentItem;
                _recentlyViewedDevelopmentsService = new RecentlyViewedDevelopmentsService(_developmentsRepository, _developmentsService, _propertiesSearchService, _propertiesService);

                var result = _recentlyViewedDevelopmentsService.GetRecentlyViewDevelopments();

                Assert.NotNull(result);
                Assert.Empty(result);
            }
        }

        [Fact]
        public void GetRecentlyViewDevelopments_DevIdFromQs_ReturnsEmptyList()
        {
            var currentItemDb = new DbItem("Development", ID.NewID, Templates.Pages.DevelopmentPage.ID);

            _db.Add(currentItemDb);
            var currentItem = _db.GetItem(currentItemDb.ID);

            SetHttpContextWithQueryString();

            _developmentsRepository.GetRecentlyViewedDevelopmentListFromCookie(currentItemDb.ID.ToString()).ReturnsNullForAnyArgs();
            _developmentsRepository.GetItem(string.Empty).ReturnsForAnyArgs(currentItem);

            var fakeSiteContext = SetFakeContext();
            using (new SiteContextSwitcher(fakeSiteContext))
            {
                Context.Item = currentItem;
                _recentlyViewedDevelopmentsService = new RecentlyViewedDevelopmentsService(_developmentsRepository, _developmentsService, _propertiesSearchService, _propertiesService);

                var result = _recentlyViewedDevelopmentsService.GetRecentlyViewDevelopments();

                Assert.NotNull(result);
                Assert.Empty(result);
            }
        }

        private static void SetHttpContextWithQueryString()
        {
            const string queryStringName = "developmentid";
            var developmentId = ID.NewID.ToString();
            var queryString = queryStringName + "=" + developmentId;

            var request = new HttpRequest("", "http://tempuri.org", queryString)
            {
                Browser = new HttpBrowserCapabilities
                {
                    Capabilities = new Dictionary<string, string> { ["browser"] = "chrome" }
                }
            };

            HttpContext.Current = new HttpContext(request, new HttpResponse(new StringWriter()));
        }

        private static FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary
            {
                ["database"] = "master",
                ["name"] = "websiteName"
            });
        }
    }
}
