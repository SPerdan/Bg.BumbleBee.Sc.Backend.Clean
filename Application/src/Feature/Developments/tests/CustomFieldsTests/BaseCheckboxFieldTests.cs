using BG.Feature.Developments.CustomFields;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using Xunit;

namespace BG.Feature.Developments.Tests.CustomFieldsTests
{
    public class BaseCheckboxFieldTests : BaseCheckboxField, IDisposable
    {
        private readonly Db _db;
        private static ID _developmentId;

        public BaseCheckboxFieldTests()
        {
            _db = new Db();
            _developmentId = ID.NewID;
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
        public void InitItemProperties_Default_ReturnsFalse()
        {
            //arrange
            const bool testValue = false;
            var dbItem = new DbItem("Item", ID.NewID)
            {
                new DbField("CheckboxField", ID.NewID)
                {
                    Value = testValue.ToString()
                }
            };

            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            const string queryString = Foundation.BumbleBeeScSettings.Constants.QueryStrings.FormMode + "=test";
            SetHttpContext(queryString);

            //act
            InitItemProperties(item);

            //assert
            Assert.False(Value);
        }

        [Fact]
        public void UpdateItemFields_Default_ReturnsTrue()
        {
            //arrange
            const string expectedValue = "1";
            const bool testValue = true;
            var dbItem = new DbItem("Item", ID.NewID, ID.NewID)
            {
                new DbField("Default Value", ID.NewID)
                {
                    Value =testValue.ToString(),
                }
            };

            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            using (new Sitecore.SecurityModel.SecurityDisabler())
            {
                item.Editing.BeginEdit();

                InitItemProperties(item);
                Value = true;
                UpdateItemFields(item);

                item.Editing.EndEdit();

                var result = item.Fields["Default Value"].Value;
                //act

                //assert
                Assert.True(Value);
                Assert.Equal(expectedValue, result);
            }
        }

        [Fact]
        public void InitializeValue_Default_ReturnsTrue()
        {
            //arrange
            const string testValue = "1";

            //act
            InitializeValue(testValue);

            //assert
            Assert.True(Value);
        }

        [Theory]
        [InlineData("isDevelopment")]
        [InlineData("isPhase")]
        [InlineData("isProperty")]
        [InlineData("noDevelopmentIdInQs")]
        [InlineData("noMatchInTemplate")]
        public void SetShowCheckbox_Default_ReturnsFalse(string testCheck)
        {
            //arrange
            const bool testValue = true;
            ID templateId = null;
            switch (testCheck)
            {
                case "isDevelopment":
                    templateId = Templates.Pages.DevelopmentPage.ID;
                    break;
                case "isPhase":
                    templateId = Templates.Pages.PhasePage.ID;
                    break;
                case "isProperty":
                case "noDevelopmentIdInQs":
                    templateId = Templates.Pages.PropertyPage.ID;
                    break;
                case "noMatchInTemplate":
                    templateId = ID.NewID;
                    break;
            }

            var dbItem = new DbItem("page", ID.NewID, templateId)
               {
                   new DbField("pageCheckbox", Templates.Pages.DevelopmentPage.Fields.SetRequestBrochure)
                   {
                       Value = testValue.ToString()
                   }
               };

            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            var queryString = string.Empty;
            if (!testCheck.Equals("noDevelopmentIdInQs"))
            {
                queryString =
                    $"{Foundation.BumbleBeeScSettings.Constants.QueryStrings.DevelopmentId}={_developmentId}&{Foundation.BumbleBeeScSettings.Constants.QueryStrings.FormMode}";
            }

            SetHttpContext(queryString);

            var siteContext = GetSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = item;

                if (testCheck.Equals("isProperty"))
                {
                    var dbPropertyItem = new DbItem("property", _developmentId, Templates.Pages.PropertyPage.ID)
                    {
                        new DbField("Checkbox", Templates.Pages.DevelopmentPage.Fields.SetRequestBrochure)
                        {
                            Value = testValue.ToString()
                        }
                    };

                    _db.Add(dbPropertyItem);
                }

                //act
                var result = SetShowCheckbox(Templates.Pages.DevelopmentPage.Fields.SetRequestView);

                //assert
                Assert.False(result);
            }
        }

        [Fact]
        public void SetShowCheckbox_NoFormQs_ReturnsFalse()
        {
            //arrange
            const string queryString = Foundation.BumbleBeeScSettings.Constants.QueryStrings.FormMode + "=test";
            SetHttpContext(queryString);
            //act
            var result = SetShowCheckbox(Templates.Pages.DevelopmentPage.Fields.SetRequestView);

            //assert
            Assert.False(result);
        }

        [Fact]
        public void SetShowCheckbox_ContextItemNull_ReturnsFalse()
        {
            //arrange
            SetHttpContext();
            //act
            var result = SetShowCheckbox(Templates.Pages.DevelopmentPage.Fields.SetRequestView);

            //assert
            Assert.False(result);
        }

        private static void SetHttpContext(string queryString = "")
        {
            var request = new HttpRequest("", "http://tempuri.org", queryString)
            {
                Browser = new HttpBrowserCapabilities
                {
                    Capabilities = new Dictionary<string, string> { ["browser"] = "chrome" }
                }
            };


            HttpContext.Current = new HttpContext(
                request,
                new HttpResponse(new StringWriter())
            );
        }

        private static FakeSiteContext GetSiteContext(string extraRootPath = "")
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary
            {
                ["database"] = "master",
                ["rootPath"] = "/sitecore/content" + extraRootPath,
                ["startItem"] = "/Home",
                ["scheme"] = "https",
                ["name"] = "websiteName",
                ["enableWebEdit"] = "false"
            });
        }
    }
}
