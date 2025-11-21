using BG.Feature.MyHomePlus.Repositories;
using BG.Feature.MyHomePlus.Services;
using BG.Feature.MyHomePlus.Tests.Helpers;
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
using Sitecore;
using Xunit;

namespace BG.Feature.MyHomePlus.Tests.ServicesTests
{
    public class MhpFilingCabinetServiceTests : IDisposable
    {
        private readonly Db _db;
        private readonly IMhpFilingCabinetService filingCabinetService;
        private readonly IMhpRepository substituteMhpRepository;
        private readonly IDictionaryExtensions substituteDictionaryExtensions;
        private readonly IDictionary<string, string> tableHeadings;

        public MhpFilingCabinetServiceTests()
        {
            _db = new Db();
            substituteMhpRepository = Substitute.For<IMhpRepository>();
            substituteDictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            filingCabinetService = new MhpFilingCabinetService(substituteMhpRepository, substituteDictionaryExtensions);

            tableHeadings = new Dictionary<string, string> {
                { "type", "Type" },
                { "title", "Name" },
                { "date", "Date" },
                { "file_size", "Size" }
            };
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
        [InlineData("reserved")]
        [InlineData("optionsandchoices")]
        [InlineData("exchanged")]
        public void GetTabInfo_Default_ReturnsNotNull(string testValue)
        {
            // arrange
            var dbPropertyItem = new DbItem("property", ID.NewID)
            {
                new DbField("sitecode", Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.SiteCode)
                {
                    Value = "D001"
                },
                new DbField("plotcode", Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.PlotCode)
                {
                    Value = "P0001"
                }
            };
            _db.Add(dbPropertyItem);

            var dbItem1 = new DbItem("reserved", ID.NewID);
            _db.Add(dbItem1);

            var dbItem2 = new DbItem("exchanged", ID.NewID);
            _db.Add(dbItem2);

            var contextItem= _db.GetItem(dbPropertyItem.ID);
            var tabList = new List<Item> { _db.GetItem(dbItem1.ID), _db.GetItem(dbItem2.ID) };

            substituteMhpRepository.GetAllTabItems().ReturnsForAnyArgs(tabList);
            substituteMhpRepository.GetFilingCabinetCategory(testValue).ReturnsForAnyArgs(testValue);
            substituteMhpRepository.GetFilingCabinetItems("D001", "P0001", testValue)
                .ReturnsForAnyArgs(MhpHelper.MockedAdminPlusProperty(testValue));

            var siteContext = SetFakeContext("", "/BGTenant/GroupWebsite");

            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = contextItem;
                Context.Site.SetDisplayMode(DisplayMode.Normal, DisplayModeDuration.Remember);
                Assert.True(!Context.PageMode.IsExperienceEditor);

                // act
                var result = filingCabinetService.GetTabInfo();

                // assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetFilingCabinetData_Default_ReturnsNotNull()
        {
            // arrange
            substituteDictionaryExtensions.Dictionary("view", "view").ReturnsForAnyArgs("View");
            var adminPlusProperty = MhpHelper.MockedAdminPlusProperty("reserved");
            substituteMhpRepository.GetFilingCabinetItems("D001", "P0001","reserved")
                .ReturnsForAnyArgs(adminPlusProperty);

            const string tableHeaderPath = "/TableColumnsName/FilingCabinet";
            _db.Configuration.Settings[Constants.FilingCabinet.FilingCabinetDictionaryPath] = tableHeaderPath;

            substituteDictionaryExtensions.DictionaryItems(tableHeaderPath).Returns(tableHeadings);

            var siteContext = MhpHelper.SetFakeContext();
            MhpHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                // act
                var result = filingCabinetService.GetFilingCabinetData("reserved", 6, "D001", "P0001");

                //assert
                Assert.NotNull(result);
            }
        }

        private static FakeSiteContext SetFakeContext(string culture, string extraRootPath = "", bool enableWebEdit = false)
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary
            {
                ["rootPath"] = "/sitecore/content" + extraRootPath,
                ["culture"] = culture,
                ["database"] = "master",
                ["name"] = "websiteName",
                ["enableWebEdit"] = enableWebEdit.ToString()
            });
        }
    }
}
