using BG.Feature.Developments.Models.DevelopmentsSearch;
using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Services;
using BG.Feature.Developments.Tests.Helpers;
using BG.Foundation.Dictionary.Helpers;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Mvc.Presentation;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.SessionState;
using Xunit;

namespace BG.Feature.Developments.Tests.ServicesTests
{
    public class PreloadDevelopmentsServiceTests : IDisposable
    {
        private Db _db { get; }
        private DbItem DbContextItem { get; }
        private FakeSiteContext SiteContext { get; }

        private readonly IDevelopmentsSearchService _developmentsSearchService;
        private readonly ICommercialUnitsSearchService _commercialUnitsSearchService;
        private readonly IDevelopmentsService _developmentsService;
        private readonly IDevelopmentsRepository _developmentsRepository;
        private readonly IDictionaryExtensions _substituteDictionary;

        public PreloadDevelopmentsServiceTests()
        {
            _db = new Db();
            DbContextItem = GetContextItem();
            Context.Item = _db.GetItem(DbContextItem.ID);

            SiteContext = SetFakeContext();
            _db.Configuration.Settings["DevelopmentsRootPath"] = "/Home/Developments";

            _developmentsSearchService = Substitute.For<IDevelopmentsSearchService>();
            _commercialUnitsSearchService = Substitute.For<ICommercialUnitsSearchService>();
            _developmentsService = Substitute.For<IDevelopmentsService>();
            _developmentsRepository = Substitute.For<IDevelopmentsRepository>();
            _substituteDictionary = Substitute.For<IDictionaryExtensions>();

            SetFakeHttpContext();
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

        [Fact]
        public void PreloadDevelopments_Commercial_ReturnsResult()
        {
            // Arrange
            var commercialUnitListingsPage = DevelopmentsHelper.CreateCommercialUnitListingsPage();
            _db.Add(commercialUnitListingsPage);

            DevelopmentsHelper.GetHTMLTemplates(Constants.DevelopmentsListStatus.Commercial, _db);

            var renderingItem = _db.GetItem(commercialUnitListingsPage.ID);

            var preloadCOunt = 2;

            // Act
            var siteContext = DevelopmentsHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                using (RenderingContext.EnterContext(new Rendering() { Item = renderingItem }))
                {
                    _commercialUnitsSearchService.SearchCommercialUnits(Arg.Any<CommercialUnitsQuery>()).Returns(DevelopmentsHelper.SetCommercialUnitsResultData());
                    _developmentsService.GetCommercialUnitById(Arg.Any<string>()).ReturnsForAnyArgs(DevelopmentsHelper.CommercialDataModel());

                    var preloadDevelopmentsService = new PreloadDevelopmentsService(_developmentsSearchService, _developmentsService, _commercialUnitsSearchService, _developmentsRepository, _substituteDictionary);

                    var actual = preloadDevelopmentsService.GetPreloadCommercialDevelopments(preloadCOunt);
                    var expected = DevelopmentsHelper.CommercialBlockHTMLResultContent();

                    actual = DevelopmentsHelper.FlattenHTMLContent(actual);
                    expected = DevelopmentsHelper.FlattenHTMLContent(expected);

                    // Assert
                    Assert.Equal(expected, actual);
                }
            }
        }

        [Fact]
        public void PreloadDevelopments_Commercial_Errors()
        {
            // Arrange
            var commercialUnitListingsPage = DevelopmentsHelper.CreateCommercialUnitListingsPage();
            _db.Add(commercialUnitListingsPage);

            DevelopmentsHelper.GetHTMLTemplates("commercial", _db);

            var renderingItem = _db.GetItem(commercialUnitListingsPage.ID);

            var preloadCount = 2;

            // Act
            var siteContext = DevelopmentsHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                using (RenderingContext.EnterContext(new Rendering() { Item = renderingItem }))
                {
                    _commercialUnitsSearchService.SearchCommercialUnits(Arg.Any<CommercialUnitsQuery>()).Throws(new Exception());
                    _developmentsService.GetCommercialUnitById(Arg.Any<string>()).ReturnsForAnyArgs(DevelopmentsHelper.CommercialDataModel());

                    var preloadDevelopmentsService = new PreloadDevelopmentsService(_developmentsSearchService, _developmentsService, _commercialUnitsSearchService, _developmentsRepository, _substituteDictionary);

                    var actual = preloadDevelopmentsService.GetPreloadCommercialDevelopments(preloadCount);
                    var expected = string.Empty;

                    // Assert
                    Assert.Equal(expected, actual);
                }
            }
        }

