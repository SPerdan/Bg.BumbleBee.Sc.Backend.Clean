using BG.Foundation.QueryStringsManager.Utils;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Web;
using Xunit;
using StringDictionary = Sitecore.Collections.StringDictionary;

namespace BG.Foundation.QueryStringsManager.Tests.Utils
{
    public class QueryStringsHelperTests : IDisposable
    {
        Db _db { get; }

        public QueryStringsHelperTests()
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
            if (disposing)
            {
                _db?.Dispose();
            }
        }

        [Fact]
        public void AppendQueryStrings_SingleQueryString_ReturnsValue()
        {
            const string testUrl = "dev.berkeley.local?queryTest=unit tests";
            const string queryStringValue = "grand union";

            const string expectedValue = testUrl + "&developmentname=grand-union";
            var url = QueryStringsHelper.AppendQueryStrings(testUrl, WebsiteQueryStrings.DevelopmentName, queryStringValue);

            Assert.NotNull(url);
            Assert.Equal(expectedValue, url);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void AppendQueryStrings_MultipleQueryStrings_ReturnsValue(bool removeWhiteSpace)
        {
            const string queryStringPriceValue = "1000";
            const string queryStringLocationValue = "London, England";
            var queryStrings = new List<KeyValuePair<WebsiteQueryStrings, string>>
            {
                new KeyValuePair<WebsiteQueryStrings, string>(WebsiteQueryStrings.SearchPrice, queryStringPriceValue),
                new KeyValuePair<WebsiteQueryStrings, string>(WebsiteQueryStrings.SearchLocation, queryStringLocationValue)
            };

            const string testUrl = "dev.berkeley.local?queryTest=unit tests";

            var expectedLocationValue = removeWhiteSpace ? "London,England" : "London, England";
            var expectedValue = testUrl + "&price=1000&location=" + expectedLocationValue;

            var url = QueryStringsHelper.AppendQueryStrings(testUrl, queryStrings, removeWhiteSpace);

            Assert.NotNull(url);
            Assert.Equal(expectedValue, url);
        }

        [Fact]
        public void ExcludeWebsiteQueryString_Default_ReturnsValue()
        {
            var queryString = new NameValueCollection
            {
                { "test", "unit test<script>!@#$%$^%" },
                { "propertyid", ID.NewID.ToString() },
                { "abc", "abc" },
                { "", "emptyKey" }
            };

            const string expectedResult = "test=unit testscript&abc=abc";

            var result = QueryStringsHelper.ExcludeWebsiteQueryString(queryString);

            Assert.NotNull(result);
            Assert.Equal(expectedResult, result);
        }

        [Fact]
        public void RequestQueryString_HttpContext_ReturnsValue()
        {
            const string queryStringName = "developmentid";
            var developmentId = ID.NewID.ToString();
            var queryString = queryStringName + "=" + developmentId;

            HttpContext.Current = new HttpContext(
                new HttpRequest("", "http://tempuri.org", queryString),
                new HttpResponse(new StringWriter())
            );

            var result = QueryStringsHelper.RequestQueryString(queryStringName);

            Assert.NotNull(result);
            Assert.Equal(developmentId, result);
        }

        [Fact]
        public void RequestQueryString_SitecoreContext_ReturnsValue()
        {
            const string queryStringName = "developmentid";
            var fakeSiteContext = SetFakeContext();
            using (new SiteContextSwitcher(fakeSiteContext))
            {

                var result = QueryStringsHelper.RequestQueryString(queryStringName);

                Assert.Empty(result);
            }
        }

        [Fact]
        public void QueryStringContainsKey_Default_ReturnsTrue()
        {
            const string queryStringName = "developmentid";
            var developmentId = ID.NewID.ToString();
            var queryString = queryStringName + "=" + developmentId;

            HttpContext.Current = new HttpContext(
                new HttpRequest("", "http://tempuri.org", queryString),
                new HttpResponse(new StringWriter())
            );

            var result = QueryStringsHelper.QueryStringContainsKey(queryStringName);

            Assert.True(result);
        }

        [Fact]
        public void QueryStringContainsKey_Default_ReturnsFalse()
        {
            const string queryStringName = "developmentid";

            HttpContext.Current = new HttpContext(
                new HttpRequest("", "http://tempuri.org", string.Empty),
                new HttpResponse(new StringWriter())
            );

            var result = QueryStringsHelper.QueryStringContainsKey(queryStringName);

            Assert.False(result);
        }

        private static FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary()
            {
                ["database"] = "master"
            });
        }
    }
}
