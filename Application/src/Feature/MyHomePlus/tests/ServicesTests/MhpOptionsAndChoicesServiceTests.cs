using BG.Feature.MyHomePlus.Models.OptionsAndChoices;
using BG.Feature.MyHomePlus.Repositories;
using BG.Feature.MyHomePlus.Services;
using BG.Foundation.Common.Services;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.OptionsAndChoices;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels.OptionsAndChoices.PostModels;
using BG.Foundation.ExternalWebAPI.Services;
using NSubstitute;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using Xunit;

namespace BG.Feature.MyHomePlus.Tests.ServicesTests
{
    public class MhpOptionsAndChoicesServiceTests : IDisposable
    {
        private readonly Db _db;
        private readonly IDictionaryExtensions _substituteDictionaryExtensions;
        private readonly IAdminPlusOptionsAndChoicesService _substituteAdminPlusOptionsAndChoicesService;
        private readonly IMhpDevelopmentService _substituteMhpDevelopmentService;
        private readonly IMhpRepository _substituteMhpRepository;
        private readonly MhpOptionsAndChoicesService _mhpOptionsAndChoicesService;
        private const string PropertySiteCode = "D001";
        private const string PropertyPlotCode = "P0001";
        private const string Language = "en";
        private const int SchemeId = 12;
        private const string UserEmail = "a@a.com";

        public MhpOptionsAndChoicesServiceTests()
        {
            _db = new Db();
            _substituteDictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            _substituteAdminPlusOptionsAndChoicesService = Substitute.For<IAdminPlusOptionsAndChoicesService>();
            _substituteMhpDevelopmentService = Substitute.For<IMhpDevelopmentService>();
            _substituteMhpRepository = Substitute.For<IMhpRepository>();

            _mhpOptionsAndChoicesService = new MhpOptionsAndChoicesService(_substituteMhpRepository, _substituteDictionaryExtensions,
                _substituteAdminPlusOptionsAndChoicesService, _substituteMhpDevelopmentService);

            _db.Configuration.Settings[Constants.OptionsAndChoices.OptionsAndChoicesApiPath] = "api/optionsandchoices";
            _db.Configuration.Settings[Constants.OptionsAndChoices.OptionApiPath] = "api/optionsandchoices/option";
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

        [Fact]
        public void GetOptionsAndChoicesInfo_Default_ReturnsNotNull()
        {
            //arrange
            var qs = $"{PropertySiteCode}&{PropertyPlotCode}";
            SetFakeHttpContext(qs);
            var optionsItem = GetOptionItemWithFields(_db);
            var siteContext = SetFakeContext("en");
            var parameters = new OptionsAndChoicesParameters()
            {
                Language = Language,
                PageMode = "",
                PlotCode = PropertyPlotCode,
                SiteCode = PropertySiteCode,
                SetId = 10,
                SetType = "scheme"
            };

            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = optionsItem;
                Context.Site.SetDisplayMode(DisplayMode.Normal, DisplayModeDuration.Remember);
                Assert.True(!Context.PageMode.IsExperienceEditor);

                // act
                var result = _mhpOptionsAndChoicesService.GetOptionsAndChoicesInfo(parameters);

                // assert
                Assert.NotNull(result);
            }
        }

        [Theory]
        [InlineData(true, true)]
        [InlineData(false, false)]
        public void GetOptionsAndChoices_Default_ReturnsNotNull(bool isScheme, bool isPreviewMode)
        {
            //arrange
            var status = isScheme ? 1 : 0;
            var adminPlusOptions = GetAdminPlusOptionsAndChoices(status, isScheme);
            var parameters = new OptionsAndChoicesParameters()
            {
                Language = Language,
                PageMode = isPreviewMode ? Constants.PageMode.PreviewPageMode : "",
                PlotCode = PropertyPlotCode,
                SiteCode = PropertySiteCode,
                SetId = 10,
                SetType = "scheme"
            };

            _substituteMhpRepository.GetUserEmail().ReturnsForAnyArgs(UserEmail);
            _substituteAdminPlusOptionsAndChoicesService.GetOptionsAndChoices(UserEmail, parameters)
                .ReturnsForAnyArgs(adminPlusOptions);

            _substituteDictionaryExtensions.Dictionary("/MhpOptionsAndChoices/Buttons/View", "View").ReturnsForAnyArgs("View this");
            _substituteDictionaryExtensions.Dictionary("/MhpOptionsAndChoices/Buttons/Edit", "Edit").ReturnsForAnyArgs("Edit this");
            _substituteDictionaryExtensions.Dictionary("/MhpOptionsAndChoices/Buttons/Tooltips/ViewOptions", "View options").ReturnsForAnyArgs("View options");
            _substituteDictionaryExtensions.Dictionary("/MhpOptionsAndChoices/Buttons/Tooltips/EditOptions", "Edit options").ReturnsForAnyArgs("Edit options");

            //act
            var result = _mhpOptionsAndChoicesService.GetOptionsAndChoices(parameters);

            //assert
            Assert.NotNull(result);
            if (isScheme)
            {
                Assert.NotEmpty(result.Schemes);
                Assert.Empty(result.Styles);
            }
            else
            {
                Assert.NotEmpty(result.Styles);
                Assert.Empty(result.Schemes);
            }
        }

