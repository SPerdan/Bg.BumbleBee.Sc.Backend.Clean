using BG.Feature.MyHomePlus.Controllers;
using BG.Feature.MyHomePlus.Models.FilingCabinet;
using BG.Feature.MyHomePlus.Services;
using BG.Feature.MyHomePlus.Tests.Helpers;
using BG.Foundation.JsonResults.Models;
using BG.Foundation.JsonResults.Models.TableConfigurations;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore.FakeDb;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using Xunit;

namespace BG.Feature.MyHomePlus.Tests.ControllersTests
{
    public class MhpFilingCabinetControllerTests : IDisposable
    {
        private readonly Db _db;
        private readonly MhpFilingCabinetController mhpFilingCabinetController;
        private readonly IMhpFilingCabinetService substituteFilingCabinetService;

        public MhpFilingCabinetControllerTests()
        {
            _db = new Db();
            substituteFilingCabinetService = Substitute.For<IMhpFilingCabinetService>();
            mhpFilingCabinetController = new MhpFilingCabinetController(substituteFilingCabinetService);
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
        public void GetFilingCabinet_Default_ReturnsNotNull()
        {
            // arrange
            var model = new FilingCabinet()
            {
                TabItems = new List<TabItem>(),
                Title = "test"
            };

            substituteFilingCabinetService.GetTabInfo().ReturnsForAnyArgs(model);

            // act
            var result = mhpFilingCabinetController.GetFilingCabinet();

            //assert
            Assert.NotNull(result);
        }

        [Fact]
        public void FilingCabinetList_Default_ReturnsJsonSuccess()
        {
            // arrange
            substituteFilingCabinetService.GetFilingCabinetData(Arg.Any<string>(), Arg.Any<int>(), Arg.Any<string>(), Arg.Any<string>())
                .Returns(new FilingCabinetTableData
                {
                    FilingCabinetData = new TableData<FilingCabinetData>()
                });

            // act
            var result = mhpFilingCabinetController.FilingCabinetList(type: "reserved", 6, "D001", "P0001");

            //assert
            Assert.NotNull(result);
        }

        [Fact]
        public void FilingCabinetList_Default_ReturnsJsonFailure()
        {
            // arrange
            substituteFilingCabinetService.GetFilingCabinetData(Arg.Any<string>(), Arg.Any<int>(), Arg.Any<string>(), Arg.Any<string>())
                .ThrowsForAnyArgs(new Exception());

            // act
            var siteContext = MhpHelper.SetFakeContext();
            MhpHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = mhpFilingCabinetController.FilingCabinetList(type: "", 6, "D001", "P0001");

                // assert
                Assert.Null(((JsonResponseModel<object>) result.Data).Data);
            }
        }
    }
}
