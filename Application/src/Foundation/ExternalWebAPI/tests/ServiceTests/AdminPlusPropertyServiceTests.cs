using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.ExternalWebAPI.Services;
using BG.Foundation.ExternalWebAPI.Tests.Helpers;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using System;
using System.Collections.Generic;
using Xunit;

namespace BG.Foundation.ExternalWebAPI.Tests.ServiceTests
{
    public class AdminPlusPropertyServiceTests
    {
        private readonly AdminPlusPropertyService _adminPlusPropertyService;
        private readonly IMhpApiHandlerService _substituteMhpApiHandlerService;

        public AdminPlusPropertyServiceTests()
        {
            _substituteMhpApiHandlerService = Substitute.For<IMhpApiHandlerService>();
            _adminPlusPropertyService = new AdminPlusPropertyService(_substituteMhpApiHandlerService);
        }

        [Fact]
        public void GetAdminPlusProperty_Default_ReturnsResults()
        {
            // arrange
            var mockedData = ExternalWebApiHelper.MockedAdminPlusProperty("reserved");
            _substituteMhpApiHandlerService.Get<AdminPlusProperty>(Arg.Any<string>(), Arg.Any<Dictionary<string, string>>())
                .ReturnsForAnyArgs(mockedData);
            // act
            var result = _adminPlusPropertyService.GetAdminPlusProperty("investor1@gmail.com", "A430", "P0002", "reserved");

            // assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetAdminPlusProperty_Default_ReturnsNull()
        {
            // arrange
            _substituteMhpApiHandlerService.Get<AdminPlusProperty>(Arg.Any<string>(), Arg.Any<Dictionary<string, string>>())
                .ThrowsForAnyArgs(new Exception());

            // act
            var result = _adminPlusPropertyService.GetAdminPlusProperty("investor1@gmail.com", "A430", "P0002", "reserved");

            // assert
            Assert.Null(result.PlotCode);
            Assert.Null(result.SiteCode);
            Assert.Empty(result.FillingCabinet);
        }

        [Fact]
        public void GetAdminPlusUserProperties_Default_ReturnsValue()
        {
            const string emailAddress = "test@test.com";
            var expectedValues = new List<AdminPlusProperty>
            {
                new AdminPlusProperty
                {
                    Action = true,
                    BuyingGuide = false,
                    FillingCabinet = new List<AdminPlusFilingCabinet>
                        {new AdminPlusFilingCabinet {Documents = new List<AdminPlusDocument>()}},
                    LanguageCode = "zh-CN",
                    LivingGuide = true,
                    OptionsAndChoices = true,
                    SiteCode = "D001",
                    PlotCode = "P0001"
                }
            };

            _substituteMhpApiHandlerService
                .Get<List<AdminPlusProperty>>(Arg.Any<string>(), Arg.Any<Dictionary<string, string>>())
                .ReturnsForAnyArgs(expectedValues);

            var result = _adminPlusPropertyService.GetAdminPlusUserProperties(emailAddress);

            Assert.NotEmpty(result);
            Assert.Equal(expectedValues, result);
        }

        [Fact]
        public void GetAdminPlusUserProperties_Default_ReturnsEmpty()
        {
            const string emailAddress = "test@test.com";

            _substituteMhpApiHandlerService
                .Get<List<AdminPlusProperty>>(Arg.Any<string>(), Arg.Any<Dictionary<string, string>>())
                .ThrowsForAnyArgs(new Exception());

            var result = _adminPlusPropertyService.GetAdminPlusUserProperties(emailAddress);

            Assert.Empty(result);
        }
    }
}
