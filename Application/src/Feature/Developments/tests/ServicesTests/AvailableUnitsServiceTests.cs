using BG.Feature.Developments.Models.AvailableUnits;
using BG.Feature.Developments.Repositories;
using BG.Feature.Developments.Services;
using BG.Feature.Developments.Tests.Helpers;
using BG.Foundation.BumbleBeeScSettings.Models;
using BG.Foundation.Dictionary.Helpers;
using NSubstitute;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BG.Feature.Developments.Tests.ServicesTests
{
    public class AvailableUnitsServiceTests : IDisposable
    {
        private readonly Db _db;

        private readonly IDevelopmentsRepository _developmentsRepository;

        private readonly AvailableUnitsService _availableUnitsService;

        private readonly IDictionary<string, string> _availableUnitsHeading;

        public AvailableUnitsServiceTests()
        {
            _db = new Db();
            _db.Configuration.Settings[Constants.AvailableUnits.PropertyName.UnitTypes] = "UnitTypes";
            _db.Configuration.Settings[Constants.AvailableUnits.PropertyName.UnitOccupiersButton] = "UnitOccupiersButton";

            _developmentsRepository = Substitute.For<IDevelopmentsRepository>();

            var dictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            dictionaryExtensions.Dictionary("/AvailableUnitsMessage", Arg.Any<string>()).Returns("Showing {0} to {1} of {2} available units");
            dictionaryExtensions.Dictionary("/NoAvailableUnitsMessage", Arg.Any<string>()).Returns("No units available");

            _availableUnitsHeading = new Dictionary<string, string>() {
                { "unitname", "Unit" },
                { "unitblock", "Block" },
                { "unitstatus", "Status" },
                { "unitsquarefootage", "Sq Ft" },
                { "unittypes", "Type/Use" },
                { "unitoccupiersbutton", "Occupiers" }
            };

            _availableUnitsService = new AvailableUnitsService(_developmentsRepository, dictionaryExtensions);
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
        public void GetAvailableUnits_Default_ReturnsItem()
        {
            // Arrange
            DevelopmentsHelper.SetDefaultStructure(_db);

            const string unitBlock = "B1";
            const string unitName = "1c";
            const string unitStatus = "Let";
            const string unitSquareFootage = "10";
            const string unitOccupiersButtonName = "Benham and Reeves";
            const string unitOccupiersButtonUrl = "https://www.b1obar.com/";
            const string unitTypesName = "Retail";
            const string unitTypesType = "A2";
            const string availableUnitsKeyType = "Retail";
            const string availableUnitsKeyColor = "#5946b2";

            var availableUnitsItem = new AvailableUnitsItem
            {

                UnitBlock = unitBlock,
                UnitName = unitName,
                UnitStatus = unitStatus,
                UnitSquareFootage = unitSquareFootage,
                UnitOccupiersButton = new Button()
                {
                    Name = unitOccupiersButtonName,
                    Url = unitOccupiersButtonUrl
                },
                UnitTypes = new List<AvailableUnitsType> {
                        new AvailableUnitsType
                        {
                            Name = unitTypesName,
                            Type = unitTypesType
                        }
                }
            };

            var availableUnitsKey = new AvailableUnitsKey
            {
                Type = availableUnitsKeyType,
                Color = availableUnitsKeyColor
            };

            // Create templates
            var baseTitleTemplate = DevelopmentsHelper.CreateBaseTitleTemplate();
            _db.Add(baseTitleTemplate);

            var availableUnitsItemTemplate = DevelopmentsHelper.CreateAvailableUnitsItemTemplate();
            _db.Add(availableUnitsItemTemplate);

            var availableUnitsContainerItemTemplate = DevelopmentsHelper.CreateAvailableUnitsContainerTemplate();
            _db.Add(availableUnitsContainerItemTemplate);

            // Create items

            var availableUnitsContainerDbItem =
                DevelopmentsHelper.CreateAvailableUnitsContainerItem(availableUnitsContainerItemTemplate.ID, "AvailableUnitsContainer Item 1");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetAvailableUnitsContainerItemFolderPath()}", availableUnitsContainerDbItem);

            var availableUnitsDbItem1 =
                DevelopmentsHelper.CreateAvailableUnitsItem(availableUnitsItemTemplate.ID, "AvailableUnits Item 1");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetAvailableUnitsContainerItemFolderPath()}/AvailableUnitsContainer Item 1", availableUnitsDbItem1);

            var availableUnitsDbItem2 =
           DevelopmentsHelper.CreateAvailableUnitsItem(availableUnitsItemTemplate.ID, "AvailableUnits Item 2");
            DevelopmentsHelper.InsertItemAtPath(_db, $"{DevelopmentsHelper.GetAvailableUnitsContainerItemFolderPath()}/AvailableUnitsContainer Item 1", availableUnitsDbItem2);

            var availableUnitsDbItems = new List<DbItem> { availableUnitsDbItem1, availableUnitsDbItem2 };

            var dataSourceAvailableUnits =
                _db.Database.GetItem($"{DevelopmentsHelper.GetAvailableUnitsContainerItemFolderPath()}/AvailableUnitsContainer Item 1");


            _developmentsRepository.GetSource(Arg.Any<string>()).Returns(dataSourceAvailableUnits);
            _developmentsRepository.GetUnitItem(Arg.Any<Item>()).Returns(availableUnitsItem);
            _developmentsRepository.GetHeadings(Arg.Any<string>()).Returns(_availableUnitsHeading);
            _developmentsRepository.GetItem(Arg.Any<ID>()).Returns(dataSourceAvailableUnits);
            _developmentsRepository.GetKeyItem(Arg.Any<Item>()).Returns(availableUnitsKey);

            var siteContext = SetFakeContext();
            SetDictionaryStructure();
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _availableUnitsService.AvailableUnitsTableData(10, dataSourceAvailableUnits.ID.ToString());

                // Assert
                Assert.NotNull(result);
                Assert.Equal(availableUnitsDbItems.Count, result.Legend.Count());
                Assert.Equal(availableUnitsKeyType, result.Legend.First().Type);
                Assert.Equal(availableUnitsKeyColor, result.Legend.First().Color);

                Assert.Equal("Block", result.Headings.Where(x => x.Key == "unitblock").Select(x => x.Value).FirstOrDefault());
                Assert.Equal("Unit", result.Headings.Where(x => x.Key == "unitname").Select(x => x.Value).FirstOrDefault());
                Assert.Equal("Status", result.Headings.Where(x => x.Key == "unitstatus").Select(x => x.Value).FirstOrDefault());

                Assert.Equal(availableUnitsDbItems.Count, result.Items.Count());
                Assert.Equal(unitBlock, result.Items.FirstOrDefault()?.Fields.Where(x => x.Key == "unitblock").Select(x => x.Value).FirstOrDefault());
                Assert.Equal(unitName, result.Items.FirstOrDefault()?.Fields.Where(x => x.Key == "unitname").Select(x => x.Value).FirstOrDefault());
                Assert.Equal(unitStatus, result.Items.FirstOrDefault()?.Fields.Where(x => x.Key == "unitstatus").Select(x => x.Value).FirstOrDefault());
                Assert.Equal(unitSquareFootage.ToString(), result.Items.FirstOrDefault()?.Fields.Where(x => x.Key == "unitsquarefootage").Select(x => x.Value).FirstOrDefault());

                Assert.Equal(10, result.Configuration.ItemsPerPage);
                Assert.Equal("Showing {0} to {1} of {2} available units", result.Configuration.HeaderTemplateMessage);
            }
        }

        [Fact]
        public void GetAvailableUnits_NotSetItemsOnComponent_ReturnsEmptyData()
        {
            // Arrange
            var dbItem = new DbItem("Item", ID.NewID);

            _db.Add(dbItem);
            var dataSourceAvailableUnits = _db.GetItem(dbItem.ID);

            _developmentsRepository.GetSource(Arg.Any<string>()).Returns(dataSourceAvailableUnits);

            var siteContext = SetFakeContext();
            SetDictionaryStructure();
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _availableUnitsService.AvailableUnitsTableData(10, dataSourceAvailableUnits.ID.ToString());

                // Assert
                Assert.Null(result.Legend);
                Assert.Equal(0, result.Headings.Count);
                Assert.Empty(result.Items);
                Assert.Equal("No units available", result.Configuration.HeaderTemplateMessage);
            }
        }


        [Fact]
        public void GetAvailableUnits_DataSourceNull_ReturnsEmptyData()
        {

            // Act
            var result = _availableUnitsService.AvailableUnitsTableData(10, string.Empty);

            // Assert
            Assert.Null(result);
        }

        private void SetDictionaryStructure()
        {
            var dbStructure =
                new DbItem("BGTenant", new ID())
                {
                    new DbItem("GroupWebsite", new ID())
                    {
                        new DbItem("Home", new ID())
                        {
                            new DbItem("Data", new ID())
                            {
                                new DbItem("Dictionary", new ID())
                            }
                        }
                    }
                };

            _db.Add(dbStructure);
        }

        private FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary()
            {
                ["rootPath"] = "/sitecore/content",
                ["database"] = "master",
                ["dictionaryPath"] = "/sitecore/content/BGTenant/GroupWebsite/Home/Data/Dictionary"
            });
        }
    }
}
