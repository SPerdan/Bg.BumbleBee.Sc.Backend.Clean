using BG.Feature.MyHomePlus.Controllers;
using BG.Feature.MyHomePlus.Models.Guide;
using BG.Feature.MyHomePlus.Services;
using BG.Feature.MyHomePlus.Tests.Helpers;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.JsonResults.Models;
using NSubstitute;
using Sitecore.FakeDb;
using Sitecore.Sites;
using System;
using System.Web.Mvc;
using Xunit;

namespace BG.Feature.MyHomePlus.Tests.ControllersTests
{
    public class MhpBuyingGuideControllerTests : IDisposable
    {
        private readonly Db _db;
        private readonly IMhpGuideService _mhpGuideService;
        private readonly MhpBuyingGuideController _mhpBuyingGuideController;
        private const string SiteCode = "D001";
        private const string PlotCode = "P0001";
        private const int SectionId = 2992;
        private const string SubSectionId = "2993";

        public MhpBuyingGuideControllerTests()
        {
            _db = new Db();
            _mhpGuideService = Substitute.For<IMhpGuideService>();

            var dictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            dictionaryExtensions.Dictionary("/MyHomePlus/DownloadMyBuyingGuide", "Download My Buying Guide")
                .Returns("Download My Living Guide");

            _mhpBuyingGuideController = new MhpBuyingGuideController(_mhpGuideService, dictionaryExtensions);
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
        public void BuyingGuide_Returns_Default()
        {
            _mhpGuideService.GetGuide(Arg.Any<string>(), new AdminPlusGuideParameters()).ReturnsForAnyArgs(new GuideModel());
            var result = _mhpBuyingGuideController.BuyingGuide(new AdminPlusGuideParameters
            {
                SubSectionId =SubSectionId,
                SectionId = SectionId,
                PlotCode = PlotCode,
                SiteCode = SiteCode
            });

            Assert.NotNull(result);

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<GuideModel>(viewResult.ViewData.Model);
            Assert.NotNull(model);
        }

        [Fact]
        public void BuyingGuideSection_Returns_Default()
        {
            _mhpGuideService.GetGuideSection(Arg.Any<string>(), Arg.Any<AdminPlusGuideParameters>())
                .ReturnsForAnyArgs(new AdminPlusGuideSection());
            var result = _mhpBuyingGuideController.BuyingGuideSection(new AdminPlusGuideParameters
            {
                SubSectionId = SubSectionId,
                SectionId = SectionId,
                PlotCode = PlotCode,
                SiteCode = SiteCode
            });
            Assert.NotNull(result);
            Assert.NotNull(result.Data);

            var jsonResult = Assert.IsAssignableFrom<JsonResponseModel<AdminPlusGuideSection>>(result.Data);
            Assert.NotNull(jsonResult);
            Assert.Equal("success", jsonResult.Status);

            var guideSection = Assert.IsAssignableFrom<AdminPlusGuideSection>(jsonResult.Data);
            Assert.NotNull(guideSection);
        }

        [Fact]
        public void BuyingGuideSection_Returns_JsonFailure()
        {
            _mhpGuideService.GetGuideSection(Arg.Any<string>(), Arg.Any<AdminPlusGuideParameters>())
                .ReturnsForAnyArgs(x => throw new Exception());
            MhpHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(MhpHelper.SetFakeContext()))
            {
                var result =
                    _mhpBuyingGuideController.BuyingGuideSection(new AdminPlusGuideParameters());
                Assert.NotNull(result);
                Assert.NotNull(result.Data);

                var jsonResult = Assert.IsAssignableFrom<JsonResponseModel<object>>(result.Data);
                Assert.NotNull(jsonResult);
                Assert.Equal("failure", jsonResult.Status);
                Assert.Null(jsonResult.Data);
            }
        }

        [Fact]
        public void BuyingGuideSubSection_Returns_Default()
        {
            _mhpGuideService.GetGuideSubSection(Arg.Any<string>(), Arg.Any<AdminPlusGuideParameters>())
                .ReturnsForAnyArgs(new AdminPlusGuideSubSection()
                {
                    Text = "Test Content"
                });
            var result = _mhpBuyingGuideController.BuyingGuideSubSection(new AdminPlusGuideParameters());
            Assert.NotNull(result);
            Assert.NotNull(result.Data);

            var jsonResult = Assert.IsAssignableFrom<JsonResponseModel<string>>(result.Data);
            Assert.NotNull(jsonResult);
            Assert.Equal("success", jsonResult.Status);
            Assert.NotNull(jsonResult.Data);
        }

        [Fact]
        public void BuyingGuideSubSection_Returns_EmptyDefault()
        {
            _mhpGuideService.GetGuideSubSection(Arg.Any<string>(), Arg.Any<AdminPlusGuideParameters>())
                .ReturnsForAnyArgs(new AdminPlusGuideSubSection());
            var result = _mhpBuyingGuideController.BuyingGuideSubSection(new AdminPlusGuideParameters());
            Assert.NotNull(result);
            Assert.NotNull(result.Data);

            var jsonResult = Assert.IsAssignableFrom<JsonResponseModel<string>>(result.Data);
            Assert.NotNull(jsonResult);
            Assert.Equal("success", jsonResult.Status);
            Assert.Null(jsonResult.Data);
        }

        [Fact]
        public void BuyingGuideSubSection_Returns_JsonFailure()
        {
            _mhpGuideService.GetGuideSubSection(Arg.Any<string>(), Arg.Any<AdminPlusGuideParameters>())
                .ReturnsForAnyArgs(x => throw new Exception());
            MhpHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(MhpHelper.SetFakeContext()))
            {
                var result = _mhpBuyingGuideController.BuyingGuideSubSection(new AdminPlusGuideParameters());
                Assert.NotNull(result);
                Assert.NotNull(result.Data);

                var jsonResult = Assert.IsAssignableFrom<JsonResponseModel<object>>(result.Data);
                Assert.NotNull(jsonResult);
                Assert.Equal("failure", jsonResult.Status);
                Assert.Null(jsonResult.Data);
            }
        }
    }
}