        [Fact]
        public void GetOptionsAndChoices_Default_ReturnsFailure()
        {
            //arrange
            var adminPlusOptions = GetAdminPlusOptionsAndChoices(1, true, false, "error");
            var parameters = new OptionsAndChoicesParameters()
            {
                Language = Language,
                PageMode = "",
                PlotCode = PropertyPlotCode,
                SiteCode = PropertySiteCode,
                SetId = 10,
                SetType = "scheme"
            };
            _substituteMhpRepository.GetUserEmail().ReturnsForAnyArgs(UserEmail);
            _substituteAdminPlusOptionsAndChoicesService.GetOptionsAndChoices(UserEmail, parameters)
                .ReturnsForAnyArgs(adminPlusOptions);

            _substituteDictionaryExtensions.Dictionary("/ErrorReceivingJson",
                "Data could not be loaded. Please refresh your page or try again later.").ReturnsForAnyArgs("error");

            //act
            var result = _mhpOptionsAndChoicesService.GetOptionsAndChoices(parameters);

            //assert
            Assert.NotNull(result);
            Assert.False(result.Success);
            Assert.Equal("error", result.Message);
        }

        [Theory]
        [InlineData(0, true)]
        [InlineData(1, false)]
        public void GetSchemeWithOptionsData_Default_ReturnsNotNull(int statusPassed, bool isPreviewMode)
        {
            //arrange
            _substituteMhpRepository.GetUserEmail().ReturnsForAnyArgs(UserEmail);
            const int schemeId = 10;
            var parameters = new OptionsAndChoicesParameters()
            {
                Language = Language,
                PageMode = isPreviewMode ? Constants.PageMode.PreviewPageMode : "",
                PlotCode = PropertyPlotCode,
                SiteCode = PropertySiteCode,
                SetId = schemeId,
                SetType = "scheme"
            };
            var scheme = GetAdminPlusCategories(statusPassed).FirstOrDefault();
            _substituteAdminPlusOptionsAndChoicesService.GetOption(UserEmail, parameters, schemeId.ToString()).ReturnsForAnyArgs(scheme);

            var optionsPage = GetOptionItemWithFields(_db);
            _substituteMhpRepository.GetMhpDynamicPage("").ReturnsForAnyArgs(optionsPage);

            //act
            var result = _mhpOptionsAndChoicesService.GetSchemeWithOptionsData(parameters, schemeId.ToString());

            //assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetSchemeWithOptionsData_Default_ReturnsFailure()
        {
            //arrange
            _substituteMhpRepository.GetUserEmail().ReturnsForAnyArgs(UserEmail);
            const int schemeId = 10;
            var parameters = new OptionsAndChoicesParameters()
            {
                Language = Language,
                PageMode = "",
                PlotCode = PropertyPlotCode,
                SiteCode = PropertySiteCode,
                SetId = schemeId,
                SetType = "scheme"
            };

            var scheme = GetAdminPlusCategories(1, false, "error").FirstOrDefault();
            _substituteAdminPlusOptionsAndChoicesService.GetOption(UserEmail, parameters, SchemeId.ToString()).ReturnsForAnyArgs(scheme);
            _substituteDictionaryExtensions.Dictionary("/ErrorReceivingJson",
                "Data could not be loaded. Please refresh your page or try again later.").ReturnsForAnyArgs("error");

            //act
            var result = _mhpOptionsAndChoicesService.GetSchemeWithOptionsData(parameters, SchemeId.ToString());

            //assert
            Assert.NotNull(result);
            Assert.False(result.Success);
            Assert.Equal("error", result.Message);
        }

        [Theory]
        [InlineData(true, true, true)]
        [InlineData(true, true, false)]
        [InlineData(true, false, false)]
        [InlineData(false, false, false)]
        [InlineData(false, true, false)]
        public void SetAdminPlusOptionsAndChoicesScheme_Default_ReturnsStatus(bool isSuccess, bool isPreviewMode, bool isConfirmed)
        {
            //arrange
            _substituteMhpRepository.GetUserEmail().ReturnsForAnyArgs(UserEmail);
            _substituteDictionaryExtensions.Dictionary("/ErrorReceivingJson",
                    "Data could not be loaded. Please refresh your page or try again later.")
                .ReturnsForAnyArgs(isSuccess ? "success" : "error");

            var adminPlusStatus = new AdminPlusStatus()
            {
                Message = isSuccess ? "success" : "error",
                Success = isSuccess
            };

            var parameters = new OptionsAndChoicesParameters()
            {
                Language = Language,
                PageMode = isPreviewMode ? Constants.PageMode.PreviewPageMode : string.Empty,
                PlotCode = PropertyPlotCode,
                SiteCode = PropertySiteCode,
                SetId = 10,
                SetType = "scheme"
            };
            var confirmed = isConfirmed ? 1 : 0;

            _substituteAdminPlusOptionsAndChoicesService.SetOptionsAndChoicesScheme(new AdminPlusSetScheme(), new PreviewAdminPlusSetScheme(), false, false)
                .ReturnsForAnyArgs(adminPlusStatus);
            //act
            var result = _mhpOptionsAndChoicesService.SetAdminPlusOptionsAndChoicesScheme(SetModel(), parameters, confirmed);

            //assert
            Assert.NotNull(result);
            if (isSuccess)
            {
                Assert.True(result.Success);
                Assert.Equal("success", result.Message);
            }
            else
            {
                Assert.False(result.Success);
                Assert.Equal("error", result.Message);
            }
        }

        [Theory]
        [InlineData(true, true, true)]
        [InlineData(true, true, false)]
        [InlineData(true, false, false)]
        [InlineData(false, false, false)]
        [InlineData(false, true, false)]
        public void SetAdminPlusOptionsAndChoicesStyle_Default_ReturnsStatus(bool isSuccess, bool isPreviewMode, bool isConfirmed)
        {
            //arrange
            _substituteMhpRepository.GetUserEmail().ReturnsForAnyArgs(UserEmail);
            _substituteDictionaryExtensions.Dictionary("/ErrorReceivingJson",
                    "Data could not be loaded. Please refresh your page or try again later.")
                .ReturnsForAnyArgs(isSuccess ? "success" : "error");

            var adminPlusStatus = new AdminPlusStatus()
            {
                Message = isSuccess ? "success" : "error",
                Success = isSuccess
            };

            var parameters = new OptionsAndChoicesParameters()
            {
                Language = Language,
                PageMode = isPreviewMode ? Constants.PageMode.PreviewPageMode : string.Empty,
                PlotCode = PropertyPlotCode,
                SiteCode = PropertySiteCode,
                SetId = 10,
                SetType = "style"
            };
            var confirmed = isConfirmed ? 1 : 0;

            _substituteAdminPlusOptionsAndChoicesService.SetOptionsAndChoicesStyle(new AdminPlusSetStyle(), new PreviewAdminPlusSetStyle(), false, false)
                .ReturnsForAnyArgs(adminPlusStatus);
            //act
            var result = _mhpOptionsAndChoicesService.SetAdminPlusOptionsAndChoicesStyle(SetModel(), parameters, confirmed);

            //assert
            Assert.NotNull(result);
            if (isSuccess)
            {
                Assert.True(result.Success);
                Assert.Equal("success", result.Message);
            }
            else
            {
                Assert.False(result.Success);
                Assert.Equal("error", result.Message);
            }
        }

        #region private methods
        private static FakeSiteContext SetFakeContext(string culture = "", string extraRootPath = "", bool enableWebEdit = false)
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

        private static Item GetOptionItemWithFields(Db db)
        {
            var dbOptions = new DbItem("options", ID.NewID)
            {
                new DbField("ChoicesSubmittedText",Templates.OptionAndChoices.Fields.ChoicesSubmitted){ Value = "ChoicesSubmittedText"},
                new DbField("ChoicesToBeMadeText", Templates.OptionAndChoices.Fields.ChoicesToBeMade){Value = "ChoicesToBeMadeText"},
                new DbField("PageTitle",Foundation.BumbleBeeScSettings.Templates.PageTemplatesIds.Fields.PageTitle ){Value = "Options and choices"},
                new DbField("PopupMessage", Templates.OptionAndChoices.Fields.PopupMessage){Value = "Thank you pop-up"},
                new DbField("ThankYouMessage",Templates.OptionAndChoices.Fields.ThankYouMessage){Value = "Thank you"},
                new DbField("InfoSelected", Templates.OptionAndChoices.Fields.InfoSelected){Value = "info selected"},
                new DbField("InfoWithOptionsActiveHeader",Templates.OptionAndChoices.Fields.InfoSelectedWithOptionsActiveHeader){Value = "InfoWithOptionsActiveHeader"},
                new DbField("InfoWithOptionsActiveHeaderNonInteractive",Templates.OptionAndChoices.Fields.InfoSelectedWithOptionsActiveHeaderNonInteractive){Value = "InfoWithOptionsActiveHeaderNonInteractive"},
                new DbField("InfoWithOptionsActive", Templates.OptionAndChoices.Fields.InfoSelectedWithOptionsActive){Value = "InfoWithOptionsActive"},
                new DbField("InfoWithOptionsActiveNonInteractive", Templates.OptionAndChoices.Fields.InfoSelectedWithOptionsActiveNonInteractive){Value = "InfoWithOptionsActiveNonInteractive"}
            };
            db.Add(dbOptions);
            return db.GetItem(dbOptions.ID);
        }

        private static void SetFakeHttpContext(string queryString = "")
        {
            var httpRequest = new HttpRequest("", "http://tempuri.org", queryString)
            {
                Browser = new HttpBrowserCapabilities
                {
                    Capabilities = new Dictionary<string, string> { ["browser"] = "chrome" }
                }
            };
            var httpResponse = new HttpResponse(new StringWriter());

            var fakeContext = new HttpContext(httpRequest, httpResponse);

            HttpContext.Current = fakeContext;
        }

        private static AdminPlusOptionsAndChoices GetAdminPlusOptionsAndChoices(int status, bool isScheme = true, bool isSuccess = true, string message = "success")
        {
            var adminPlusOptions = new AdminPlusOptionsAndChoices()
            {
                Id = 1,
                Status = status,
                Message = message,
                Success = isSuccess
            };
            if (isScheme)
            {
                adminPlusOptions.Categories = GetAdminPlusCategories();
            }
            else
            {
                adminPlusOptions.SelectedStyleset = "style1";
                adminPlusOptions.Styles = GetAdminPlusStyles();
            }


            return adminPlusOptions;
        }

        private static List<AdminPlusStyle> GetAdminPlusStyles()
        {
            var styles = new List<AdminPlusStyle>();

            var style1 = new AdminPlusStyle
            {
                Id = 2,
                Selected = true,
                Title = "style1",
                Categories = GetAdminPlusCategories(0)
            };
            var style2 = new AdminPlusStyle
            {
                Id = 2,
                Selected = true,
                Title = "style2",
                Categories = GetAdminPlusCategories(0)
            };

            styles.Add(style1);
            styles.Add(style2);
            return styles;
        }

        private static List<AdminPlusCategory> GetAdminPlusCategories(int status = 1, bool isSuccess = true, string message = "success")
        {
            var categories = new List<AdminPlusCategory>();

            var category = new AdminPlusCategory()
            {
                Id = SchemeId,
                Image = "image",
                Message = message,
                Options = GetAdminPlusOptions(),
                Selected = true,
                SelectedOption = "opt1",
                Status = status,
                Success = isSuccess,
                Title = "Bedroom",
                Text = ""
            };
            categories.Add(category);

            return categories;
        }

        private static List<AdminPlusOption> GetAdminPlusOptions()
        {
            var options = new List<AdminPlusOption>();
            var opt1 = new AdminPlusOption()
            {
                Id = 11,
                Image = "image option",
                Selected = true,
                Description = "description",
                Features = GetAdminPlusFeature(),
                Text = "",
                Title = "opt1"
            };

            var opt2 = new AdminPlusOption()
            {
                Id = 12,
                Image = "image option2",
                Selected = false,
                Description = "description2",
                Features = new List<AdminPlusFeature>(),
                Text = "",
                Title = "opt2"
            };

            options.Add(opt1);
            options.Add(opt2);

            return options;
        }

        private static List<AdminPlusFeature> GetAdminPlusFeature()
        {
            var features = new List<AdminPlusFeature>();
            var feature1 = new AdminPlusFeature()
            {
                Id = 21,
                Description = "feature1 description",
                Image = "feature image",
                Title = "feature1",
                ToolTipTitle = "feature1Tooltip",
                PositionY = "110",
                PositionX = "200"
            };
            features.Add(feature1);

            return features;
        }

        private static SetOptionAndChoices SetModel()
        {
            return new SetOptionAndChoices()
            {
                CategorySetId = 10,
                CategoryId = 11,
                OptionId = 12,
                StyleSetId = 13,
                StyleId = 14
            };
        }
        #endregion
    }
}
