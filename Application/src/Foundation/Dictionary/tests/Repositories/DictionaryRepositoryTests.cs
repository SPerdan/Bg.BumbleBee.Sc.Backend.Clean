using BG.Foundation.Dictionary.Repositories;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Configuration;
using Xunit;

namespace BG.Foundation.Dictionary.Tests.Repositories
{
    public class DictionaryRepositoryTests : IDisposable
    {
        Db _db { get; set; }

        private DictionaryRepository _repository { get; set; }

        public DictionaryRepositoryTests()
        {
            _db = new Db();
            _repository = new DictionaryRepository();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            // clean up code
            _db.Dispose();
        }

        [Fact]
        public void Get_Default_ReturnsModel()
        {
            // Arrange
            var dbDictionaryItem = new DbItem("Dictionary", new ID());
            _db.Add(dbDictionaryItem);

            // Create Fake Site Context
            var siteContext = new FakeSiteContext(new StringDictionary()
            {
                ["dictionaryPath"] = "/sitecore/content/Dictionary",
                ["database"] = "master"
            });

            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _repository.Get(siteContext);

                // Assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetDictionaryRoot_Default_ReturnsItem()
        {
            // Arrange
            var dbDictionaryItem = new DbItem("Dictionary", new ID());
            _db.Add(dbDictionaryItem);

            var siteContext = new FakeSiteContext(new StringDictionary()
            {
                ["dictionaryPath"] = "/sitecore/content/Dictionary",
                ["database"] = "master"
            });

            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _repository.Get(siteContext).Root;

                // Assert
                Assert.Equal(dbDictionaryItem.ID, result.ID);
            }
        }

        [Fact]
        public void GetDictionaryRoot_NoDictionaryPath_ThrowsException()
        {
            // Arrange
            var siteContext = new FakeSiteContext(new StringDictionary()
            {
                ["database"] = "master"
            });

            // Create Fake Site Context
            using (new SiteContextSwitcher(siteContext))
            {
                // Act & Assert for throwing specific error
                Assert.Throws<ConfigurationErrorsException>(() => _repository.Get(siteContext).Root);
            }
        }

        [Fact]
        public void GetDictionaryRoot_NoRootItem_ThrowsException()
        {
            var siteContext = new FakeSiteContext(new StringDictionary()
            {
                ["dictionaryPath"] = "/sitecore/content/Dictionary",
                ["database"] = "master"
            });

            using (new SiteContextSwitcher(siteContext))
            {
                // Act & Assert for throwing specific error
                Assert.Throws<ConfigurationErrorsException>(() => _repository.Get(siteContext).Root);
            }
        }

        [Fact]
        public void GetAutoCreateSetting_Default_ReturnsTrue()
        {
            // Arrange
            var dbDictionaryItem = new DbItem("Dictionary", new ID());
            _db.Add(dbDictionaryItem);

            var siteContext = new FakeSiteContext(new StringDictionary()
            {
                ["dictionaryPath"] = "/sitecore/content/Dictionary",
                ["dictionaryAutoCreate"] = "true",
                ["database"] = "master"
            });

            // Create Fake Site Context
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _repository.Get(siteContext).AutoCreate;

                Assert.True(result);
            }
        }

        [Fact]
        public void GetAutoCreateSetting_Default_ReturnsFalse()
        {
            // Arrange
            var dbDictionaryItem = new DbItem("Dictionary", new ID());
            _db.Add(dbDictionaryItem);

            var siteContext = new FakeSiteContext(new StringDictionary()
            {
                ["dictionaryPath"] = "/sitecore/content/Dictionary",
                ["dictionaryAutoCreate"] = "not bool",
                ["database"] = "master"
            });

            // Create Fake Site Context
            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _repository.Get(siteContext).AutoCreate;

                Assert.False(result);
            }
        }
    }
}
