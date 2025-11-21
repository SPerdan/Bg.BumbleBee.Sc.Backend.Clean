using BG.Foundation.AzureSearch.Infrastructure.Fields;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.ExperienceForms.Mvc.Constants;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using Xunit;

namespace BG.Foundation.AzureSearch.Tests.InfrastructureTests.FieldsTests
{
    public class FormDesignerSortOrderingComputedFieldTests : IDisposable
    {
        private readonly Db _db;

        public FormDesignerSortOrderingComputedFieldTests()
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
            if (disposing && _db != null)
            {
                _db.Dispose();
            }
        }

        [Fact]
        public void FormDesignerSortOrderingComputedField_NoIndexableItem_ReturnsValue()
        {
            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var formDesignerSortOrderingComputedField = new FormDesignerSortOrderingComputedField();
                var result = formDesignerSortOrderingComputedField.ComputeFieldValue(null);

                Assert.Null(result);
            }
        }

        [Fact]
        public void FormDesignerSortOrderingComputedField_FormDisplayName_ReturnsValue()
        {
            var dbItem = new DbItem("FormItem", ID.NewID, TemplateIds.FormTemplateId) {
                {
                    FieldIDs.DisplayName, "A Form Name"
                }
            };
            _db.Add(dbItem);

            var item = _db.GetItem(dbItem.ID);
            var formItemDisplayName = item.DisplayName.ToLower();

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var formDesignerSortOrderingComputedField = new FormDesignerSortOrderingComputedField();
                var result = formDesignerSortOrderingComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(item));

                Assert.NotNull(result);
                Assert.Equal(formItemDisplayName, result);
            }
        }

        [Fact]
        public void FormDesignerSortOrderingComputedField_FormName_ReturnsValue()
        {
            var dbItem = new DbItem("Form Item Name", ID.NewID, TemplateIds.FormTemplateId) {
                {
                    FieldIDs.DisplayName, null
                }
            };
            _db.Add(dbItem);

            var item = _db.GetItem(dbItem.ID);
            var formItemName = item.Name.ToLower();

            var siteContext = SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var formDesignerSortOrderingComputedField = new FormDesignerSortOrderingComputedField();
                var result = formDesignerSortOrderingComputedField.ComputeFieldValue(new Sitecore.ContentSearch.SitecoreIndexableItem(item));

                Assert.NotNull(result);
                Assert.Equal(formItemName, result);
            }
        }

        private static FakeSiteContext SetFakeContext()
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary
            {
                ["database"] = "master"
            });
        }

    }
}
