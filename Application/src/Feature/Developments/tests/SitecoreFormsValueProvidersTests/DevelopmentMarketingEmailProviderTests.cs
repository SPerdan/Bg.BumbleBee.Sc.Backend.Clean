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
    public class DevelopmentMarketingEmailProviderTests : IDisposable
    {
        private readonly Db _db;
        private readonly DevelopmentMarketingEmailProvider _developmentMarketingEmailProvider;

        private const string Email = "test@test.com";

        public DevelopmentMarketingEmailProviderTests()
        {
            _db = new Db();
            _developmentMarketingEmailProvider = new DevelopmentMarketingEmailProvider();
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
            var result = _developmentMarketingEmailProvider.GetValue(string.Empty);

            Assert.Empty((string)result);
        }

        [Fact]
        public void GetValue_DevelopmentPage_ReturnsValue()
        {
            var dbDevItem = new DbItem("DevItem", ID.NewID, Templates.Pages.DevelopmentPage.ID)
            {
                new DbField("Development MarketingEmail", Templates.Pages.DevelopmentPage.Fields.DevelopmentMarketingEmail)
                {
                    Value = Email
                }
            };
            _db.Add(dbDevItem);
            var devItem = _db.GetItem(dbDevItem.ID);

            var siteContext = FormsHelper.SetFakeContext();
            FormsHelper.SetHttpContext();

            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = devItem;

                var result = _developmentMarketingEmailProvider.GetValue(string.Empty);

                Assert.NotEmpty((string)result);
                Assert.Equal(Email, (string)result);
            }
        }

        [Fact]
        public void GetValue_PhasePage_ReturnsValue()
        {
            var dbPhaseItem = new DbItem("PhaseItem", ID.NewID, Templates.Pages.PhasePage.ID);
            var dbDevItem = new DbItem("DevItem", ID.NewID, Templates.Pages.DevelopmentPage.ID)
            {
                new DbField("Development MarketingEmail", Templates.Pages.DevelopmentPage.Fields.DevelopmentMarketingEmail)
                {
                    Value = Email
                },
                dbPhaseItem
            };
            _db.Add(dbDevItem);
            var phaseItem = _db.GetItem(dbPhaseItem.ID);

            var siteContext = FormsHelper.SetFakeContext();
            FormsHelper.SetHttpContext();

            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = phaseItem;

                var result = _developmentMarketingEmailProvider.GetValue(string.Empty);

                Assert.NotEmpty((string)result);
                Assert.Equal(Email, (string)result);
            }
        }

        [Fact]
        public void GetValue_PropertyPage_ReturnsValue()
        {
            var dbPropertyItem = new DbItem("PropertyItem", ID.NewID, Templates.Pages.PropertyPage.ID);
            var dbDevItem = new DbItem("DevItem", ID.NewID, Templates.Pages.DevelopmentPage.ID)
            {
                new DbField("Development MarketingEmail", Templates.Pages.DevelopmentPage.Fields.DevelopmentMarketingEmail)
                {
                    Value = Email
                }
            };
            _db.Add(dbDevItem);
            _db.Add(dbPropertyItem);
            var propertyItem = _db.GetItem(dbPropertyItem.ID);

            var siteContext = FormsHelper.SetFakeContext();
            var queryString = "developmentid=" + dbDevItem.ID.ToShortID();
            FormsHelper.SetHttpContext(queryString);

            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = propertyItem;

                var result = _developmentMarketingEmailProvider.GetValue(string.Empty);

                Assert.NotEmpty((string)result);
                Assert.Equal(Email, (string)result);
            }
        }

        [Fact]
        public void GetValue_PropertyItemWrongDevId_ReturnsEmpty()
        {
            var dbPropertyItem = new DbItem("PropertyItem", ID.NewID, Templates.Pages.PropertyPage.ID);
            _db.Add(dbPropertyItem);

            var propertyItem = _db.GetItem(dbPropertyItem.ID);

            var siteContext = FormsHelper.SetFakeContext();
            var queryString = "developmentid=" + ID.NewID.ToShortID();
            FormsHelper.SetHttpContext(queryString);

            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = propertyItem;

                var result = _developmentMarketingEmailProvider.GetValue(string.Empty);

                Assert.Empty((string)result);
            }
        }

        [Fact]
        public void ValueProviderContext_Default_ReturnsValue()
        {
            _developmentMarketingEmailProvider.ValueProviderContext = new FieldValueProviderContext();
            var result = _developmentMarketingEmailProvider.ValueProviderContext;

            Assert.NotNull(result);
        }
    }
}
