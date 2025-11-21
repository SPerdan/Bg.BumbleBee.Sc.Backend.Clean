using BG.Foundation.AzureSearch.Models.PropertiesSearch;
using BG.Foundation.AzureSearch.Tests.SearchBase;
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

namespace BG.Foundation.AzureSearch.Tests.Services
{
    public class MhpPropertiesSearchServiceTests : IDisposable
    {
        private readonly Db _db;
        private readonly ID _propertyItemId = ID.NewID;
        private const string WebDb = "web";
        private const string PropertyName = "Property-01";
        private const string PropertySiteCode = "Q001";
        private const string PropertyPlotCode = "01";
        private const string DefaultLanguage = "en";

        private const string SiteCode = "A123";
        private const string PlotCode1 = "P001";
        private const string PlotCode2 = "P002";
        private DbItem DbContextItem { get; }

        public MhpPropertiesSearchServiceTests()
        {
            _db = new Db(WebDb);
            _db.Configuration.Settings["MhpDevelopmentsRootPath"] = "/Home/my-home/Developments";
            DbContextItem = GetContextItem();
            Context.Item = _db.GetItem(DbContextItem.ID);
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
        public void GetProperties_Default_ReturnsValues()
        {
            var propertiesQuery = new PropertiesQuery
            {
                SiteCode = PropertySiteCode
            };

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var searchService = new TestableMhpPropertiesSearchService(new List<PropertySearchResultItem> { GetPropertyItem() });
                var result = searchService.GetProperties(propertiesQuery, out _).ToList();

                Assert.NotNull(result);
                Assert.True(result.Any());
            }
        }

        [Fact]
        public void GetProperties_WrongSiteCode_NoResults()
        {
            var propertiesQuery = new PropertiesQuery
            {
                SiteCode = "WrongSiteCode"
            };

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var searchService = new TestableMhpPropertiesSearchService(new List<PropertySearchResultItem>());
                var results = searchService.GetProperties(propertiesQuery, out var hits).ToList();
                Assert.NotNull(results);
                Assert.False(results.Any());
                Assert.True(hits == 0);
            }
        }

