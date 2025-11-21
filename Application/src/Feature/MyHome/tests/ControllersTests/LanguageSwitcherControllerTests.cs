using BG.Feature.MyHome.Controllers;
using BG.Foundation.Common.Models;
using BG.Foundation.Common.Services;
using NSubstitute;
using NSubstitute.ReceivedExtensions;
using Sitecore.Collections;
using Sitecore.Sites;
using Sitecore.Web;
using System.Collections.Generic;
using System.Web.Mvc;
using Xunit;

namespace BG.Feature.MyHome.Tests.ControllersTests
{
    public class LanguageSwitcherControllerTests
    {
        private readonly ILanguageSwitcherService _languageSwitcherService;

        public LanguageSwitcherControllerTests()
        {
            _languageSwitcherService = Substitute.For<ILanguageSwitcherService>();
        }

        [Fact]
        public void GetAllLanguages_Default_ReturnsItems()
        {
            var languages = new List<LanguageModel>
            {
                new LanguageModel
                {
                    Name = "english"
                }
            };

            var switcherModel = new LanguageSwitcherModel()
            {
                Languages = languages,
                IsActive = true
            };
            
            _languageSwitcherService.GetLanguageSwitcher().Returns(switcherModel);

            var languageController = new LanguageSwitcherController(_languageSwitcherService);

            var result = languageController.GetLanguageSwitcher();

            Assert.NotNull(result);
            Assert.IsType<ViewResult>(result);
        }

        [Fact]
        public void GetAllLanguages_Default_ReturnsEmptyResult()
        {
            var languages = new List<LanguageModel>
            {
                new LanguageModel
                {
                    Name = "english"
                }
            };

            var switcherModel = new LanguageSwitcherModel
            {
                Languages = languages,
                IsActive = false
            };

            _languageSwitcherService.GetLanguageSwitcher().Returns(switcherModel);

            var languageController = new LanguageSwitcherController(_languageSwitcherService);

            var result = languageController.GetLanguageSwitcher();

            Assert.NotNull(result);
            Assert.IsType<EmptyResult>(result);
        }

        [Fact]
        public void ChangeContextLanguage_Default_MissingLanguage()
        {
            var initialLang = Sitecore.Context.Language;
            var languageController = new LanguageSwitcherController(_languageSwitcherService);

            var result = languageController.ChangeContextLanguage("/home", "");

            Assert.NotNull(result);
            Assert.Equal(Sitecore.Context.Language, initialLang);
        }

        [Fact]
        public void ChangeContextLanguage_Default_InvalidLanguage()
        {
            var initialLang = Sitecore.Context.Language;
            var languageController = new LanguageSwitcherController(_languageSwitcherService);

            var result = languageController.ChangeContextLanguage("/home", "cfg");

            Assert.NotNull(result);
            Assert.Equal(Sitecore.Context.Language, initialLang);
        }

        [Fact]
        public void ChangeContextLanguage_Default_ValidLanguage()
        {
            var initialLang = Sitecore.Context.Language;

            Sitecore.Context.Site = new SiteContext(new SiteInfo(new StringDictionary{{"language", "en" }}));

            var languageController = new LanguageSwitcherController(_languageSwitcherService);

            var result = languageController.ChangeContextLanguage("/home", "zh-CN");

            Assert.NotNull(result);
            Assert.NotEqual(Sitecore.Context.Language, initialLang);
            _languageSwitcherService.Received().SetMhpLanguageCookie("zh-CN");
        }
    }
}
