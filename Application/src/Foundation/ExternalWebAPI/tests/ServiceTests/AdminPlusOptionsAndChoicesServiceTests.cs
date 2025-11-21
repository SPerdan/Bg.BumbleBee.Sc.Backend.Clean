using System;
using System.Collections.Generic;
using System.Linq;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.OptionsAndChoices;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.OptionsAndChoices.PostModels;
using BG.Foundation.ExternalWebAPI.Services;
using BG.Foundation.ExternalWebAPI.Tests.Helpers;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Xunit;

namespace BG.Foundation.ExternalWebAPI.Tests.ServiceTests
{
    public class AdminPlusOptionsAndChoicesServiceTests
    {
        private readonly AdminPlusOptionsAndChoicesService _adminPlusOptionsAndChoicesService;
        private readonly IMhpApiHandlerService _substituteMhpApiHandlerService;
        private const string UserEmail = "investor1@gmail.com";
        private const string SiteCode = "A430";
        private const string PlotCode = "P0002";
        private const string Language = "en";
        private const string SchemeId = "121";
        private const string Path = "/apiPath";
        private const string PreviewPath = "/apiPath/preview";

        public AdminPlusOptionsAndChoicesServiceTests()
        {
            _substituteMhpApiHandlerService = Substitute.For<IMhpApiHandlerService>();
            _adminPlusOptionsAndChoicesService = new AdminPlusOptionsAndChoicesService(_substituteMhpApiHandlerService);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void GetOptionsAndChoices_Default_ReturnsResults(bool isPreview)
        {
            var mockedData = ExternalWebApiHelper.MockedAdminPlusOptionsAndChoices();

            _substituteMhpApiHandlerService
                .Get<AdminPlusOptionsAndChoices>(Arg.Any<string>(), Arg.Any<Dictionary<string, string>>())
                .ReturnsForAnyArgs(mockedData);

            var result = _adminPlusOptionsAndChoicesService.GetOptionsAndChoices(UserEmail, GetOptionsAndChoicesParameters(isPreview));

            // assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetOptionsAndChoices_Default_ReturnsNull()
        {
            // arrange
            _substituteMhpApiHandlerService.Get<AdminPlusOptionsAndChoices>(Arg.Any<string>(), Arg.Any<Dictionary<string, string>>())
                .ThrowsForAnyArgs(new Exception());

            // act
            var result = _adminPlusOptionsAndChoicesService.GetOptionsAndChoices(UserEmail, GetOptionsAndChoicesParameters());

            // assert
            Assert.Null(result.Success);
            Assert.Equal(0, result.Id);
            Assert.Empty(result.Categories);
            Assert.Empty(result.Styles);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void GetOption_Default_ReturnsResults(bool isPreview)
        {
            var mockedData = ExternalWebApiHelper.MockedAdminPlusCategories().FirstOrDefault();

            _substituteMhpApiHandlerService
                .Get<AdminPlusCategory>(Arg.Any<string>(), Arg.Any<Dictionary<string, string>>())
                .ReturnsForAnyArgs(mockedData);

            var result = _adminPlusOptionsAndChoicesService.GetOption(UserEmail, GetOptionsAndChoicesParameters(isPreview), SchemeId);

            // assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetOption_Default_ReturnsNull()
        {
            // arrange
            _substituteMhpApiHandlerService.Get<AdminPlusCategory>(Arg.Any<string>(), Arg.Any<Dictionary<string, string>>())
                .ThrowsForAnyArgs(new Exception());

            // act
            var result = _adminPlusOptionsAndChoicesService.GetOption(UserEmail, GetOptionsAndChoicesParameters(), SchemeId);

            // assert
            Assert.Null(result.Success);
            Assert.Equal(0, result.Id);
        }

        [Theory]
        [InlineData(true, true)]
        [InlineData(true, false)]
        [InlineData(false, false)]
        public void SetOptionsAndChoicesStyle_Default_ReturnsResults(bool isPreviewMode, bool isConfirmedInPreviewMode)
        {
            var statusMock = new AdminPlusStatus()
            {
                Message = "OptionsUpdated",
                Success = true
            };
            AdminPlusStatus result;

            if (isPreviewMode && isConfirmedInPreviewMode)
            {
                var setStyle = new PreviewAdminPlusSetStyle();

                _substituteMhpApiHandlerService.PostToAdminPlus<PreviewAdminPlusSetStyle>(PreviewPath, null)
                    .ReturnsForAnyArgs(statusMock);

                result = _adminPlusOptionsAndChoicesService.SetOptionsAndChoicesStyle(null, setStyle, true, true);
            }
            else
            {
                var setStyle = new AdminPlusSetStyle();
                _substituteMhpApiHandlerService.PostToAdminPlus<AdminPlusSetStyle>(isPreviewMode ? PreviewPath : Path, null)
                    .ReturnsForAnyArgs(statusMock);
                result = _adminPlusOptionsAndChoicesService.SetOptionsAndChoicesStyle(setStyle, null, isPreviewMode, isConfirmedInPreviewMode);
            }

            Assert.True(result.Success);
        }

        [Fact]
        public void SetOptionsAndChoicesStyle_Default_ReturnsNull()
        {
            // arrange
            _substituteMhpApiHandlerService.PostToAdminPlus<AdminPlusSetStyle>(Path, null)
                .ThrowsForAnyArgs(new Exception());

            var setStyle = new AdminPlusSetStyle();
            // act
            var result = _adminPlusOptionsAndChoicesService.SetOptionsAndChoicesStyle(setStyle, null, false, false);

            // assert
            Assert.Null(result.Success);
        }

        [Theory]
        [InlineData(true, true)]
        [InlineData(true, false)]
        [InlineData(false, false)]
        public void SetOptionsAndChoicesScheme_Default_ReturnsResults(bool isPreviewMode, bool isConfirmedInPreviewMode)
        {
            var status = new AdminPlusStatus()
            {
                Message = "Error",
                Success = false
            };
            AdminPlusStatus result;

            if (isPreviewMode && isConfirmedInPreviewMode)
            {
                var setScheme = new PreviewAdminPlusSetScheme();
                _substituteMhpApiHandlerService.PostToAdminPlus<PreviewAdminPlusSetScheme>(PreviewPath, null)
                    .ReturnsForAnyArgs(status);
                result = _adminPlusOptionsAndChoicesService.SetOptionsAndChoicesScheme(null, setScheme, true, true);
            }
            else
            {
                var setScheme = new AdminPlusSetScheme();

                _substituteMhpApiHandlerService.PostToAdminPlus<AdminPlusSetScheme>(isPreviewMode ? PreviewPath : Path, null)
                    .ReturnsForAnyArgs(status);

                result = _adminPlusOptionsAndChoicesService.SetOptionsAndChoicesScheme(setScheme, null, isPreviewMode, isConfirmedInPreviewMode);
            }

            Assert.False(result.Success);
        }

        [Fact]
        public void SetOptionsAndChoicesScheme_Default_ReturnsNull()
        {
            // arrange
            _substituteMhpApiHandlerService.PostToAdminPlus<AdminPlusSetScheme>(Path, null)
                .ThrowsForAnyArgs(new Exception());

            var setScheme = new AdminPlusSetScheme();
            // act
            var result = _adminPlusOptionsAndChoicesService.SetOptionsAndChoicesScheme(setScheme, null, false, false);

            // assert
            Assert.Null(result.Success);
        }

        private static OptionsAndChoicesParameters GetOptionsAndChoicesParameters(bool previewMode = false)
        {
            return new OptionsAndChoicesParameters
            {
                Language = Language,
                PageMode = previewMode ? Constants.PageMode.Preview : string.Empty,
                PlotCode = PlotCode,
                SiteCode = SiteCode,
                SetType = "scheme",
                SetId = 10
            };
        }
    }
}
