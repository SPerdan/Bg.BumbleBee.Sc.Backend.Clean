using BG.Foundation.Forms.CustomFields;
using BG.Foundation.SessionManager.Models;
using BG.Foundation.SessionManager.Services;
using BG.Foundation.SessionManager.Tests.Mocks;
using Newtonsoft.Json;
using NSubstitute;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using Xunit;

namespace BG.Foundation.Forms.Tests.CustomFieldsTests
{
    public class RichTextTests : RichText, IDisposable
    {
        private readonly Db _db;
        private readonly ISessionManagerService _substituteSessionManagerService;

        public RichTextTests()
        {
            _db = new Db();
            _substituteSessionManagerService = Substitute.For<ISessionManagerService>();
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
        public void InitItemProperties_Default_ExperienceFormsEditMode_True()
        {
            var siteContext = BG.Foundation.Forms.Tests.Helpers.Helper.SetFakeContext();
            MockHttpContext.MockHttpContextCurrent();
            const string testValue = "test value";
            var dbItem = new DbItem("Item", ID.NewID)
            {
                new DbField("HtmlTextField", Templates.CustomFormHtmlAreaField.HtmlTextfieldID)
                {
                    Value = testValue
                },
                new DbField("ScriptTextField", Templates.CustomFormHtmlAreaField.ScriptTextfieldID)
                {
                    Value=Constants.SitecoreFromsConstants.ScriptToken
                }
            };

            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            //Prepare what we need to insert into template - GtmLeadDataModel and add it to session
            var mockData = new GtmLeadDataModel();
            string dataJson = JsonConvert.SerializeObject(mockData);

            const string queryString = "sc_formmode" + "=test";
            SetHttpContext(queryString);

            using (new SiteContextSwitcher(siteContext))
            {
                InitItemProperties(item);
            }

            Assert.Null(Script);
            Assert.NotNull(Html);
            Assert.Equal(testValue, Html);
        }

        [Fact]
        public void InitItemProperties_Default_NoValue()
        {
            var siteContext = BG.Foundation.Forms.Tests.Helpers.Helper.SetFakeContext();
            MockHttpContext.MockHttpContextCurrent();
            const string testValue = "test value";
            var dbItem = new DbItem("Item", ID.NewID)
            {
                new DbField("HtmlTextField", Templates.CustomFormHtmlAreaField.HtmlTextfieldID)
                {
                    Value = testValue
                },
                new DbField("ScriptTextField", Templates.CustomFormHtmlAreaField.ScriptTextfieldID)
                {
                    Value=Constants.SitecoreFromsConstants.ScriptToken
                }
            };

            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            //Prepare what we need to insert into template - GtmLeadDataModel and add it to session
            var mockData = new GtmLeadDataModel();
            string dataJson = JsonConvert.SerializeObject(mockData);

            using (new SiteContextSwitcher(siteContext))
            {
                InitItemProperties(item);
            }

            Assert.NotNull(Script);
            Assert.NotNull(Html);
            Assert.Equal(testValue, Html);
        }

        [Fact]
        public void InitItemProperties_Default_ScriptEmpty()
        {
            var siteContext = BG.Foundation.Forms.Tests.Helpers.Helper.SetFakeContext();
            MockHttpContext.MockHttpContextCurrent();
            const string testValue = "test value";
            var dbItem = new DbItem("Item", ID.NewID)
            {
                new DbField("HtmlTextField", Templates.CustomFormHtmlAreaField.HtmlTextfieldID)
                {
                    Value = testValue
                },
                new DbField("ScriptTextField", Templates.CustomFormHtmlAreaField.ScriptTextfieldID)
                {
                    Value= ""
                }
            };

            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            //Prepare what we need to insert into template - GtmLeadDataModel and add it to session
            var mockData = new GtmLeadDataModel();
            HttpContext.Current.Session[BG.Foundation.SessionManager.Constants.SessionKeys.GmtLeadDataKey] = mockData;
            string dataJson = JsonConvert.SerializeObject(mockData);

            using (new SiteContextSwitcher(siteContext))
            {
                InitItemProperties(item);
            }

            Assert.Null(Script);
            Assert.NotNull(Html);
            Assert.Equal(testValue, Html);
        }

        [Fact]
        public void InitItemProperties_Default_Data()
        {
            var siteContext = BG.Foundation.Forms.Tests.Helpers.Helper.SetFakeContext();
            MockHttpContext.MockHttpContextCurrent();
            const string testValue = "test value";
            var dbItem = new DbItem("Item", ID.NewID)
            {
                new DbField("HtmlTextField", Templates.CustomFormHtmlAreaField.HtmlTextfieldID)
                {
                    Value = testValue
                },
                new DbField("ScriptTextField", Templates.CustomFormHtmlAreaField.ScriptTextfieldID)
                {
                    Value=Constants.SitecoreFromsConstants.ScriptToken
                }
            };

            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            //Prepare what we need to insert into template - GtmLeadDataModel and add it to session
            var mockData = new GtmLeadDataModel();
            HttpContext.Current.Session[BG.Foundation.SessionManager.Constants.SessionKeys.GmtLeadDataKey] = mockData;
            string dataJson = JsonConvert.SerializeObject(mockData);

            using (new SiteContextSwitcher(siteContext))
            {
                InitItemProperties(item);
            }

            Assert.NotNull(Script);
            Assert.NotNull(Html);
            Assert.Equal(testValue, Html);
            Assert.Equal(dataJson, Script);
        }


        [Fact]
        public void UpdateItemFields_Default_NoValue()
        {
            const string expectedValue = "new value";
            const string testValue = "test value";
            const string testScriptValue = "{{FORM_LEAD_DATA}}";
            //For script
            var siteContext = BG.Foundation.Forms.Tests.Helpers.Helper.SetFakeContext();
            MockHttpContext.MockHttpContextCurrent();
            var gmtData = new GtmLeadDataModel();
            HttpContext.Current.Session[BG.Foundation.SessionManager.Constants.SessionKeys.GmtLeadDataKey] = gmtData;
            //End
            var dbItem = new DbItem("Item", ID.NewID)
            {
                new DbField("HtmlTextField", Templates.CustomFormHtmlAreaField.HtmlTextfieldID)
                {
                    Value = testValue
                },
                new DbField("MultilistField", Templates.CustomFormHtmlAreaField.ScriptTextfieldID)
                {
                    Value = testScriptValue
                }
            };

            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            using (new Sitecore.SecurityModel.SecurityDisabler())
            {
                item.Editing.BeginEdit();

                using (new SiteContextSwitcher(siteContext))
                {
                    InitItemProperties(item);
                }
                Html = expectedValue;
                UpdateItemFields(item);

                item.Editing.EndEdit();

                var result = item.Fields["HtmlTextField"].Value;
                Assert.NotNull(result);
                Assert.Equal(expectedValue, result);
            }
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
    }
}
