using BG.Foundation.Dictionary.Repositories;
using BG.Foundation.Dictionary.Tests.Helpers;
using Sitecore;
using Sitecore.FakeDb;
using System;
using Xunit;

namespace BG.Foundation.Dictionary.Tests.Repositories
{
    public class DictionaryPhraseRepositoryTests : IDisposable
    {
        Db _db { get; set; }
        private Models.Dictionary Dictionary { get; set; }

        private const string DictionaryPhrasePath = "/dictionaryPhrase";

        private IDictionaryPhraseRepository _repository { get; set; }

        public DictionaryPhraseRepositoryTests()
        {
            _db = new Db();
            _repository = new DictionaryPhraseRepository(DictionaryHelper.PopulateDictionary());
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
        public void Get_NullRelativePath_ThrowsException()
        {
            Assert.Throws<ArgumentNullException>(() => _repository.Get(null, "unitTesting"));
        }

        [Fact]
        public void Get_NullContextDatabase_ReturnsDefaultValue()
        {
            Context.Database = null;

            var result = _repository.Get(DictionaryPhrasePath, "unitTesting");

            Assert.NotNull(result);
        }

        [Fact]
        public void Get_DictionaryItem_ReturnsString()
        {
            var result = _repository.Get(DictionaryPhrasePath, "unitTesting");
            Assert.NotNull(result);
        }

        [Fact]
        public void Get_DictionaryItem_ReturnsNull()
        {
            var result = _repository.Get("/sitecore/content/Dictionary/dictionaryPhrase", null);
            Assert.Null(result);
        }

        [Fact]
        public void GetOrAutoCreateItem_CreateDictionaryEntry_ReturnsItem()
        {
            var result = _repository.Get("/createdEntry", "testing");
            Assert.NotNull(result);
        }

        [Fact]
        public void GetOrAutoCreateItem_CreateDictionaryEntry_ReturnsDefaultValue()
        {
            var result = _repository.Get("/sitecore/content/Dictionary/dictionaryPhrase", "unitTesting");
            Assert.NotNull(result);
        }

        [Fact]
        public void GetItem_Default_ThrowsException()
        {
            Assert.Throws<ArgumentNullException>(() => _repository.GetItem(null, "randomText"));
        }

        [Fact]
        public void GetItem_Default_ReturnsNull()
        {
            var result = _repository.GetItem("/sitecore/content/Dictionary/dictionaryPhrase", null);
            Assert.Null(result);
        }

        [Fact]
        public void AssertRelativePath_NullRelativePath_ThrowsException()
        {
            Assert.Throws<ArgumentNullException>(() => _repository.AssertRelativePath(null));
        }

        [Fact]
        public void AssertRelativePath_InvalidRelativePath_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() => _repository.AssertRelativePath("/"));
        }

        [Fact]
        public void AssertRelativePath_Default_ReturnsString()
        {
            var result = _repository.AssertRelativePath(DictionaryPhrasePath);

            Assert.NotNull(result);
        }

        [Fact]
        public void GetKeyValuePair_Default_ReturnsValue()
        {
            var result = _repository.GetKeyValuePair(DictionaryPhrasePath, "testing", "");
            Assert.NotNull(result);
        }

        [Fact]
        public void GetKeyValuePair_NullRelativePath_ThrowsException()
        {

            Assert.Throws<ArgumentNullException>(() => _repository.GetKeyValuePair(null, "unitTesting", ""));
        }

        [Fact]
        public void GetKeyValuePair_NullContextDatabase_ReturnsEmptyCollection()
        {
            Context.Database = null;

            var result = _repository.GetKeyValuePair(DictionaryPhrasePath, "testing", "");

            Assert.Empty(result);
        }

        [Fact]
        public void GetKeyValuePair_DictionaryItem_ReturnsEmptyCollection()
        {
            var result = _repository.GetKeyValuePair("/sitecore/content/Dictionary/dictionaryPhrase", "", "");
            Assert.Empty(result);
        }

        [Fact]
        public void GetKeyValuePair_DictionaryItemWithNoKey_ReturnsEmptyCollection()
        {
            var result = _repository.GetKeyValuePair("/createdEntry", "", "");
            Assert.Empty(result);
        }
    }
}
