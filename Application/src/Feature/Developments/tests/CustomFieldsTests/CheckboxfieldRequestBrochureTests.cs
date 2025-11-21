using BG.Feature.Developments.CustomFields;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using Xunit;

namespace BG.Feature.Developments.Tests.CustomFieldsTests
{
    public class CheckboxFieldRequestBrochureTests : IDisposable
    {
        private readonly Db _db;

        public CheckboxFieldRequestBrochureTests()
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
            if (!disposing || _db == null)
            {
                return;
            }
            _db.Dispose();
        }

        [Fact]
        public void ShowCheckbox_Default_ReturnsTrue()
        {
            var dbDevItem = new DbItem("Development", ID.NewID, Templates.Pages.DevelopmentPage.ID)
            {
                new DbField("Request Brochure", Templates.Pages.DevelopmentPage.Fields.SetRequestBrochure)
                {
                    Value = "1"
                }
            };

            _db.Add(dbDevItem);
            var devItem = _db.GetItem(dbDevItem.ID);

            var siteContext = GetSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = devItem;

                var checkboxFieldRequestBrochure = new CheckboxFieldRequestBrochure();
                var result = checkboxFieldRequestBrochure.ShowCheckbox;

                Assert.True(result);
            }
        }

        [Fact]
        public void ShowCheckbox_Default_ReturnsFalse()
        {
            var dbDevItem = new DbItem("Development", ID.NewID, Templates.Pages.DevelopmentPage.ID)
            {
                new DbField("Request Brochure", Templates.Pages.DevelopmentPage.Fields.SetRequestBrochure)
                {
                    Value = "0"
                }
            };

            _db.Add(dbDevItem);
            var devItem = _db.GetItem(dbDevItem.ID);

            var siteContext = GetSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = devItem;

                var checkboxFieldRequestBrochure = new CheckboxFieldRequestBrochure();
                var result = checkboxFieldRequestBrochure.ShowCheckbox;

                Assert.False(result);
            }
        }

        private static FakeSiteContext GetSiteContext()
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary
            {
                ["database"] = "master",
                ["rootPath"] = "/sitecore/content",
                ["enableWebEdit"] = "false"
            });
        }
    }
}