        [Fact]
        public void PreloadDevelopments_Completed_ReturnsResult()
        {
            // Arrange
            var completedListingsPage = DevelopmentsHelper.CreateCompletedListingsPage();
            _db.Add(completedListingsPage);

            DevelopmentsHelper.GetHTMLTemplates(Constants.DevelopmentsListStatus.Completed, _db);
            DevelopmentsHelper.SetDevelopmentStatuses(_db);

            var renderingItem = _db.GetItem(completedListingsPage.ID);

            var preloadCount = 2;

            // Act
            var siteContext = DevelopmentsHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                using (RenderingContext.EnterContext(new Rendering() { Item = renderingItem }))
                {
                    _developmentsSearchService.SearchDevelopments(Arg.Any<DevelopmentsQuery>()).Returns(DevelopmentsHelper.SetDevelopmentsResultData(Constants.DevelopmentsListStatus.Completed));
                    _developmentsRepository.SearchDevelopmentStatusById(Arg.Any<string>()).Returns(Constants.DevelopmentsListStatus.Completed);
                    _developmentsService
                            .GetDevelopmentById(Arg.Any<string>(), Constants.DevelopmentsListStatus.Completed, Constants.DevelopmentsListStatus.Completed)
                            .Returns(DevelopmentsHelper.DevelopmentDataModel(Constants.DevelopmentsListStatus.Completed));

                    var preloadDevelopmentsService = new PreloadDevelopmentsService(_developmentsSearchService, _developmentsService, _commercialUnitsSearchService, _developmentsRepository, _substituteDictionary);

                    var actual = preloadDevelopmentsService.GetPreloadDevelopmentsFiltered(preloadCount, Constants.DevelopmentsListStatus.Completed);
                    var expected = DevelopmentsHelper.CompletedDevelopmentBlockHTMLResultContent();

                    actual = DevelopmentsHelper.FlattenHTMLContent(actual);
                    expected = DevelopmentsHelper.FlattenHTMLContent(expected);

                    // Assert
                    Assert.Equal(expected, actual);
                }
            }
        }

        [Fact]
        public void PreloadDevelopments_Completed_Errors()
        {
            // Arrange
            var completedListingsPage = DevelopmentsHelper.CreateCompletedListingsPage();
            _db.Add(completedListingsPage);

            DevelopmentsHelper.GetHTMLTemplates(Constants.DevelopmentsListStatus.Completed, _db);
            DevelopmentsHelper.SetDevelopmentStatuses(_db);

            var renderingItem = _db.GetItem(completedListingsPage.ID);

            var preloadCount = 2;

            // Act
            var siteContext = DevelopmentsHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                using (RenderingContext.EnterContext(new Rendering() { Item = renderingItem }))
                {
                    _developmentsSearchService.SearchDevelopments(Arg.Any<DevelopmentsQuery>()).Throws(new Exception());
                    _developmentsRepository.SearchDevelopmentStatusById(Arg.Any<string>()).Returns(Constants.DevelopmentsListStatus.Completed);
                    _developmentsService
                            .GetDevelopmentById(Arg.Any<string>(), Constants.DevelopmentsListStatus.Completed, Constants.DevelopmentsListStatus.Completed)
                            .Returns(DevelopmentsHelper.DevelopmentDataModel(Constants.DevelopmentsListStatus.Completed));

                    var preloadDevelopmentsService = new PreloadDevelopmentsService(_developmentsSearchService, _developmentsService, _commercialUnitsSearchService, _developmentsRepository, _substituteDictionary);

                    var actual = preloadDevelopmentsService.GetPreloadDevelopmentsFiltered(preloadCount, Constants.DevelopmentsListStatus.Completed);
                    var expected = string.Empty;

                    // Assert
                    Assert.Equal(expected, actual);
                }
            }
        }

        [Fact]
        public void PreloadDevelopments_Forthcoming_ReturnsResult()
        {
            // Arrange
            var forthcomingListingsPage = DevelopmentsHelper.CreateForthcomingListingsPage();
            _db.Add(forthcomingListingsPage);

            DevelopmentsHelper.SetDictionaryStructure(_db);
            DevelopmentsHelper.GetHTMLTemplates(Constants.DevelopmentsListStatus.Default, _db);
            DevelopmentsHelper.SetDevelopmentStatuses(_db);

            var renderingItem = _db.GetItem(forthcomingListingsPage.ID);

            var preloadCount = 2;

            // Act
            var siteContext = DevelopmentsHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                using (RenderingContext.EnterContext(new Rendering() { Item = renderingItem }))
                {
                    _developmentsSearchService.SearchDevelopments(Arg.Any<DevelopmentsQuery>()).Returns(DevelopmentsHelper.SetDevelopmentsResultData(Constants.DevelopmentsListStatus.Forthcoming));
                    _developmentsRepository.SearchDevelopmentStatusById(Arg.Any<string>()).Returns(Constants.DevelopmentsListStatus.Forthcoming);
                    _developmentsService
                            .GetDevelopmentById(Arg.Any<string>(), Constants.DevelopmentsListStatus.Forthcoming, Constants.DevelopmentsListStatus.Forthcoming)
                            .Returns(DevelopmentsHelper.DevelopmentDataModel(Constants.DevelopmentsListStatus.Forthcoming));

                    var preloadDevelopmentsService = new PreloadDevelopmentsService(_developmentsSearchService, _developmentsService, _commercialUnitsSearchService, _developmentsRepository, _substituteDictionary);

                    var actual = preloadDevelopmentsService.GetPreloadDevelopmentsFiltered(preloadCount, Constants.DevelopmentsListStatus.Forthcoming);
                    var expected = DevelopmentsHelper.ForthcomingDevelopmentBlockHTMLResultContent();

                    actual = DevelopmentsHelper.FlattenHTMLContent(actual);
                    expected = DevelopmentsHelper.FlattenHTMLContent(expected);

                    // Assert
                    Assert.Equal(expected, actual);
                }
            }
        }

        [Fact]
        public void PreloadDevelopments_Forthcoming_Errors()
        {
            // Arrange
            var forthcomingListingsPage = DevelopmentsHelper.CreateForthcomingListingsPage();
            _db.Add(forthcomingListingsPage);

            DevelopmentsHelper.SetDictionaryStructure(_db);
            DevelopmentsHelper.GetHTMLTemplates(Constants.DevelopmentsListStatus.Default, _db);
            DevelopmentsHelper.SetDevelopmentStatuses(_db);

            var renderingItem = _db.GetItem(forthcomingListingsPage.ID);

            var preloadCount = 2;

            // Act
            var siteContext = DevelopmentsHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                using (RenderingContext.EnterContext(new Rendering() { Item = renderingItem }))
                {
                    _developmentsSearchService.SearchDevelopments(Arg.Any<DevelopmentsQuery>()).Throws(new Exception());
                    _developmentsRepository.SearchDevelopmentStatusById(Arg.Any<string>()).Returns(Constants.DevelopmentsListStatus.Forthcoming);
                    _developmentsService
                            .GetDevelopmentById(Arg.Any<string>(), Constants.DevelopmentsListStatus.Forthcoming, Constants.DevelopmentsListStatus.Forthcoming)
                            .Returns(DevelopmentsHelper.DevelopmentDataModel(Constants.DevelopmentsListStatus.Forthcoming));

                    var preloadDevelopmentsService = new PreloadDevelopmentsService(_developmentsSearchService, _developmentsService, _commercialUnitsSearchService, _developmentsRepository, _substituteDictionary);

                    var actual = preloadDevelopmentsService.GetPreloadDevelopmentsFiltered(preloadCount, Constants.DevelopmentsListStatus.Forthcoming);
                    var expected = string.Empty;

                    // Assert
                    Assert.Equal(expected, actual);
                }
            }
        }

        [Fact]
        public void PreloadDevelopments_ReadyToMove_ReturnsResult()
        {
            // Arrange
            var readyToMoveListingsPage = DevelopmentsHelper.CreateReadyToMoveListingsPage();
            _db.Add(readyToMoveListingsPage);

            DevelopmentsHelper.SetDictionaryStructure(_db);
            DevelopmentsHelper.GetHTMLTemplates(Constants.DevelopmentsListStatus.Default, _db);
            DevelopmentsHelper.SetDevelopmentStatuses(_db);

            var renderingItem = _db.GetItem(readyToMoveListingsPage.ID);

            var preloadCount = 2;

            // Act
            var siteContext = DevelopmentsHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                using (RenderingContext.EnterContext(new Rendering() { Item = renderingItem }))
                {
                    _developmentsSearchService.SearchDevelopments(Arg.Any<DevelopmentsQuery>()).Returns(DevelopmentsHelper.SetDevelopmentsResultData(Constants.DevelopmentsListStatus.ReadyToMove));
                    _developmentsRepository.SearchDevelopmentStatusById(Arg.Any<string>()).Returns(Constants.DevelopmentsListStatus.ReadyToMove);
                    _developmentsService
                            .GetDevelopmentById(Arg.Any<string>(), Constants.DevelopmentsListStatus.ReadyToMove, Constants.DevelopmentsListStatus.ReadyToMove)
                            .Returns(DevelopmentsHelper.DevelopmentDataModel(Constants.DevelopmentsListStatus.ReadyToMove));

                    var preloadDevelopmentsService = new PreloadDevelopmentsService(_developmentsSearchService, _developmentsService, _commercialUnitsSearchService, _developmentsRepository, _substituteDictionary);

                    var actual = preloadDevelopmentsService.GetPreloadDevelopmentsFiltered(preloadCount, Constants.DevelopmentsListStatus.ReadyToMove);
                    var expected = DevelopmentsHelper.ReadyToMoveDevelopmentBlockHTMLResultContent();

                    actual = DevelopmentsHelper.FlattenHTMLContent(actual);
                    expected = DevelopmentsHelper.FlattenHTMLContent(expected);

                    // Assert
                    Assert.Equal(expected, actual);
                }
            }
        }

        [Fact]
        public void PreloadDevelopments_ReadyToMove_Errors()
        {
            // Arrange
            var readyToMoveListingsPage = DevelopmentsHelper.CreateReadyToMoveListingsPage();
            _db.Add(readyToMoveListingsPage);

            DevelopmentsHelper.SetDictionaryStructure(_db);
            DevelopmentsHelper.GetHTMLTemplates(Constants.DevelopmentsListStatus.Default, _db);
            DevelopmentsHelper.SetDevelopmentStatuses(_db);

            var renderingItem = _db.GetItem(readyToMoveListingsPage.ID);

            var preloadCount = 2;

            // Act
            var siteContext = DevelopmentsHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                using (RenderingContext.EnterContext(new Rendering() { Item = renderingItem }))
                {
                    _developmentsSearchService.SearchDevelopments(Arg.Any<DevelopmentsQuery>()).Throws(new Exception());
                    _developmentsRepository.SearchDevelopmentStatusById(Arg.Any<string>()).Returns(Constants.DevelopmentsListStatus.ReadyToMove);
                    _developmentsService
                            .GetDevelopmentById(Arg.Any<string>(), Constants.DevelopmentsListStatus.ReadyToMove, Constants.DevelopmentsListStatus.ReadyToMove)
                            .Returns(DevelopmentsHelper.DevelopmentDataModel(Constants.DevelopmentsListStatus.ReadyToMove));

                    var preloadDevelopmentsService = new PreloadDevelopmentsService(_developmentsSearchService, _developmentsService, _commercialUnitsSearchService, _developmentsRepository, _substituteDictionary);

                    var actual = preloadDevelopmentsService.GetPreloadDevelopmentsFiltered(preloadCount, Constants.DevelopmentsListStatus.ReadyToMove);
                    var expected = string.Empty;

                    // Assert
                    Assert.Equal(expected, actual);
                }
            }
        }

        [Fact]
        public void PreloadDevelopments_CityPage_ReturnsResult()
        {
            // Arrange
            var cityListingsPage = DevelopmentsHelper.CreateCityListingsPage();
            _db.Add(cityListingsPage);

            DevelopmentsHelper.SetDictionaryStructure(_db);
            DevelopmentsHelper.GetHTMLTemplates(Constants.DevelopmentsListStatus.Default, _db);
            DevelopmentsHelper.SetDevelopmentStatuses(_db);

            var renderingItem = _db.GetItem(cityListingsPage.ID);

            var preloadCount = 2;
            var cityPageName = "city-place-name";

            // Act
            var siteContext = DevelopmentsHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                using (RenderingContext.EnterContext(new Rendering() { Item = renderingItem }))
                {
                    _developmentsSearchService.SearchDevelopments(Arg.Any<DevelopmentsQuery>()).Returns(DevelopmentsHelper.SetDevelopmentsResultData(Constants.DevelopmentsListStatus.Available));
                    _developmentsRepository.SearchDevelopmentStatusById(Arg.Any<string>()).Returns(Constants.DevelopmentsListStatus.Available);
                    _developmentsService
                            .GetDevelopmentById(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>())
                            .Returns(DevelopmentsHelper.DevelopmentDataModel(Constants.DevelopmentsListStatus.Available));

                    var preloadDevelopmentsService = new PreloadDevelopmentsService(_developmentsSearchService, _developmentsService, _commercialUnitsSearchService, _developmentsRepository, _substituteDictionary);

                    var actual = preloadDevelopmentsService.GetPreloadCityDevelopments(preloadCount, cityPageName);
                    var expected = DevelopmentsHelper.CityPageDevelopmentBlockHTMLResultContent();

                    actual = DevelopmentsHelper.FlattenHTMLContent(actual);
                    expected = DevelopmentsHelper.FlattenHTMLContent(expected);

                    // Assert
                    Assert.Equal(expected, actual);
                }
            }
        }

        [Fact]
        public void PreloadDevelopments_CityPage_Errors()
        {
            // Arrange
            var cityListingsPage = DevelopmentsHelper.CreateCityListingsPage();
            _db.Add(cityListingsPage);

            DevelopmentsHelper.SetDictionaryStructure(_db);
            DevelopmentsHelper.GetHTMLTemplates(Constants.DevelopmentsListStatus.Default, _db);
            DevelopmentsHelper.SetDevelopmentStatuses(_db);

            var renderingItem = _db.GetItem(cityListingsPage.ID);

            var preloadCount = 2;
            var cityPageName = "city-place-name";

            // Act
            var siteContext = DevelopmentsHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                using (RenderingContext.EnterContext(new Rendering() { Item = renderingItem }))
                {
                    _developmentsSearchService.SearchDevelopments(Arg.Any<DevelopmentsQuery>()).Throws(new Exception());
                    _developmentsRepository.SearchDevelopmentStatusById(Arg.Any<string>()).Returns(Constants.DevelopmentsListStatus.Available);
                    _developmentsService
                            .GetDevelopmentById(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>())
                            .Returns(DevelopmentsHelper.DevelopmentDataModel(Constants.DevelopmentsListStatus.Available));

                    var preloadDevelopmentsService = new PreloadDevelopmentsService(_developmentsSearchService, _developmentsService, _commercialUnitsSearchService, _developmentsRepository, _substituteDictionary);

                    var actual = preloadDevelopmentsService.GetPreloadCityDevelopments(preloadCount, cityPageName);
                    var expected = string.Empty;

                    // Assert
                    Assert.Equal(expected, actual);
                }
            }
        }

        [Fact]
        public void PreloadDevelopments_CountyPage_ReturnsResult()
        {
            // Arrange
            var countyListingsPage = DevelopmentsHelper.CreateCountyListingsPage();
            _db.Add(countyListingsPage);

            DevelopmentsHelper.SetDictionaryStructure(_db);
            DevelopmentsHelper.GetHTMLTemplates(Constants.DevelopmentsListStatus.Default, _db);
            DevelopmentsHelper.SetDevelopmentStatuses(_db);

            var renderingItem = _db.GetItem(countyListingsPage.ID);

            var preloadCount = 2;
            var countyPageName = "county-place-name";

            // Act
            var siteContext = DevelopmentsHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                using (RenderingContext.EnterContext(new Rendering() { Item = renderingItem }))
                {
                    _developmentsSearchService.SearchDevelopments(Arg.Any<DevelopmentsQuery>()).Returns(DevelopmentsHelper.SetDevelopmentsResultData(Constants.DevelopmentsListStatus.Available));
                    _developmentsRepository.SearchDevelopmentStatusById(Arg.Any<string>()).Returns(Constants.DevelopmentsListStatus.Available);
                    _developmentsRepository.GetCitySectionTitleHref(Arg.Any<IEnumerable<string>>()).Returns("/developments/county/town");
                    _developmentsService
                            .GetDevelopmentById(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>())
                            .Returns(DevelopmentsHelper.DevelopmentDataModel(Constants.DevelopmentsListStatus.Available));

                    var preloadDevelopmentsService = new PreloadDevelopmentsService(_developmentsSearchService, _developmentsService, _commercialUnitsSearchService, _developmentsRepository, _substituteDictionary);

                    var actual = preloadDevelopmentsService.GetPreloadCountyDevelopments(preloadCount, countyPageName);
                    var expected = DevelopmentsHelper.CountyPageDevelopmentBlockHTMLResultContent();

                    actual = DevelopmentsHelper.FlattenHTMLContent(actual);
                    expected = DevelopmentsHelper.FlattenHTMLContent(expected);

                    // Assert
                    Assert.Equal(expected, actual);
                }
            }
        }

        [Fact]
        public void PreloadDevelopments_CountyPage_Errors()
        {
            // Arrange
            var countyListingsPage = DevelopmentsHelper.CreateCountyListingsPage();
            _db.Add(countyListingsPage);

            DevelopmentsHelper.SetDictionaryStructure(_db);
            DevelopmentsHelper.GetHTMLTemplates(Constants.DevelopmentsListStatus.Default, _db);
            DevelopmentsHelper.SetDevelopmentStatuses(_db);

            var renderingItem = _db.GetItem(countyListingsPage.ID);

            var preloadCount = 2;
            var countyPageName = "county-place-name";

            // Act
            var siteContext = DevelopmentsHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                using (RenderingContext.EnterContext(new Rendering() { Item = renderingItem }))
                {
                    _developmentsSearchService.SearchDevelopments(Arg.Any<DevelopmentsQuery>()).Throws(new Exception());
                    _developmentsRepository.SearchDevelopmentStatusById(Arg.Any<string>()).Returns(Constants.DevelopmentsListStatus.Available);
                    _developmentsService
                            .GetDevelopmentById(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>())
                            .Returns(DevelopmentsHelper.DevelopmentDataModel(Constants.DevelopmentsListStatus.Available));

                    var preloadDevelopmentsService = new PreloadDevelopmentsService(_developmentsSearchService, _developmentsService, _commercialUnitsSearchService, _developmentsRepository, _substituteDictionary);

                    var actual = preloadDevelopmentsService.GetPreloadCountyDevelopments(preloadCount, countyPageName);
                    var expected = string.Empty;

                    // Assert
                    Assert.Equal(expected, actual);
                }
            }
        }

        private static FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary()
            {
                ["rootPath"] = "/sitecore/content",
                ["database"] = "master"
            });
        }

        private DbItem GetContextItem()
        {
            var dbContextItem = new DbItem("Home", new ID())
            {
                new DbItem("Developments", ID.NewID)
            };
            _db.Add(dbContextItem);

            return dbContextItem;
        }

        private static void SetFakeHttpContext()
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
    }
}