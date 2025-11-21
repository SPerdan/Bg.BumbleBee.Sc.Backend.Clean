using BG.Feature.MyHomePlus.Models.Properties;
using BG.Feature.MyHomePlus.Repositories;
using BG.Feature.MyHomePlus.Services;
using BG.Feature.MyHomePlus.Tests.Helpers;
using BG.Foundation.AzureSearch.Models.PropertiesSearch;
using BG.Foundation.AzureSearch.Services.Mhp;
using BG.Foundation.BumbleBeeScSettings.Models;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.ExternalWebAPI.Models;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BG.Feature.MyHomePlus.Tests.ServicesTests
{
    public class MhpPropertiesServiceTests
    {
        private readonly Db _db;
        private readonly IMhpRepository _substituteMyHomePlusRepository;
        private readonly IDictionaryExtensions _substituteDictionaryExtensions;
        private readonly IMhpPropertiesSearchService _substituteMhpPropertiesSearchService;

        public MhpPropertiesServiceTests()
        {
            _db = new Db();
            _substituteMyHomePlusRepository = Substitute.For<IMhpRepository>();
            _substituteDictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            _substituteMhpPropertiesSearchService = Substitute.For<IMhpPropertiesSearchService>();
        }

        [Fact]
        public void GetPropertiesTableData_Default_ReturnsValues()
        {
            const string plotCode = "P002";
            const string siteCode = "A123";
            const string url = "http://myurl.com";
            var developmentId = ID.NewID;
            var propertiesData = new List<PropertyData>
            {
                new PropertyData
                {
                    Button = new ViewButton()
                    {
                        Name = "View",
                        Tooltip = "View property P002",
                        Url = url
                    }
                }
            };

            var userProps = new List<UserProperty>
            {
                new UserProperty
                {
                    DevelopmentId = Guid.NewGuid(),
                    FinancePlotNumber = plotCode,
                    MarketingPlotNumber = "MP002",
                    NoOfBedrooms = "2",
                    SiteCode = siteCode
                }
            };

            var searchProps = new List<PropertySearchResultItem>
            {
                new PropertySearchResultItem
                {
                    PlotCode = plotCode,
                    SiteCode = siteCode,
                    Url = url
                }
            };
            _substituteMhpPropertiesSearchService.SearchDevelopmentProperties(new PropertiesQuery())
                .ReturnsForAnyArgs(searchProps);
            _substituteMyHomePlusRepository.GetHeadings("/TableColumnsName/MhpProperties")
                .ReturnsForAnyArgs(new Dictionary<string, string>());
            _substituteMyHomePlusRepository.GetPropertiesData(developmentId, new Dictionary<string, string>(), new List<UserProperty>(), new List<PropertySearchResultItem>())
                .ReturnsForAnyArgs(propertiesData);
            _substituteDictionaryExtensions.Dictionary("/PropertiesMessage",
                "Showing {start} to {end} of {rows} properties").ReturnsForAnyArgs("Showing 1 to 1 of 1 properties");
            _substituteDictionaryExtensions.Dictionary("/NoPropertiesMessage",
                "No properties available").ReturnsForAnyArgs("No properties available");

            var siteContext = MhpHelper.SetFakeContext();
            MhpHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var propertiesService = new MhpPropertiesService(_substituteMyHomePlusRepository, _substituteDictionaryExtensions, _substituteMhpPropertiesSearchService);

                var result = propertiesService.GetPropertiesTableData(developmentId, 3, new PropertiesQuery(), userProps);

                Assert.NotNull(result);
                Assert.Equal(propertiesData.Count, result.Items.Count());
            }
        }

        [Fact]
        public void GetPropertiesTableData_ThrowsException_ReturnsNull()
        {
            _substituteMyHomePlusRepository.GetHeadings("/TableColumnsName/MhpProperties")
                .ThrowsForAnyArgs(new Exception());

            var propertiesService = new MhpPropertiesService(_substituteMyHomePlusRepository, _substituteDictionaryExtensions, _substituteMhpPropertiesSearchService);

            var result = propertiesService.GetPropertiesTableData(ID.NewID, 3, new PropertiesQuery(), new List<UserProperty>());

            Assert.Null(result);
        }

        [Fact]
        public void GetPropertiesTableData_NoUserProperties_ReturnsNull()
        {
            const string plotCode = "P002";
            const string siteCode = "A123";
            const string url = "http://myurl.com";
            var developmentId = ID.NewID;
            var propertiesData = new List<PropertyData>
            {
                new PropertyData
                {
                    Button = new ViewButton()
                    {
                        Name = "View",
                        Tooltip = "View property P002",
                        Url = url
                    }
                }
            };
            
            var searchProps = new List<PropertySearchResultItem>
            {
                new PropertySearchResultItem
                {
                    PlotCode = plotCode,
                    SiteCode = siteCode,
                    Url = url
                }
            };
            _substituteMhpPropertiesSearchService.SearchDevelopmentProperties(new PropertiesQuery())
                .ReturnsForAnyArgs(searchProps);
            _substituteMyHomePlusRepository.GetHeadings("/TableColumnsName/MhpProperties")
                .ReturnsForAnyArgs(new Dictionary<string, string>());
            _substituteMyHomePlusRepository.GetPropertiesData(developmentId, new Dictionary<string, string>(), new List<UserProperty>(), new List<PropertySearchResultItem>())
                .ReturnsForAnyArgs(propertiesData);
            _substituteDictionaryExtensions.Dictionary("/PropertiesMessage",
                "Showing {start} to {end} of {rows} properties").ReturnsForAnyArgs("Showing 1 to 1 of 1 properties");
            _substituteDictionaryExtensions.Dictionary("/NoPropertiesMessage",
                "No properties available").ReturnsForAnyArgs("No properties available");

            var propertiesService = new MhpPropertiesService(_substituteMyHomePlusRepository, _substituteDictionaryExtensions, _substituteMhpPropertiesSearchService);

            var result = propertiesService.GetPropertiesTableData(developmentId, 3, new PropertiesQuery(), new List<UserProperty>());

            Assert.Null(result);
        }
    }
}
