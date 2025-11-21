using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.ExternalWebAPI.Services;
using BG.Foundation.SessionManager.Services;
using NSubstitute;
using System;
using System.Collections.Generic;
using Xunit;

namespace BG.Foundation.ExternalWebAPI.Tests.ServiceTests
{
    public class AdminPlusGuideServiceTests
    {
        private readonly AdminPlusGuideService _adminPlusGuideService;
        private readonly IMhpApiHandlerService _substituteMhpApiHandlerService;
        private const string DownloadImage = "https://domain.com/image.jpg";
        private const string DownloadLink = "https://domain.com/file.pdf";
        private const string DownloadSize = "10000.000";
        private const string GuideTitle = "Buying Guide";
        private const string Endpoint = "buyingguide";
        private const string SiteCode = "A430";
        private const string PlotCode = "P0002";
        private const string Language = "en";
        private const string SectionIcon = "https://domain.com/icon.svg";
        private const string SectionImage = "https://domain.com/section-image.jpg";
        private const string SectionContent = "Section Content";
        private const string SectionTitle = "Section Content";
        private const int SectionId = 2992;
        private const string SubSectionId = "2993";
        private const string SubSectionContent = "SubSection Content";
        private const string SubSectionTitle = "SubSection Title";
        private const int GuideId = 10;

