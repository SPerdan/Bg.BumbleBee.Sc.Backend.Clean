using BG.Feature.Awards.Tests.Helpers;
using BG.Feature.Metadata.Services;
using BG.Foundation.BumbleBeeScSettings.Repositories;
using BG.Foundation.Common.Services;
using NSubstitute;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.Sites;
using System;
using Xunit;

namespace BG.Feature.Metadata.Tests.Services
{
    public class MetadataServiceTests : IDisposable
    {
        Db _db { get; set; }
        private const string _browserTitle = "BrowserTitle";
        private const string _ogTitle = "OgTitle";
        private const string _ogDescription = "OgDescription";
        private const string _cannonicalLink = "www.development1.com";
        private const string _ogUrl = "www.development1.com";
        private const string _twitterCard = "Summary";
        private const string _twitterImageAlt = "twitterImageAlt";

        public MetadataServiceTests()
        {
            _db = new Db();
            var metaDataItem = new DbItem("");
            _db.Add(metaDataItem);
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
        public void MetaData_Developments_SeoSettings()
        {
            // Arrange
            MetadataHelper.SetHttpContextForDevelopment();
            var twitterCardId = ID.NewID.ToString();
            var dictionary = new System.Collections.Generic.Dictionary<ID, string>();
            dictionary.Add(Templates.Metadata.Fields.BrowserTitle, _browserTitle);
            dictionary.Add(Templates.Metadata.Fields.OgTitle, _ogTitle);
            dictionary.Add(Templates.Metadata.Fields.Description, _ogDescription);
            dictionary.Add(Templates.Metadata.Fields.TwitterCard, twitterCardId);
            dictionary.Add(Templates.Metadata.Fields.TwitterImageAlt, _twitterImageAlt);

            MetadataHelper.MockTwitterCard(_db, twitterCardId, _twitterCard);
            MetadataHelper.MockDevelopment(_db, dictionary, _cannonicalLink, _ogUrl);

            var siteContext = MetadataHelper.GetSiteContext();
            Models.Metadata metadata;

            using (new SiteContextSwitcher(siteContext))
            {
                var metadataService = new MetadataService(Substitute.For<IBaseSitecoreRepository>(), Substitute.For<IPropertiesService>(), Substitute.For<IPropertiesCommonService>());
                metadata = metadataService.GetMetadata();
            }

            // Act
            Assert.Equal(_ogTitle, metadata.OgTitle);
            Assert.Equal(_ogDescription, metadata.OgDescription);
            Assert.NotNull(metadata.CanonicalLink);
            Assert.Equal($"https://{_ogUrl}", metadata.OgUrl);
            Assert.Equal(_twitterCard, metadata.TwitterCard);
            Assert.Equal(_twitterImageAlt, metadata.TwitterImageAlt);
            Assert.Equal(string.Empty, metadata.OgSiteName);
            Assert.Equal(string.Empty, metadata.TwitterSite);
        }
    }
}
