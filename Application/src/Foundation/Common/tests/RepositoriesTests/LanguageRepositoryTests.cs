using BG.Foundation.Common.Repositories;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using Xunit;

namespace BG.Foundation.Common.Tests.RepositoriesTests
{
    public class LanguageRepositoryTests : IDisposable
    {
        private readonly Db _db;
        private FakeSiteContext SiteContext { get; }

        public LanguageRepositoryTests()
        {
            _db = new Db();

            SiteContext = SetFakeSiteContext();
            _db.Configuration.Settings[Constants.Languages.LanguagesPath] =
                "/Home/SiteSettings/GlobalSettings/Languages";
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
        public void GetLanguagesFolder_Default_ReturnsEmptyCollection()
        {
            // Arrange
            // Create test items
            var globalSettingsFolderItem = new DbItem("Home", new ID())
            {
                new DbItem("SiteSettings", ID.NewID)
                {
                    new DbItem("GlobalSettings", ID.NewID)
                }
            };
            _db.Add(globalSettingsFolderItem);

            using (new SiteContextSwitcher(SiteContext))
            {
                // Act
                var languageSwitcherService = new LanguageRepository();

                var result = languageSwitcherService.GetLanguages();

                // Assert
                Assert.NotNull(result);
                Assert.Empty(result);
            }
        }

        [Fact]
        public void GetLanguagesItems_Default_ReturnsEmptyCollection()
        {
            // Arrange
            // Create test items
            var langItem1 = new DbItem("Language 1", ID.NewID);
            var langItem2 = new DbItem("Language 2", ID.NewID);
            var languagesFolderItem = new DbItem("Home", new ID())
            {
                new DbItem("SiteSettings", ID.NewID)
                {
                    new DbItem("GlobalSettings", ID.NewID)
                    {
                        new DbItem("Languages", ID.NewID)
                        {
                            langItem1, langItem2
                        }
                    }
                }
            };
            _db.Add(languagesFolderItem);
            
            using (new SiteContextSwitcher(SiteContext))
            {
                // Act
                var languageSwitcherService = new LanguageRepository();

                var result = languageSwitcherService.GetLanguages();

                // Assert
                Assert.NotNull(result);
                Assert.Empty(result);
            }
        }

        [Fact]
        public void GetLanguages_Default_ReturnData()
        {
            // Arrange
            // Create test items
            var langItem1 = new DbItem("English", ID.NewID, BumbleBeeScSettings.Templates.LanguageItem.ID)
            {
                new DbField("Language", BumbleBeeScSettings.Templates.LanguageItem.Fields.Language)
                {
                    Value = "en"
                }
            };
            var langItem2 = new DbItem("Chinese", ID.NewID, BumbleBeeScSettings.Templates.LanguageItem.ID)
            {
                new DbField("Language", BumbleBeeScSettings.Templates.LanguageItem.Fields.Language)
                {
                    Value = "zh-CN"
                }
            };
            var languagesFolderItem = new DbItem("Home", new ID())
            {
                new DbItem("SiteSettings", ID.NewID)
                {
                    new DbItem("GlobalSettings", ID.NewID)
                    {
                        new DbItem("Languages", ID.NewID)
                        {
                            langItem1, langItem2
                        }
                    }
                }
            };
            _db.Add(languagesFolderItem);

            using (new SiteContextSwitcher(SiteContext))
            {
                // Act
                var languageSwitcherService = new LanguageRepository();

                var result = languageSwitcherService.GetLanguages();

                // Assert
                Assert.NotNull(result);
                Assert.Equal(2, result.Count);
            }
        }

        private static FakeSiteContext SetFakeSiteContext()
        {
            return new FakeSiteContext(new StringDictionary()
            {
                ["rootPath"] = "/sitecore/content",
                ["database"] = "master"
            });
        }
    }
}
