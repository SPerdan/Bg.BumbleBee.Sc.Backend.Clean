using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.Dictionary.Repositories;
using NSubstitute;
using Sitecore.Collections;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using Xunit;

namespace BG.Foundation.Dictionary.Tests.Helpers
{
    public class DictionaryExtensionsTests : IDisposable
    {
        private readonly IDictionaryExtensions _dictionaryExtensions;
        private readonly IDictionaryPhraseRepository _phraseRepository;
        private readonly IDictionaryRepository _dictionaryRepository;
        private const string DictionaryPhrasePath = "/dictionaryPhrase";

        private readonly Db _db;

        public DictionaryExtensionsTests()
        {
            _db = new Db();
            _dictionaryExtensions = new DictionaryExtensions();
            _phraseRepository = new DictionaryPhraseRepository(DictionaryHelper.PopulateDictionary());
            _dictionaryRepository = Substitute.For<IDictionaryRepository>();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing && _db != null)
            {
                _db.Dispose();
            }
        }

        [Fact]
        public void Dictionary_Default_ReturnsValue()
        {
            var siteContext = FakeSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                var result = _dictionaryExtensions.Dictionary(DictionaryPhrasePath);

                Assert.NotNull(result);
            }
        }

        [Fact]
        public void Dictionary_WithParameters_ReturnsValue()
        {
            var siteContext = FakeSiteContext();
            var dictionaryParams = new object[] { "replacement", 0 };
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _dictionaryExtensions.Dictionary(dictionaryParams, DictionaryPhrasePath);

                Assert.NotNull(result);
            }
        }

        [Fact]
        public void DictionaryItems_Default_ReturnsEmptyCollection()
        {
            var siteContext = FakeSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _dictionaryExtensions.DictionaryItems("/someEntry");

                Assert.Empty(result);
            }
        }

        [Fact]
        public void DictionaryItems_Default_ReturnsItem()
        {
            var siteContext = FakeSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                var result = _dictionaryExtensions.DictionaryItems(DictionaryPhrasePath);

                Assert.NotNull(result);
            }
        }

        [Fact]
        public void DictionaryKeyValuePair_Default_ReturnsValue()
        {
            var siteContext = FakeSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var result = _dictionaryExtensions.DictionaryKeyValuePair(DictionaryPhrasePath);

                Assert.NotNull(result);
            }
        }


        [Fact]
        public void Dictionary_GetCurrentFromCacheOrCreateWithHttPContextNotNull_ReturnsRepositoryFromContextItem()
        {
            HttpContext.Current = new HttpContext(
                new HttpRequest("", "http://tempuri.org", "")
                {
                    Browser = new HttpBrowserCapabilities()
                    {
                        Capabilities = new Dictionary<string, string>
                        {
                            ["browser"] = "chrome"
                        }
                    }
                },
                new HttpResponse(new StringWriter())
            );
            HttpContext.Current.Items["DictionaryPhraseRepository.Current"] = _phraseRepository;

            var result = _dictionaryExtensions.Dictionary(DictionaryPhrasePath);

            Assert.NotNull(result);
        }

        [Fact]
        public void Dictionary_GetCurrentFromCacheOrCreate_ReturnsNewRepositoryValue()
        {
            HttpContext.Current = new HttpContext(
                new HttpRequest("", "http://tempuri.org", "")
                {
                    Browser = new HttpBrowserCapabilities()
                    {
                        Capabilities = new Dictionary<string, string>
                        {
                            ["browser"] = "chrome"
                        }
                    }
                },
                new HttpResponse(new StringWriter())
            );

            var fakeSite = FakeSiteContext();

            using (new SiteContextSwitcher(fakeSite))
            {
                var siteModel = new Models.Dictionary()
                {
                    Site = fakeSite,
                    AutoCreate = true,
                };
                _dictionaryRepository.Get(fakeSite).Returns(siteModel);


                var result = _dictionaryExtensions.Dictionary(DictionaryPhrasePath);

                Assert.NotNull(result);
            }
        }

        private static FakeSiteContext FakeSiteContext()
        {
            return new FakeSiteContext(new StringDictionary()
            {
                ["dictionaryPath"] = "/sitecore/content/Dictionary",
                ["database"] = "master",
                ["name"] = "websiteName"
            });
        }
    }
}