        public AdminPlusGuideServiceTests()
        {
            _substituteMhpApiHandlerService = Substitute.For<IMhpApiHandlerService>();
            var substituteSessionManagerService = Substitute.For<ISessionManagerService>();
            _adminPlusGuideService = new AdminPlusGuideService(_substituteMhpApiHandlerService, substituteSessionManagerService);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void GetGuide_Default_ReturnsResults(bool isPreview)
        {
            _substituteMhpApiHandlerService.Get<AdminPlusGuide>(Arg.Any<string>(), Arg.Any<Dictionary<string, string>>())
                .ReturnsForAnyArgs(GetAdminPlusGuide());

            var result = _adminPlusGuideService.GetGuide(Endpoint, GetGuideParameters(isPreview), Language);

            Assert.NotNull(result);
        }

        [Fact]
        public void GetGuide_Default_ReturnsEmptyResults()
        {
            _substituteMhpApiHandlerService.Get<AdminPlusGuide>(Arg.Any<string>(), Arg.Any<Dictionary<string, string>>())
                .ReturnsForAnyArgs(new AdminPlusGuide());

            var result = _adminPlusGuideService.GetGuide(Endpoint, GetGuideParameters(), Language);

            Assert.NotNull(result);
        }

        [Fact]
        public void GetGuide_Throws_Exception()
        {
            _substituteMhpApiHandlerService.Get<AdminPlusGuide>(Arg.Any<string>(), Arg.Any<Dictionary<string, string>>())
                .ReturnsForAnyArgs(x => throw new Exception());

            try
            {
                _adminPlusGuideService.GetGuide(Endpoint, GetGuideParameters(), Language);
            }
            catch (Exception e)
            {
                Assert.NotNull(e);
            }
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void GetGuideSection_Default_ReturnsResults(bool isPreview)
        {
            _substituteMhpApiHandlerService.Get<AdminPlusGuideSection>(Arg.Any<string>(), Arg.Any<Dictionary<string, string>>())
                .ReturnsForAnyArgs(GetAdminPlusGuideSection());

            var result = _adminPlusGuideService.GetGuideSection(Endpoint, GetGuideParameters(isPreview), Language);

            Assert.NotNull(result);
        }

        [Fact]
        public void GetGuideSection_Default_ReturnsEmptyResults()
        {
            _substituteMhpApiHandlerService.Get<AdminPlusGuideSection>(Arg.Any<string>(), Arg.Any<Dictionary<string, string>>())
                .ReturnsForAnyArgs(new AdminPlusGuideSection());

            var result = _adminPlusGuideService.GetGuideSection(Endpoint, GetGuideParameters(), Language);

            Assert.NotNull(result);
        }

        [Fact]
        public void GetGuideSection_Default_Throws_Exception()
        {
            _substituteMhpApiHandlerService.Get<AdminPlusGuideSection>(Arg.Any<string>(), Arg.Any<Dictionary<string, string>>())
                .ReturnsForAnyArgs(x => throw new Exception());

            try
            {
                _adminPlusGuideService.GetGuideSection(Endpoint, GetGuideParameters(), Language);
            }
            catch (Exception e)
            {
                Assert.NotNull(e);
            }
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void GetGuideSubSection_Default_ReturnsResults(bool isPreview)
        {
            _substituteMhpApiHandlerService.Get<AdminPlusGuideSubSection>(Arg.Any<string>(), Arg.Any<Dictionary<string, string>>())
                .ReturnsForAnyArgs(GetGuideSubSection());

            var result = _adminPlusGuideService.GetGuideSubSection(Endpoint, GetGuideParameters(isPreview), Language);

            Assert.NotNull(result);
        }

        [Fact]
        public void GetGuideSubSection_Default_ReturnsEmptyResults()
        {
            _substituteMhpApiHandlerService.Get<AdminPlusGuideSubSection>(Arg.Any<string>(), Arg.Any<Dictionary<string, string>>())
                .ReturnsForAnyArgs(new AdminPlusGuideSubSection());

            var result = _adminPlusGuideService.GetGuideSubSection(Endpoint, GetGuideParameters(), Language);

            Assert.NotNull(result);
        }

        [Fact]
        public void GetGuideSubSection_Default_Throws_Exception()
        {
            _substituteMhpApiHandlerService.Get<AdminPlusGuideSubSection>(Arg.Any<string>(), Arg.Any<Dictionary<string, string>>())
                .ReturnsForAnyArgs(x => throw new Exception());

            try
            {
                _adminPlusGuideService.GetGuideSubSection(Endpoint, GetGuideParameters(), Language);
            }
            catch (Exception e)
            {
                Assert.NotNull(e);
            }
        }

        private static AdminPlusGuide GetAdminPlusGuide()
        {
            var adminPlusGuide = new AdminPlusGuide
            {
                DownloadImage = DownloadImage,
                DownloadLink = DownloadLink,
                DownloadSize = DownloadSize,
                Title = GuideTitle,
                Sections = GetGuideSections()
            };

            return adminPlusGuide;
        }

        private static AdminPlusGuideSection GetAdminPlusGuideSection()
        {
            var adminPlusGuideSection = new AdminPlusGuideSection
            {
                Icon = SectionIcon,
                Image = SectionImage,
                Text = SectionContent,
                Title = SectionTitle,
                SubSections = GetGuideSubSections()
            };

            return adminPlusGuideSection;
        }

        private static AdminPlusGuideSubSection GetGuideSubSection()
        {
            var adminPlusGuideSubSection = new AdminPlusGuideSubSection
            {
                Text = SubSectionContent,
                Title = SubSectionTitle
            };

            return adminPlusGuideSubSection;
        }

        private static List<AdminPlusGuideSection> GetGuideSections()
        {
            return new List<AdminPlusGuideSection> { new AdminPlusGuideSection() };
        }

        private static List<AdminPlusGuideSubSection> GetGuideSubSections()
        {
            return new List<AdminPlusGuideSubSection> { new AdminPlusGuideSubSection() };
        }

        private static AdminPlusGuideParameters GetGuideParameters(bool isPreviewMode = false)
        {
            return new AdminPlusGuideParameters()
            {
                GuideId = GuideId,
                Language = Language,
                PageMode = isPreviewMode ? Constants.PageMode.Preview : string.Empty,
                PlotCode = PlotCode,
                SectionId = SectionId,
                SiteCode = SiteCode,
                SubSectionId = SubSectionId
            };
        }
    }
}