        [Fact]
        public void GetProperties_QueryIsNull_NoResults()
        {
            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var searchService = new TestableMhpPropertiesSearchService(new List<PropertySearchResultItem> { GetPropertyItem() });
                var results = searchService.GetProperties(null, out var hits).ToList();
                Assert.NotNull(results);
                Assert.False(results.Any());
                Assert.True(hits == 0);
            }
        }

        [Fact]
        public void GetProperty_Default_ReturnsValues()
        {
            var propertyQuery = new PropertiesQuery
            {
                SiteCode = PropertySiteCode,
                PlotCode = PropertyPlotCode
            };

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var searchService = new TestableMhpPropertiesSearchService(new List<PropertySearchResultItem> { GetPropertyItem() });
                var property = searchService.GetProperty(propertyQuery);
                Assert.NotNull(property);
                Assert.False(string.IsNullOrEmpty(property.SiteCode));
                Assert.False(string.IsNullOrEmpty(property.PlotCode));
            }
        }

        [Fact]
        public void GetProperty_WrongSiteCodePlotCode_ReturnsNull()
        {
            var propertyQuery = new PropertiesQuery
            {
                SiteCode = "WrongSiteCode",
                PlotCode = "WrongPlotCode"
            };

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var searchService = new TestableMhpPropertiesSearchService(new List<PropertySearchResultItem> { GetPropertyItem() });
                var property = searchService.GetProperty(propertyQuery);
                Assert.Null(property);
            }
        }

        [Fact]
        public void GetProperty_NullQuery_ReturnsNull()
        {
            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var searchService = new TestableMhpPropertiesSearchService(new List<PropertySearchResultItem> { GetPropertyItem() });
                var property = searchService.GetProperty(null);
                Assert.Null(property);
            }
        }

        [Fact]
        public void SearchDevelopmentProperties_Default_ReturnsValues()
        {
            var devId = ID.NewID;

            var listOfProps = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>(SiteCode, PlotCode1),
                new KeyValuePair<string, string>(SiteCode, PlotCode2)
            };
            var query = new PropertiesQuery
            {
                DevelopmentId = devId,
                PropertySiteCodesPlotCodes = listOfProps
            };

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var searchService = new TestableMhpPropertiesSearchService(GetProperties(devId));
                var result = searchService.SearchDevelopmentProperties(query);

                Assert.NotNull(result);
                Assert.NotEmpty(result);
                Assert.Equal(2, result.Count);
            }
        }

        [Fact]
        public void SearchDevelopmentProperties_NoSiteCodePlotCodeList_ReturnsValues()
        {
            var devId = ID.NewID;

            var query = new PropertiesQuery
            {
                DevelopmentId = devId,
                PropertySiteCodesPlotCodes = new List<KeyValuePair<string, string>>()
            };

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var searchService = new TestableMhpPropertiesSearchService(GetProperties(devId));
                var result = searchService.SearchDevelopmentProperties(query);

                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetPropertyItem_Default_ReturnsValue()
        {
            var query = new PropertiesQuery
            {
                SiteCode = PropertySiteCode,
                PlotCode = PropertyPlotCode,
                UseFallBackItem = true
            };

            var propertyItem = GetPropertyItem();

            var dbItem = new DbItem("Property", propertyItem.PropertyId);
            _db.Add(dbItem);

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var searchService = new TestableMhpPropertiesSearchService(new List<PropertySearchResultItem> { propertyItem });
                var result = searchService.GetPropertyItem(query);

                Assert.NotNull(result);
            }
        }


        [Fact]
        public void GetPropertyItem_Default_ReturnsNull()
        {
            var propertyItem = GetPropertyItem();

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var searchService = new TestableMhpPropertiesSearchService(new List<PropertySearchResultItem> { propertyItem });
                var result = searchService.GetPropertyItem(null);

                Assert.Null(result);
            }
        }

        private PropertySearchResultItem GetPropertyItem()
        {
            return new PropertySearchResultItem
            {
                ItemId = _propertyItemId,
                AllTemplates = new List<string>
                {
                    IdHelper.NormalizeGuid(Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage)
                },
                Language = DefaultLanguage,
                TemplateId = Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage,
                IsLatestVersion = true,
                PageTitle = PropertyName,
                SiteCode = PropertySiteCode,
                PlotCode = PropertyPlotCode,
                PropertyId = _propertyItemId
            };
        }

        private static IEnumerable<PropertySearchResultItem> GetProperties(ID devId)
        {
            return new List<PropertySearchResultItem>
            {
                new PropertySearchResultItem
                {
                    AllTemplates = new List<string>
                    {
                        IdHelper.NormalizeGuid(Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage)
                    },
                    TemplateId = Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage,
                    IsLatestVersion = true,
                    SiteCode = SiteCode,
                    PlotCode = PlotCode1,
                    Paths = new List<ID>{devId, ID.NewID}
                },
                new PropertySearchResultItem
                {
                    AllTemplates = new List<string>
                    {
                        IdHelper.NormalizeGuid(Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage)
                    },
                    TemplateId = Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage,
                    IsLatestVersion = true,
                    SiteCode = SiteCode,
                    PlotCode = PlotCode2,
                    Paths = new List<ID>{devId, ID.NewID}
                },
                new PropertySearchResultItem
                {
                    AllTemplates = new List<string>
                    {
                        IdHelper.NormalizeGuid(Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage)
                    },
                    TemplateId = Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage,
                    IsLatestVersion = true,
                    SiteCode = "AA222",
                    PlotCode = "ABC123",
                    Paths = new List<ID>{devId, ID.NewID}
                }
            };
        }

        private DbItem GetContextItem()
        {
            var dbContextItem = new DbItem("Home", new ID())
            {
                new DbItem("my-home", ID.NewID)
                {
                    new DbItem("Developments", ID.NewID)
                }
            };
            _db.Add(dbContextItem);

            return dbContextItem;
        }

        private static FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary
            {
                ["rootPath"] = "/sitecore/content",
                ["database"] = "master"
            });
        }
    }
}
