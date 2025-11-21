using BG.Feature.MyHomePlus.Controllers;
using BG.Feature.MyHomePlus.Models.OptionsAndChoices;
using BG.Feature.MyHomePlus.Services;
using BG.Feature.MyHomePlus.Tests.Helpers;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.OptionsAndChoices;
using BG.Foundation.JsonResults.Models;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore;
using Sitecore.FakeDb;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using Xunit;

namespace BG.Feature.MyHomePlus.Tests.ControllersTests
{
    public class MhpOptionsAndChoicesControllerTests : IDisposable
    {
        private readonly Db _db;
        private readonly MhpOptionsAndChoicesController _mhpOptionsAndChoicesController;
        private readonly IMhpOptionsAndChoicesService _substituteOptionsAndChoicesService;
        private const string Language = "en";
        private const string SiteCode = "D001";
        private const string PlotCode = "P001";

        public MhpOptionsAndChoicesControllerTests()
        {
            _db = new Db();
            _substituteOptionsAndChoicesService = Substitute.For<IMhpOptionsAndChoicesService>();
            _mhpOptionsAndChoicesController = new MhpOptionsAndChoicesController(_substituteOptionsAndChoicesService);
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
        public void GetOptionsAndChoicesInfo_Default_ReturnsNotNull()
        {
            // arrange
            var optionsParameters = new OptionsAndChoicesParameters()
            {
                Language = "en",
                SiteCode = SiteCode,
                PlotCode = PlotCode,
                SetId = 12,
                SetType = "scheme",
                PageMode = string.Empty
            };

            var model = new OptionsAndChoicesInfo()
            {
                PlotCode = PlotCode,
                SiteCode = SiteCode,
                ChoicesToBeMadeText = "choices to be made",
                ChoicesSubmittedText = "choices submitted",
                ConfirmButtonText = "confirm",
                PageTitle = "page title",
                Language = Language
            };
            var fakeSiteContext = MhpHelper.SetFakeContext("en", "", true);

            using (new SiteContextSwitcher(fakeSiteContext))
            {
                Context.Site.SetDisplayMode(DisplayMode.Normal, DisplayModeDuration.Remember);
                Assert.True(Context.PageMode.IsNormal);
                _substituteOptionsAndChoicesService.GetOptionsAndChoicesInfo(optionsParameters).ReturnsForAnyArgs(model);

                // act
                var result = _mhpOptionsAndChoicesController.OptionsAndChoices(optionsParameters);

                //assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetOptionsAndChoices_Default_ReturnsNotNull()
        {
            // arrange
            var model = new OptionsAndChoices()
            {
                DataType = "scheme",
                Id = 12,
                Schemes = new List<Schemes>(),
            };

            var optionsParameters = new OptionsAndChoicesParameters()
            {
                Language = "en",
                SiteCode = SiteCode,
                PlotCode = PlotCode,
                SetId = 12,
                SetType = "scheme",
                PageMode = string.Empty
            };

            _substituteOptionsAndChoicesService.GetOptionsAndChoices(optionsParameters).ReturnsForAnyArgs(model);

            // act
            var result = _mhpOptionsAndChoicesController.OptionsAndChoicesList(optionsParameters);

            //assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetOptionsAndChoices_Default_ReturnsJsonFailure()
        {
            // arrange
            const string expectedStatus = "failure";
            var optionsParameters = new OptionsAndChoicesParameters()
            {
                Language = "en",
                SiteCode = SiteCode,
                PlotCode = PlotCode,
                SetId = 12,
                SetType = "scheme",
                PageMode = string.Empty
            };
            _substituteOptionsAndChoicesService
                .GetOptionsAndChoices(optionsParameters).ThrowsForAnyArgs(new Exception());

            // act
            var siteContext = MhpHelper.SetFakeContext();
            MhpHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _mhpOptionsAndChoicesController.OptionsAndChoicesList(optionsParameters);

                //assert
                Assert.Null(((JsonResponseModel<object>)result.Data).Data);
                Assert.Equal(expectedStatus, ((JsonResponseModel<object>)result.Data).Status);
            }
        }

        [Theory]
        [InlineData(Constants.OptionsAndChoices.DataTypeScheme)]
        [InlineData(Constants.OptionsAndChoices.DataTypeStyle)]
        public void PostOptionsAndChoices_Default_ReturnsNotNull(string type)
        {
            // arrange
            var bodyModel = new SetOptionAndChoices();

            var returnedModel = new AdminPlusStatus()
            {
                Success = true,
                Message = "success message"
            };
            var optionsParameters = new OptionsAndChoicesParameters()
            {
                Language = "en",
                SiteCode = SiteCode,
                PlotCode = PlotCode,
                SetId = 12,
                SetType = type,
                PageMode = string.Empty
            };

            if (type.Equals(Constants.OptionsAndChoices.DataTypeScheme))
            {
                bodyModel.CategoryId = 10;
                bodyModel.CategorySetId = 6;
                bodyModel.OptionId = 0;

                _substituteOptionsAndChoicesService
                    .SetAdminPlusOptionsAndChoicesScheme(bodyModel, optionsParameters, 0)
                    .ReturnsForAnyArgs(returnedModel);
            }
            else
            {
                bodyModel.StyleId = 13;
                bodyModel.StyleSetId = 7;
                _substituteOptionsAndChoicesService
                    .SetAdminPlusOptionsAndChoicesStyle(bodyModel, optionsParameters, 0)
                    .ReturnsForAnyArgs(returnedModel);
            }

            // act
            var result = _mhpOptionsAndChoicesController.OptionsAndChoicesList(bodyModel, optionsParameters);

            //assert
            Assert.NotNull(result);
        }

        [Fact]
        public void PostOptionsAndChoices_Default_ReturnsJsonFailure()
        {
            // arrange
            const string expectedStatus = "failure";
            _substituteOptionsAndChoicesService.SetAdminPlusOptionsAndChoicesStyle(Arg.Any<SetOptionAndChoices>(),
                    Arg.Any<OptionsAndChoicesParameters>(), Arg.Any<int>())
                .ThrowsForAnyArgs(new Exception());

            // act
            var siteContext = MhpHelper.SetFakeContext();
            MhpHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _mhpOptionsAndChoicesController.OptionsAndChoicesList(new SetOptionAndChoices(), new OptionsAndChoicesParameters());

                //assert
                Assert.Null(((JsonResponseModel<object>)result.Data).Data);
                Assert.Equal(expectedStatus, ((JsonResponseModel<object>)result.Data).Status);
            }
        }

        [Fact]
        public void Option_Default_ReturnsNotNull()
        {
            // arrange
            const int schemeId = 12;
            var model = new Scheme()
            {
                Id = schemeId,
                Description = "test",
                RoomTitle = "kitchen",
                Options = new List<Option>(),
                ShowInfoWithOptionsActive = true,
                ShowInfoSelected = false
            };

            var optionsParameters = new OptionsAndChoicesParameters()
            {
                Language = "en",
                SiteCode = SiteCode,
                PlotCode = PlotCode,
                SetId = 12,
                SetType = "scheme",
                PageMode = string.Empty
            };

            _substituteOptionsAndChoicesService.GetSchemeWithOptionsData(optionsParameters, schemeId.ToString()).ReturnsForAnyArgs(model);

            // act
            var result = _mhpOptionsAndChoicesController.Option(optionsParameters, schemeId.ToString());

            //assert
            Assert.NotNull(result);
        }

        [Fact]
        public void Option_Default_ReturnsJsonFailure()
        {
            // arrange
            const string expectedStatus = "failure";
            _substituteOptionsAndChoicesService.GetSchemeWithOptionsData(Arg.Any<OptionsAndChoicesParameters>(), Arg.Any<string>())
                .ThrowsForAnyArgs(new Exception());
            var optionsParameters = new OptionsAndChoicesParameters()
            {
                Language = "en",
                SiteCode = SiteCode,
                PlotCode = PlotCode,
                SetId = 12,
                SetType = "scheme",
                PageMode = string.Empty
            };
            // act
            var siteContext = MhpHelper.SetFakeContext();
            MhpHelper.SetDictionaryStructure(_db);
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _mhpOptionsAndChoicesController.Option(optionsParameters, "10");

                //assert
                Assert.Null(((JsonResponseModel<object>)result.Data).Data);
                Assert.Equal(expectedStatus, ((JsonResponseModel<object>)result.Data).Status);
            }
        }
    }
}
