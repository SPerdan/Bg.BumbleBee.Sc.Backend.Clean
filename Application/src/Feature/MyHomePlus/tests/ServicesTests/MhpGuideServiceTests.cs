using BG.Feature.MyHomePlus.Models.Guide;
using BG.Feature.MyHomePlus.Repositories;
using BG.Feature.MyHomePlus.Services;
using BG.Feature.MyHomePlus.Tests.Helpers;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.ExternalWebAPI.Services;
using NSubstitute;
using Sitecore.Sites;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BG.Feature.MyHomePlus.Tests.ServicesTests
{
    public class MhpGuideServiceTests 
    {
        private readonly IMhpRepository _mhpRepository;
        private readonly IAdminPlusGuideService _adminPlusGuideService;
        private readonly MhpGuideService _guideService;
        private readonly IDictionaryExtensions _dictionaryExtensions;
        private readonly string _endpoint = "buyingGuide";
        private readonly string _siteCode = "D001";
        private readonly string _plotCode = "P0001";
        private readonly string _language = "en";
        private readonly string _rootPath = "/sitecore/content/BGTenant/GroupWebsite";
        private readonly int _sectionId = 2992;
        private readonly string _subSectionId = "2993";

        public MhpGuideServiceTests()
        {
            _mhpRepository = Substitute.For<IMhpRepository>();
            _adminPlusGuideService = Substitute.For<IAdminPlusGuideService>();
            _dictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            _guideService = new MhpGuideService(_mhpRepository, _adminPlusGuideService, _dictionaryExtensions);
        }

        [Fact]
        public void GetGuide_Returns_EmptyValues()
        {
            _mhpRepository.GetGuide().Returns(new GuideModel());
            _adminPlusGuideService.GetGuide(_endpoint, new AdminPlusGuideParameters(), _language).Returns(new AdminPlusGuide());

            using (new SiteContextSwitcher(MhpHelper.SetFakeContext("en", _rootPath)))
            {
                var guide = _guideService.GetGuide(_endpoint, new AdminPlusGuideParameters()
                {
                    PlotCode = _plotCode,
                    SiteCode = _siteCode,
                    GuideId = 10,
                    Language = _language,
                    PageMode = "",
                    SectionId = _sectionId,
                    SubSectionId = _subSectionId
                });

                Assert.NotNull(guide);
                Assert.Null(guide.GuideSections);
                Assert.Null(guide.DownloadImage);
                Assert.Null(guide.DownloadLink);
                Assert.Null(guide.Title);
            }
        }

        [Fact]
        public void GetGuide_PlotCode_IsNull()
        {
            _mhpRepository.GetGuide().Returns(GetModel());
            _adminPlusGuideService.GetGuide(_endpoint, new AdminPlusGuideParameters(), _language).Returns(GetAdminPlusGuide());

            using (new SiteContextSwitcher(MhpHelper.SetFakeContext("en", _rootPath)))
            {
                var guide = _guideService.GetGuide(_endpoint, new AdminPlusGuideParameters());

                Assert.Null(guide);
            }
        }

        [Fact]
        public void GetGuide_Repository_Returns_Null()
        {
            _mhpRepository.GetGuide().Returns(x => null);
            _adminPlusGuideService.GetGuide(_endpoint, new AdminPlusGuideParameters(), _language).Returns(GetAdminPlusGuide());

            using (new SiteContextSwitcher(MhpHelper.SetFakeContext("en", _rootPath)))
            {
                var guide = _guideService.GetGuide(_endpoint, new AdminPlusGuideParameters()
                {
                    SiteCode = _siteCode,
                    PlotCode = _plotCode
                });

                Assert.Null(guide);
            }
        }

        [Fact]
        public void GetGuide_InExperienceEditor_Returns_Value()
        {
            _mhpRepository.GetGuide().Returns(GetModel());
            _adminPlusGuideService.GetGuide(_endpoint, new AdminPlusGuideParameters(), _language).Returns(GetAdminPlusGuide());

            using (new SiteContextSwitcher(MhpHelper.SetFakeContext("en", _rootPath, true)))
            {
                Sitecore.Context.Site.SetDisplayMode(DisplayMode.Edit, DisplayModeDuration.Remember);
                var guide = _guideService.GetGuide(_endpoint, new AdminPlusGuideParameters()
                {
                    SiteCode = _siteCode,
                    PlotCode = _plotCode
                });

                Assert.NotNull(guide);
                Assert.Equal(guide.SiteCode, _siteCode);
                Assert.Equal(guide.PlotCode, _plotCode);
                Assert.Empty(guide.GuideSections);
                Assert.NotNull(guide.DownloadImage);
                Assert.NotNull(guide.DownloadLink);
            }
        }

        [Fact]
        public void GetGuide_AdminPlus_Returns_Null()
        {
            _mhpRepository.GetGuide().Returns(new GuideModel());
            _adminPlusGuideService.GetGuide(_endpoint, new AdminPlusGuideParameters(), _language).Returns(x => null);

            using (new SiteContextSwitcher(MhpHelper.SetFakeContext("en", _rootPath)))
            {
                var guide = _guideService.GetGuide(_endpoint, new AdminPlusGuideParameters()
                {
                    SiteCode = _siteCode,
                    PlotCode = _plotCode
                });

                Assert.NotNull(guide);
                Assert.Equal(guide.SiteCode, _siteCode);
                Assert.Equal(guide.PlotCode, _plotCode);
                Assert.Null(guide.DownloadImage);
                Assert.Null(guide.DownloadLink);
                Assert.Null(guide.DownloadSize);
            }
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void GetGuide_SectionId_ReturnsValues(bool isSectionIdNull)
        {
            var adminPlusGuideParameters = new AdminPlusGuideParameters()
            {
                SiteCode = _siteCode,
                PlotCode = _plotCode,
                Language = _language,
                PageMode = "",
                GuideId = 10,
                SectionId = isSectionIdNull ? (int?)null : _sectionId
            };

            _mhpRepository.GetGuide().Returns(new GuideModel());
            _adminPlusGuideService.GetGuide(_endpoint, adminPlusGuideParameters, _language)
                .ReturnsForAnyArgs(GetAdminPlusGuide(true));

            using (new SiteContextSwitcher(MhpHelper.SetFakeContext("en", _rootPath)))
            {
                var guide = _guideService.GetGuide(_endpoint, adminPlusGuideParameters);

                Assert.NotNull(guide);
                Assert.Equal(guide.SiteCode, _siteCode);
                Assert.Equal(guide.PlotCode, _plotCode);
            }
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void GetGuide_Section_IsActive(bool isAnySectionAvailable)
        {
            _mhpRepository.GetGuide().Returns(new GuideModel());

            _adminPlusGuideService.GetGuide(_endpoint, new AdminPlusGuideParameters(), _language)
                .ReturnsForAnyArgs(isAnySectionAvailable
                    ? GetAdminPlusGuide(true, _sectionId.ToString())
                    : new AdminPlusGuide());

            using (new SiteContextSwitcher(MhpHelper.SetFakeContext("en", _rootPath)))
            {
                var guide = _guideService.GetGuide(_endpoint, new AdminPlusGuideParameters()
                {
                    SiteCode = _siteCode,
                    PlotCode = _plotCode
                });
                Assert.NotNull(guide);

                if (isAnySectionAvailable)
                {
                    Assert.NotNull(guide.GuideSections);
                    Assert.True(guide.GuideSections.Any());
                    var section = guide.GuideSections.FirstOrDefault(x => x.Id == _sectionId.ToString());
                    Assert.NotNull(section);
                    Assert.True(section.IsActive);
                }
                else
                {
                    Assert.Null(guide.GuideSections);
                }
            }
        }

        [Fact]
        public void GetGuide_FirstSection_IsActive()
        {
            _mhpRepository.GetGuide().Returns(GetModel());
            _adminPlusGuideService.GetGuide(_endpoint, new AdminPlusGuideParameters(), _language)
                .ReturnsForAnyArgs(GetAdminPlusGuide(true, _sectionId.ToString()));

            using (new SiteContextSwitcher(MhpHelper.SetFakeContext("en", _rootPath)))
            {
                var guide = _guideService.GetGuide(_endpoint, new AdminPlusGuideParameters
                {
                    SiteCode = _siteCode,
                    PlotCode = _plotCode
                });

                Assert.NotNull(guide);
                Assert.NotNull(guide.GuideSections);
                Assert.True(guide.GuideSections.Any());
                var section = guide.GuideSections.First();

                Assert.NotNull(section);
                Assert.True(section.IsActive);
            }
        }

        [Fact]
        public void GetGuide_FirstSection_AutoSetActive()
        {
            _mhpRepository.GetGuide().Returns(GetModel());
            _adminPlusGuideService.GetGuide(_endpoint, new AdminPlusGuideParameters(), _language)
                .ReturnsForAnyArgs(GetAdminPlusGuide(true, _sectionId + "_invalidSectionId"));

            using (new SiteContextSwitcher(MhpHelper.SetFakeContext("en", _rootPath)))
            {
                var guide = _guideService.GetGuide(_endpoint, new AdminPlusGuideParameters
                {
                    SiteCode = _siteCode,
                    PlotCode = _plotCode

                });

                Assert.NotNull(guide);
                Assert.NotNull(guide.GuideSections);
                Assert.True(guide.GuideSections.Any());
                var section = guide.GuideSections.First();

                Assert.NotNull(section);
                Assert.True(section.IsActive);
            }
        }

        [Fact]
        public void GetGuideSection_Default_ReturnsValue()
        {
            var model = new AdminPlusGuideSection()
            {
                Success = true,
                Message = "success message"
            };
            _adminPlusGuideService.GetGuideSection(_endpoint, new AdminPlusGuideParameters(), _language)
                .ReturnsForAnyArgs(model);

            using (new SiteContextSwitcher(MhpHelper.SetFakeContext("en", _rootPath)))
            {
                var guideSection = _guideService.GetGuideSection(_endpoint, new AdminPlusGuideParameters());
                Assert.NotNull(guideSection);
            }
        }

        [Fact]
        public void GetGuideSection_PageModeNotNormal_ReturnsNullModel()
        {
            using (new SiteContextSwitcher(MhpHelper.SetFakeContext("en", "", true)))
            {
                Sitecore.Context.Site.SetDisplayMode(DisplayMode.Edit, DisplayModeDuration.Remember);
                var guide = _guideService.GetGuideSection(_endpoint, new AdminPlusGuideParameters());

                Assert.Null(guide.Id);
                Assert.False(guide.IsActive);
            }
        }

        [Fact]
        public void GetGuideSection_SuccessFalse_ReturnsMessage()
        {
            var model = new AdminPlusGuideSection()
            {
                Success = false,
                Message = "test error"
            };
            _adminPlusGuideService.GetGuideSection(_endpoint, new AdminPlusGuideParameters(), _language).Returns(model);

            _dictionaryExtensions.Dictionary("/ErrorReceivingJson",
                    "Data could not be loaded. Please refresh your page or try again later.").ReturnsForAnyArgs(model.Message);

            using (new SiteContextSwitcher(MhpHelper.SetFakeContext("en", _rootPath)))
            {
                var guideSection = _guideService.GetGuideSection(_endpoint, new AdminPlusGuideParameters());
                Assert.False(guideSection.Success);
                Assert.Equal(guideSection.Message, model.Message);
            }
        }

        [Fact]
        public void GetSubSection_Default_ReturnsValue()
        {
            var model = new AdminPlusGuideSubSection()
            {
                Success = true,
                Message = "success message"
            };
            _adminPlusGuideService.GetGuideSubSection(_endpoint, new AdminPlusGuideParameters(), _language)
                .ReturnsForAnyArgs(model);

            using (new SiteContextSwitcher(MhpHelper.SetFakeContext("en", _rootPath)))
            {
                var guideSubSection = _guideService.GetGuideSubSection(_endpoint, new AdminPlusGuideParameters());
                Assert.NotNull(guideSubSection);
            }
        }

        [Fact]
        public void GetGuideSubSection_PageModeNotNormal_ReturnsNullModel()
        {
            using (new SiteContextSwitcher(MhpHelper.SetFakeContext("en", "", true)))
            {
                Sitecore.Context.Site.SetDisplayMode(DisplayMode.Edit, DisplayModeDuration.Remember);
                var guideSubSection = _guideService.GetGuideSubSection(_endpoint, new AdminPlusGuideParameters());

                Assert.Null(guideSubSection.Id);
            }
        }

        [Fact]
        public void GetSubSection_SuccessFalse_ReturnsMessage()
        {
            var model = new AdminPlusGuideSubSection()
            {
                Success = false,
                Message = "test error"
            };
            _adminPlusGuideService.GetGuideSubSection(_endpoint, new AdminPlusGuideParameters(), _language)
                .Returns(model);

            _dictionaryExtensions.Dictionary("/ErrorReceivingJson",
                    "Data could not be loaded. Please refresh your page or try again later.")
                .ReturnsForAnyArgs(model.Message);

            using (new SiteContextSwitcher(MhpHelper.SetFakeContext("en", _rootPath)))
            {
                var guideSubSection = _guideService.GetGuideSubSection(_endpoint, new AdminPlusGuideParameters());
                Assert.False(guideSubSection.Success);
                Assert.Equal(guideSubSection.Message, model.Message);
            }
        }

        private static AdminPlusGuide GetAdminPlusGuide(bool includeSections = false, string sectionId = "sectionId")
        {
            var adminPlusGuide = new AdminPlusGuide();

            if (includeSections)
            {
                adminPlusGuide.Sections = new List<AdminPlusGuideSection>
                {
                    new AdminPlusGuideSection() {Id = sectionId}
                };
            }

            return adminPlusGuide;
        }

        private GuideModel GetModel()
        {
            var guideModel = new GuideModel()
            {
                DownloadImage = "someimageurl",
                DownloadLink = "somedownloadlink",
                DownloadSectionHeadingLabel = "label",
                DownloadSize = "10",
                DownloadTooltip = "tooltip",
                GuideSections = new List<AdminPlusGuideSection>(),
                Message = "success",
                PlotCode = _plotCode,
                SiteCode = _siteCode
            };

            return guideModel;
        }
    }
}
