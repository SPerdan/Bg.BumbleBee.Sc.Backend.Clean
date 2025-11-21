using BG.Feature.Developments.SitecoreFormsValueProviders;
using BG.Feature.Developments.Tests.Helpers;
using Sitecore;
using Sitecore.Data;
using Sitecore.ExperienceForms.ValueProviders;
using Sitecore.FakeDb;
using Sitecore.Sites;
using System;
using Xunit;

namespace BG.Feature.Developments.Tests.SitecoreFormsValueProvidersTests
{
    public class CurrentPageUrlProviderTests : IDisposable
    {
        private readonly Db _db;
        private readonly CurrentPageUrlProvider _currentPageUrlProvider;

        public CurrentPageUrlProviderTests()
        {
            _db = new Db();
            _currentPageUrlProvider = new CurrentPageUrlProvider();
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
        public void GetValue_NullContextItem_ReturnsEmpty()
        {
            FormsHelper.SetHttpContext();
            var result = _currentPageUrlProvider.GetValue(string.Empty);

            Assert.Empty((string)result);
        }

        [Fact]
        public void GetValue_Default_ReturnsValue()
        {
            var dbDevItem = new DbItem("DevItem", ID.NewID, Templates.Pages.DevelopmentPage.ID);
            _db.Add(dbDevItem);
            var devItem = _db.GetItem(dbDevItem.ID);

            var siteContext = FormsHelper.SetFakeContext();
            FormsHelper.SetHttpContext();

            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = devItem;

                var result = _currentPageUrlProvider.GetValue(string.Empty);

                Assert.NotEmpty((string)result);
            }
        }

        [Fact]
        public void ValueProviderContext_Default_ReturnsValue()
        {
            _currentPageUrlProvider.ValueProviderContext = new FieldValueProviderContext();
            var result = _currentPageUrlProvider.ValueProviderContext;

            Assert.NotNull(result);
        }
    }
}
