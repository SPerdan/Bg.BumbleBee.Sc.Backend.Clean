using BG.Foundation.Common.Models;
using BG.Foundation.Common.Repositories;
using BG.Foundation.Common.Services;
using BG.Foundation.CookiesManager.Services;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sitecore;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.Security.Accounts;
using System;
using System.Collections.Generic;
using Xunit;

namespace BG.Foundation.Common.Tests.ServicesTests
{
    public class LanguageSwitcherServiceTests : IDisposable
    {
        private readonly Db _db;
        private readonly string _mhpRoleSetting = "MhpUserRole";
        private readonly ILanguageRepository _languageRepository;
        private readonly ICookiesService _cookiesService;

        public LanguageSwitcherServiceTests()
        {
            _db = new Db();
            _db.Configuration.Settings[_mhpRoleSetting] = "extranet\\MyHomePlus User";
            _languageRepository = Substitute.For<ILanguageRepository>();
            _cookiesService = Substitute.For<ICookiesService>();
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
        public void GetLanguageSwitcher_Default_NotMhpUser()
        {
            // Arrange
            var languageSwitcherService = new LanguageSwitcherService(_languageRepository, _cookiesService);

            using (new UserSwitcher("test", true))
            {
                Context.User.RuntimeSettings.AddedRoles.Add("extranet\\MyHome User");
                Context.User.RuntimeSettings.IsVirtual = true;

                // Act
                var result = languageSwitcherService.GetLanguageSwitcher();

                // Assert
                Assert.Empty(result.Languages);
                Assert.False(result.IsActive);
            }
        }

        [Fact]
        public void GetLanguageSwitcher_Default_NotMhpPage()
        {
            // Arrange
            var languageSwitcherService = new LanguageSwitcherService(_languageRepository, _cookiesService);

            var pageItemDs = new DbItem("Simple Page", ID.NewID, ID.NewID);
            _db.Add(pageItemDs);

            var pageItem = _db.GetItem(pageItemDs.ID);

            Context.Item = pageItem;

            using (new UserSwitcher("test", true))
            {
                Context.User.RuntimeSettings.AddedRoles.Add("extranet\\MyHomePlus User");
                Context.User.RuntimeSettings.IsVirtual = true;

                // Act
                var result = languageSwitcherService.GetLanguageSwitcher();

                // Assert
                Assert.Empty(result.Languages);
                Assert.False(result.IsActive);
            }
        }

        [Fact]
        public void GetLanguageSwitcher_Default_ReturnsItems()
        {
            // Arrange
            var pageItemDs = new DbItem("MHP Page", ID.NewID, BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentPage);
            _db.Add(pageItemDs);

            var pageItem = _db.GetItem(pageItemDs.ID);

            _languageRepository.GetLanguages().Returns(new List<LanguageModel>
            {
                new LanguageModel
                {
                    Name = "en"
                }
            });

            Context.Item = pageItem;

            var languageSwitcherService = new LanguageSwitcherService(_languageRepository, _cookiesService);

            using (new UserSwitcher("test", true))
            {
                Context.User.RuntimeSettings.AddedRoles.Add("extranet\\MyHomePlus User");
                Context.User.RuntimeSettings.IsVirtual = true;

                // Act
                var result = languageSwitcherService.GetLanguageSwitcher();

                // Assert
                Assert.NotEmpty(result.Languages);
                Assert.True(result.IsActive);
            }
        }

        [Fact]
        public void GetLanguageSwitcher_Default_ThrowsException()
        {
            // Arrange
            var pageItemDs = new DbItem("MHP Page", ID.NewID, BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentPage);
            _db.Add(pageItemDs);

            var pageItem = _db.GetItem(pageItemDs.ID);

            _languageRepository.GetLanguages().Throws(new Exception());

            Context.Item = pageItem;

            var languageSwitcherService = new LanguageSwitcherService(_languageRepository, _cookiesService);

            using (new UserSwitcher("test", true))
            {
                Context.User.RuntimeSettings.AddedRoles.Add("extranet\\MyHomePlus User");
                Context.User.RuntimeSettings.IsVirtual = true;

                // Act
                var result = languageSwitcherService.GetLanguageSwitcher();

                // Assert
                Assert.Empty(result.Languages);
                Assert.True(result.IsActive);
            }
        }
    }
}
