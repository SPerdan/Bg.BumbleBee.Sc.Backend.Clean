using BG.Feature.Developments.Models.DevelopmentsSearchPage;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Services;
using BG.Feature.Developments.Tests.SearchBase;
using NSubstitute;
using Sitecore;
using Sitecore.Collections;
using Sitecore.ContentSearch.Utilities;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BG.Feature.Developments.Tests.ServicesTests
{
    public class DevelopmentsSearchPageServiceTests : IDisposable
    {
        private readonly Db _db;
        private DbItem DbContextItem { get; }

        private readonly IDevelopmentsRepository _developmentsRepository;
        private readonly IPropertiesSearchService _propertiesSearchService;

        private FakeSiteContext SiteContext { get; }

        public DevelopmentsSearchPageServiceTests()
        {
            _db = new Db();
            DbContextItem = GetContextItem();
            Context.Item = _db.GetItem(DbContextItem.ID);

            SiteContext = SetFakeContext();
            _db.Configuration.Settings["DevelopmentsRootPath"] = "/Home/Developments";

            _developmentsRepository = Substitute.For<IDevelopmentsRepository>();
            _propertiesSearchService = Substitute.For<IPropertiesSearchService>();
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

        [Theory]
        [MemberData(nameof(GetDevelopmentsQuery))]
        public void SearchDevelopmentsSearchPageItems_Default_ReturnsValues(DevelopmentsSearchPageQuery developmentsQuery)
        {
            var propertiesQuery = new PropertiesQuery();
            _propertiesSearchService.SearchProperties(propertiesQuery).ReturnsForAnyArgs(SetProperties());

            using (new SiteContextSwitcher(SiteContext))
            {
                var searchService = new TestableDevelopmentsSearchPageService(_developmentsRepository, _propertiesSearchService, GetItems());

                var result = searchService.SearchDevelopmentsSearchPageItems(developmentsQuery);

                Assert.NotNull(result);
                Assert.InRange(result.Count(), 0, GetItems().Count());
            }
        }

        [Fact]
        public void SearchDevelopmentsSearchPageItems_NoProperties_ReturnsValues()
        {
            var propertiesQuery = new PropertiesQuery();
            _propertiesSearchService.SearchProperties(propertiesQuery).ReturnsForAnyArgs(new List<PropertyItem>());

            using (new SiteContextSwitcher(SiteContext))
            {
                var searchService = new TestableDevelopmentsSearchPageService(_developmentsRepository, _propertiesSearchService, GetItems());

                var query = new DevelopmentsSearchPageQuery
                {
                    SelectedPrice = string.Empty,
                    SelectedPropertyType = string.Empty,
                    SelectedBedroomNo = string.Empty
                };

                var result = searchService.SearchDevelopmentsSearchPageItems(query);

                Assert.NotNull(result);
                Assert.NotEmpty(result);
            }
        }

        [Fact]
        public void SearchDevelopmentName_Default_ReturnsValue()
        {
            const string developmentUrl = "http://dev.berkeley.local/developments/London/Alperton/Grand-Union";
            _developmentsRepository.GetDevelopmentUrl(ID.NewID).ReturnsForAnyArgs(developmentUrl);

            using (new SiteContextSwitcher(SiteContext))
            {
                var searchService = new TestableDevelopmentsSearchPageService(_developmentsRepository, _propertiesSearchService, GetItems());

                var result = searchService.SearchDevelopmentName("Grand Union");

                Assert.NotEmpty(result);
            }
        }

        [Fact]
        public void SearchDevelopmentName_Default_ReturnsEmpty()
        {
            using (new SiteContextSwitcher(SiteContext))
            {
                var searchService = new TestableDevelopmentsSearchPageService(_developmentsRepository, _propertiesSearchService, GetItems());

                var result = searchService.SearchDevelopmentName("testing");

                Assert.Empty(result);
            }
        }

        private FakeSiteContext SetFakeContext()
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

        private IEnumerable<DevelopmentSearchPageResultItem> GetItems()
        {
            return new List<DevelopmentSearchPageResultItem>
            {
                new DevelopmentSearchPageResultItem
                {
                    PageTitle = "grand union",
                    ParsedDevelopmentName = "grandunion",
                    AllTemplates = new List<string> { IdHelper.NormalizeGuid(Templates.Pages.DevelopmentPage.ID)},
                    Language = "en",
                    DevelopmentId = new ID(),
                    DevelopmentLatitude = "51.540784",
                    DevelopmentLongitude = "-0.284455",
                    DevelopmentStatus = "Available",
                    TemplateId = Templates.Pages.DevelopmentPage.ID,
                    IsLatestVersion = true,
                    DevelopmentPropertyTypes = new List<string>
                    {
                        "Flat",
                        "Communal",
                        "Locker Room/Storage",
                        "House",
                        "Other"
                    },
                    DevelopmentMinPrice = 20000.0000000000,
                    DynamicsDevelopmentId = "39f6be5ebcf4e911a813000d3a7ed330"
                },
                new DevelopmentSearchPageResultItem
                {
                    PageTitle = "Filmworks Ealing",
                    ParsedDevelopmentName = "FilmworksEaling",
                    AllTemplates = new List<string> {IdHelper.NormalizeGuid(Templates.Pages.DevelopmentPage.ID)},
                    Language = "en",
                    DevelopmentId = new ID(),
                    DevelopmentLatitude = "51.541813",
                    DevelopmentLongitude = "-0.1501096",
                    DevelopmentStatus = "Completed",
                    TemplateId = Templates.Pages.DevelopmentPage.ID,
                    IsLatestVersion = true,
                    DevelopmentPropertyTypes = new List<string>
                    {
                        "Flat"
                    },
                    DynamicsDevelopmentId = "aaf6be5ebcf4e911a813000d3a7ed330",
                    DevelopmentMinPrice = 0
                },
                new DevelopmentSearchPageResultItem
                {
                    PageTitle = "Beaufort Park",
                    ParsedDevelopmentName = "BeaufortPark",
                    AllTemplates = new List<string> {IdHelper.NormalizeGuid(Templates.Pages.DevelopmentPage.ID)},
                    Language = "en",
                    DevelopmentId = new ID(),
                    DevelopmentLatitude = "51.517397",
                    DevelopmentLongitude = "-0.308632",
                    DevelopmentStatus = "Forthcoming",
                    TemplateId = Templates.Pages.DevelopmentPage.ID,
                    IsLatestVersion = true,
                    DevelopmentPropertyTypes = new List<string>(),
                    DynamicsDevelopmentId = "2aae088c5375e911a819000d3a0b4625",
                    DevelopmentMinPrice = 0
                },
                new DevelopmentSearchPageResultItem
                {
                    PageTitle = "Tunbridge Wells",
                    ParsedDevelopmentName = "TunbridgeWells",
                    AllTemplates = new List<string> {IdHelper.NormalizeGuid(Templates.Pages.DevelopmentPage.ID)},
                    Language = "en",
                    DevelopmentId = new ID(),
                    DevelopmentLatitude = "51.517397",
                    DevelopmentLongitude = "-0.308632",
                    DevelopmentStatus = "Available",
                    TemplateId = Templates.Pages.DevelopmentPage.ID,
                    IsLatestVersion = true,
                    DevelopmentPropertyTypes = new List<string>
                    {
                        "Flat",
                        "House"
                    },
                    DevelopmentMinPrice = 30000.0000000000,
                    DynamicsDevelopmentId = "2aae088c5375e911a819000d3a0b4625"
                },
                new DevelopmentSearchPageResultItem
                {
                    PageTitle = "Tunbridge Wells",
                    ParsedDevelopmentName = "TunbridgeWells",
                    AllTemplates = new List<string> {IdHelper.NormalizeGuid(Templates.Pages.DevelopmentPage.ID)},
                    Language = "en",
                    DevelopmentId = new ID(),
                    DevelopmentLatitude = "51.517344",
                    DevelopmentLongitude = "-0.308622",
                    DevelopmentStatus = "Available",
                    TemplateId = Templates.Pages.DevelopmentPage.ID,
                    IsLatestVersion = true,
                    DevelopmentPropertyTypes = new List<string>
                    {
                        "Penthouse"
                    },
                    DevelopmentMinPrice = 4000000.0000000000,
                    DynamicsDevelopmentId = "32ae088c5375e911a819000d3a0b482e"
                }
            };
        }

        public static IEnumerable<object[]> GetDevelopmentsQuery()
        {
            var data = new List<object[]>
            {
                new object[] { new DevelopmentsSearchPageQuery
                    {
                    SelectedPrice = string.Empty,
                    SelectedPropertyType = "Communal"
                    }
                },
                new object[] { new DevelopmentsSearchPageQuery
                {
                    SelectedPrice = "40000",
                    SelectedPropertyType = "Other"
                }
                },
                new object[] { new DevelopmentsSearchPageQuery
                {
                    SelectedPrice = string.Empty,
                    SelectedPropertyType = "Flat"
                } },
                new object[] { new DevelopmentsSearchPageQuery
                {
                    SelectedPrice = string.Empty,
                    SelectedPropertyType = "Studio"
                } },
                new object[] { new DevelopmentsSearchPageQuery
                {
                    SelectedPrice = "4000000+",
                    SelectedPropertyType = "Penthouse"
                } }
            };

            return data;
        }

        private IEnumerable<PropertyItem> SetProperties()
        {
            return new List<PropertyItem>
            {
                new PropertyItem
                {
                    ReleaseToInternet = "true",
                    PropertyReleaseStartDate = "7/16/2020 9:00:00 PM",
                    PropertyReleaseEndDate = "7/16/2022 9:00:00 PM"
                }
            };
        }
    }
}
