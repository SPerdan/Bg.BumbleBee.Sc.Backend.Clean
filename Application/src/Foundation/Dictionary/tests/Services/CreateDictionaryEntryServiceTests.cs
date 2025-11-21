using BG.Foundation.Dictionary.Services;
using BG.Foundation.Dictionary.Tests.Helpers;
using Sitecore.FakeDb;
using System;
using Xunit;

namespace BG.Foundation.Dictionary.Tests.Services
{
    public class CreateDictionaryEntryServiceTests : IDisposable
    {
        Db _db { get; set; }

        public CreateDictionaryEntryServiceTests()
        {
            _db = new Db();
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
        public void CreateDictionaryEntry_GetOrCreateDictionaryItem_ReturnsItem()
        {
            var result = CreateDictionaryEntryService.CreateDictionaryEntry(DictionaryHelper.PopulateDictionary(), "/dictionaryPhrase", "unitTesting");
            Assert.NotNull(result);
        }

        [Fact]
        public void CreateDictionaryEntry_GetOrCreateDictionaryItem_ThrowsException()
        {
            Assert.Throws<InvalidOperationException>(() => CreateDictionaryEntryService.CreateDictionaryEntry(DictionaryHelper.PopulateDictionary(), "/dictionaryPhrase/random !test/ab", "unitTesting"));
        }
    }
}
