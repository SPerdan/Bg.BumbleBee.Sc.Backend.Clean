using BG.Feature.MyHomePlus.Services.ApiServices;
using BG.Foundation.AzureSearch.Models.ApiModels;
using BG.Foundation.AzureSearch.Models.PropertiesSearch;
using BG.Foundation.AzureSearch.Services.Mhp;
using NSubstitute;
using Sitecore;
using Sitecore.ContentSearch.Utilities;
using Sitecore.Data;
using Sitecore.FakeDb;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BG.Feature.MyHomePlus.Tests.ServicesTests.ApiServicesTests
{
    public class MhpApiPropertiesServiceTests : IDisposable
    {
        private readonly Db _db;
        private readonly ID _propertyItemId = ID.NewID;
        private const string WebDb = "web";
        private const string PropertyName = "Property-01";
        private const string PropertySiteCode = "Q001";
        private const string PropertyPlotCode = "01";

        private readonly IMhpPropertiesSearchService _substituteMhpPropertiesSearchService;
        private DbItem DbContextItem { get; }

        public MhpApiPropertiesServiceTests()
        {
            _db = InitializeFakeDb();
            _db.Configuration.Settings["MhpDevelopmentsRootPath"] = "/Home/my-home/Developments";
            DbContextItem = GetContextItem();
            Context.Item = _db.GetItem(DbContextItem.ID);

            _substituteMhpPropertiesSearchService = Substitute.For<IMhpPropertiesSearchService>();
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
        public void MhpApiPropertiesService_GetProperties_Default_ReturnsValues()
        {
            var propertiesQuery = new PropertiesQuery()
            {
                SiteCode = PropertySiteCode
            };

            var searchResults = new List<PropertyApiItem> { GetPropertyApiItem() };
            _substituteMhpPropertiesSearchService.GetProperties(propertiesQuery, out _).ReturnsForAnyArgs(searchResults);
            
            var mhpApiPropertiesService = new MhpApiPropertiesService(_substituteMhpPropertiesSearchService);

            var results = mhpApiPropertiesService.GetProperties(propertiesQuery, out _);
            var propertyApiItems = results.ToList();
            Assert.NotNull(propertyApiItems);
            Assert.True(propertyApiItems.Any());

            var property = propertyApiItems.FirstOrDefault();
            Assert.NotNull(property);
            Assert.False(string.IsNullOrEmpty(property.SiteCode));
            Assert.False(string.IsNullOrEmpty(property.PlotCode));
            Assert.False(string.IsNullOrEmpty(property.Title));
            Assert.False(string.IsNullOrEmpty(property.Url));
        }

        [Fact]
        public void MhpApiPropertiesService_GetProperties_IsNull()
        {
            var propertiesQuery = new PropertiesQuery()
            {
                SiteCode = "WrongSiteCode",
                NoOfResults = 10,
                Page = 1
            };

            _substituteMhpPropertiesSearchService.GetProperties(propertiesQuery, out _).ReturnsForAnyArgs(new List<PropertyApiItem>());
            var mhpApiPropertiesService = new MhpApiPropertiesService(_substituteMhpPropertiesSearchService);

            var results = mhpApiPropertiesService.GetProperties(propertiesQuery, out var hits);
            var propertyApiItems = results.ToList();
            Assert.NotNull(propertyApiItems);
            Assert.True(hits == default);
            Assert.False(propertyApiItems.Any());
        }

        [Fact]
        public void MhpApiPropertiesService_GetProperties_QueryIsNull()
        {
            _substituteMhpPropertiesSearchService.GetProperties(null, out _).ReturnsForAnyArgs(new List<PropertyApiItem>());
            var mhpApiPropertiesService = new MhpApiPropertiesService(_substituteMhpPropertiesSearchService);

            var results = mhpApiPropertiesService.GetProperties(null, out var hits);
            var propertyApiItems = results.ToList();
            Assert.NotNull(propertyApiItems);
            Assert.True(hits == default);
            Assert.False(propertyApiItems.Any());
        }

        [Fact]
        public void MhpApiPropertiesService_GetProperty_Default_ReturnsValues()
        {
            var propertiesQuery = new PropertiesQuery()
            {
                SiteCode = PropertySiteCode,
                PlotCode = PropertyPlotCode
            };

            _substituteMhpPropertiesSearchService.GetProperty(propertiesQuery).ReturnsForAnyArgs(GetPropertyApiItem());
            var mhpApiPropertiesService = new MhpApiPropertiesService(_substituteMhpPropertiesSearchService);

            var property = mhpApiPropertiesService.GetProperty(propertiesQuery);
            Assert.NotNull(property);
            Assert.False(string.IsNullOrEmpty(property.SiteCode));
            Assert.False(string.IsNullOrEmpty(property.PlotCode));
        }

        [Fact]
        public void MhpApiPropertiesService_GetProperty_IsNull()
        {
            var propertyQuery = new PropertiesQuery()
            {
                SiteCode = "WrongSiteCode",
                PlotCode = "WrongPlotCode"
            };

            var mhpApiPropertiesService = new MhpApiPropertiesService(_substituteMhpPropertiesSearchService);
            var property = mhpApiPropertiesService.GetProperty(propertyQuery);
            Assert.Null(property);
        }

        private PropertyApiItem GetPropertyApiItem()
        {
            return new ExtendedPropertyApiModel()
            {
                SiteCode = PropertySiteCode,
                PlotCode = PropertyPlotCode,
                Title = PropertyName,
                Url = "http://dev.berkeley.local/my-home/developments/Property-01"
            };
        }

        private Db InitializeFakeDb()
        {
            return new Db(WebDb)
            {
                new DbTemplate(Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage)
                {
                    new DbField(Foundation.BaseTemplates.Templates.Base.PageTitle),
                    new DbField(Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.PlotCode),
                    new DbField(Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.SiteCode)
                },
                new DbItem("BGTenant", new ID())
                {
                    new DbItem("GroupWebsite", ID.NewID)
                    {
                        new DbItem("Home", ID.NewID)
                        {
                            new DbItem("my-home", ID.NewID)
                            {
                                new DbItem("Developments", ID.NewID)
                                {
                                    new DbItem(PropertyName, _propertyItemId,
                                        Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage)
                                    {
                                        {Foundation.BaseTemplates.Templates.Base.PageTitle, PropertyName},
                                        {
                                            Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.PlotCode,
                                            PropertyPlotCode
                                        },
                                        {
                                            Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.SiteCode,
                                            PropertySiteCode
                                        }
                                    }
                                }
                            }
                        }
                    }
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
    }
}
