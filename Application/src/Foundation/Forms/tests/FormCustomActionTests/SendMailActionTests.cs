using BG.Foundation.Forms.CustomFields;
using BG.Foundation.Forms.FormCustomAction;
using BG.Foundation.Forms.Models;
using NSubstitute;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.ExperienceForms.Models;
using Sitecore.ExperienceForms.Mvc.Models.Fields;
using Sitecore.ExperienceForms.Processing;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Web;
using Xunit;
using Sitecore.Configuration;
using System.Linq;

namespace BG.Foundation.Forms.Tests.FormCustomActionTests
{
    public class SendMailActionTests : IDisposable
    {
        private const string ExpectedPath = "~/attachments";
        private const string FileName = "test1";

        private readonly ISubmitActionData _submitActionData;
        private readonly Db _db;

        private List<string> restrictedWords;
        private List<string> allowDomains;

        public SendMailActionTests()
        {
            _db = new Db();
            _submitActionData = Substitute.For<ISubmitActionData>();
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
        public void Execute_Default_ReturnsData()
        {
            //arrange
            _submitActionData.Name = "SendMail";
            _submitActionData.DisplayName = "Send mail";
            _submitActionData.ErrorMessage = "error";
            _submitActionData.ItemId = ID.NewID.ToString();

            SetHttpContext();

            var substitutePostedFile = Substitute.For<HttpPostedFileBase>();
            substitutePostedFile.FileName.ReturnsForAnyArgs($"{FileName}.pdf");
            substitutePostedFile.InputStream.ReturnsForAnyArgs(new MemoryStream());
            _ = new SendMailAction(_submitActionData);

            var sendMailActionModel = new SendMailActionData()
            {
                ReferenceId = Guid.NewGuid()
            };

            var messageModelItem = SetTestItem(sendMailActionModel.ReferenceId.ToString());

            var formSubmitContext = SetFormFields(messageModelItem, substitutePostedFile);

            var siteContext = GetSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = messageModelItem;

                var fakeClass = (SendMailAction)FormatterServices
                    .GetSafeUninitializedObject(typeof(SendMailAction));
                var method = fakeClass.GetType()
                    .GetMethod("Execute",
                        BindingFlags.Instance | BindingFlags.NonPublic);
                var arguments = new object[] { sendMailActionModel, formSubmitContext };

                // Act:
                if (method != null)
                {
                    method.Invoke(fakeClass, arguments);
                }

                //assert
                Assert.NotNull(method);
            }
            Assert.NotNull(formSubmitContext);
        }

        [Fact]
        public void Execute_Default_ReturnsNotNull()
        {
            //arrange
            SetHttpContext();
            _ = new SendMailAction(_submitActionData);

            var sendMailActionModel = new SendMailActionData()
            {
                ReferenceId = Guid.NewGuid()
            };

            var messageModelItem = SetTestItem(sendMailActionModel.ReferenceId.ToString(), false);

            var formSubmitContext = SetFormFields(messageModelItem, null);

            var siteContext = GetSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = messageModelItem;

                var fakeClass = (SendMailAction)FormatterServices
                    .GetSafeUninitializedObject(typeof(SendMailAction));
                var method = fakeClass.GetType()
                    .GetMethod("Execute",
                        BindingFlags.Instance | BindingFlags.NonPublic);
                var arguments = new object[] { sendMailActionModel, formSubmitContext };

                // Act:
                if (method != null)
                {
                    method.Invoke(fakeClass, arguments);
                }

                //assert
                Assert.NotNull(method);
            }
            Assert.NotNull(formSubmitContext);
        }

        [Fact]
        public void Execute_NullData_ReturnsFalse()
        {
            var buttonId = ID.NewID.ToString();

            var formSubmitContext = Substitute.For<FormSubmitContext>(buttonId);

            var siteContext = GetSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = null;

                var fakeClass = (SendMailAction)FormatterServices
                    .GetSafeUninitializedObject(typeof(SendMailAction));
                var method = fakeClass.GetType()
                    .GetMethod("Execute",
                        BindingFlags.Instance | BindingFlags.NonPublic);
                var arguments = new object[] { null, formSubmitContext };

                // Act:
                if (method != null)
                {
                    var result = method.Invoke(fakeClass, arguments);

                    Assert.False((bool)result);
                }

                //assert
                Assert.NotNull(method);
            }
        }

        [Fact]
        public void Execute_NullContextItem_ReturnsFalse()
        {
            var sendMailActionModel = new SendMailActionData()
            {
                ReferenceId = Guid.NewGuid()
            };

            var formSubmitContext = SetFormFields(null, null);

            var siteContext = GetSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = null;

                var fakeClass = (SendMailAction)FormatterServices
                    .GetSafeUninitializedObject(typeof(SendMailAction));
                var method = fakeClass.GetType()
                    .GetMethod("Execute",
                        BindingFlags.Instance | BindingFlags.NonPublic);
                var arguments = new object[] { sendMailActionModel, formSubmitContext };

                // Act:
                if (method != null)
                {
                    var result = method.Invoke(fakeClass, arguments);

                    Assert.False((bool)result);
                }

                //assert
                Assert.NotNull(method);
            }
            Assert.NotNull(formSubmitContext);

        }

        [Fact]
        public void IsSpam_RestrictedWords()
        {
            var siteContext = GetSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = null;

                var fakeClass = (SendMailAction)FormatterServices
                    .GetSafeUninitializedObject(typeof(SendMailAction));

                var methodIsSpam = fakeClass.GetType()
                   .GetMethod("IsSpam",
                       BindingFlags.Instance | BindingFlags.NonPublic);

                string enquiry = "testWord";
                restrictedWords = new List<string> { "testWord", "testWord2"};
                allowDomains = new List<string>();
                var argumentsIsSpam = new object[] { enquiry, restrictedWords, allowDomains, true };
                                
            // Act:
            if (methodIsSpam != null)
                {
                    var result = methodIsSpam.Invoke(fakeClass, argumentsIsSpam);

                    Assert.True((bool)result);
                }
            }
        }

        [Fact]
        public void IsSpam_EmptyRestrictedWordsAndAllowDomains()
        {
            var siteContext = GetSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = null;

                var fakeClass = (SendMailAction)FormatterServices
                    .GetSafeUninitializedObject(typeof(SendMailAction));

                var methodIsSpam = fakeClass.GetType()
                   .GetMethod("IsSpam",
                       BindingFlags.Instance | BindingFlags.NonPublic);

                string enquiry = "testWord";
                restrictedWords = new List<string>();
                allowDomains = new List<string>();
                var argumentsIsSpam = new object[] { enquiry, restrictedWords, allowDomains, true };

                // Act:
                if (methodIsSpam != null)
                {
                    var result = methodIsSpam.Invoke(fakeClass, argumentsIsSpam);

                    Assert.False((bool)result);
                }
            }
        }

        [Fact]
        public void IsSpam_AllowDomainsHttps()
        {
            var siteContext = GetSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = null;

                var fakeClass = (SendMailAction)FormatterServices
                    .GetSafeUninitializedObject(typeof(SendMailAction));

                var methodIsSpam = fakeClass.GetType()
                   .GetMethod("IsSpam",
                       BindingFlags.Instance | BindingFlags.NonPublic);

                string enquiry = "testWord https://www.bberkeleygroup.co.uk/buying-with-us";
                restrictedWords = new List<string> ();
                allowDomains = new List<string> { "berkeleygroup.co.uk" };
                var argumentsIsSpam = new object[] { enquiry, restrictedWords, allowDomains, true };

                // Act:
                if (methodIsSpam != null)
                {
                    var result = methodIsSpam.Invoke(fakeClass, argumentsIsSpam);

                    Assert.True((bool)result);
                }
            }
        }

        [Fact]
        public void IsSpam_AllowDomainsHttp()
        {
            var siteContext = GetSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = null;

                var fakeClass = (SendMailAction)FormatterServices
                    .GetSafeUninitializedObject(typeof(SendMailAction));

                var methodIsSpam = fakeClass.GetType()
                   .GetMethod("IsSpam",
                       BindingFlags.Instance | BindingFlags.NonPublic);

                string enquiry = "testWord http://www.bberkeleygroup.co.uk/buying-with-us";
                restrictedWords = new List<string>();
                allowDomains = new List<string> { "berkeleygroup.co.uk" };
                var argumentsIsSpam = new object[] { enquiry, restrictedWords, allowDomains, true };

                // Act:
                if (methodIsSpam != null)
                {
                    var result = methodIsSpam.Invoke(fakeClass, argumentsIsSpam);

                    Assert.True((bool)result);
                }
            }
        }

        [Fact]
        public void IsSpam_AllowDomainsWithoutHttpsOrHttp()
        {
            var siteContext = GetSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = null;

                var fakeClass = (SendMailAction)FormatterServices
                    .GetSafeUninitializedObject(typeof(SendMailAction));

                var methodIsSpam = fakeClass.GetType()
                   .GetMethod("IsSpam",
                       BindingFlags.Instance | BindingFlags.NonPublic);

                string enquiry = "testWord https://bberkeleygroup.co.uk/buying-with-us";
                restrictedWords = new List<string>();
                allowDomains = new List<string> { "berkeleygroup.co.uk" };
                var argumentsIsSpam = new object[] { enquiry, restrictedWords, allowDomains, true };

                // Act:
                if (methodIsSpam != null)
                {
                    var result = methodIsSpam.Invoke(fakeClass, argumentsIsSpam);

                    Assert.True((bool)result);
                }
            }
        }

        [Fact]
        public void IsSpam_SpamControlUnchecked()
        {
            var siteContext = GetSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = null;

                var fakeClass = (SendMailAction)FormatterServices
                    .GetSafeUninitializedObject(typeof(SendMailAction));

                var methodIsSpam = fakeClass.GetType()
                   .GetMethod("IsSpam",
                       BindingFlags.Instance | BindingFlags.NonPublic);

                string enquiry = "testWord http://www.google.com/";
                restrictedWords = new List<string>();
                allowDomains = new List<string> { "berkeleygroup.co.uk" };
                var argumentsIsSpam = new object[] { enquiry, restrictedWords, allowDomains, false };

                // Act:
                if (methodIsSpam != null)
                {
                    var result = methodIsSpam.Invoke(fakeClass, argumentsIsSpam);

                    Assert.False((bool)result);
                }
            }
        }

        private void SetItemsForSpam()
        {
            var restrictedWordsStrings = new NameValueCollection { { "word1", "testtext" }, { "word2", "my-second-value" } };
            var allowedDomainsStrings = new NameValueCollection { { "http", "http" } };

            var dbHomeItem = new DbItem("Home", new ID())
            {
                new DbItem("SiteSettings", new ID(), TemplateIDs.Folder)
                {
                    new DbItem("Forms", new ID(), TemplateIDs.Folder)
                    {
                        new DbItem("RestrictedWords", new ID(), Templates.RestrictedWordsItem.ID)
                        {
                            new DbField("RestrictedWords", Templates.RestrictedWordsItem.Fields.RestrictedWords)
                            {
                                Value = restrictedWordsStrings.ToString()
                            }
                        },
                        new DbItem("AllowDomains", new ID(), TemplateIDs.Folder)
                        {
                            new DbField("AllowDomains", Templates.AllowDomainsItem.Fields.AllowDomains)
                            {
                                Value = allowedDomainsStrings.ToString()
                            }
                        }
                    }
                }
            };

            _db.Add(dbHomeItem);
        }       

        private static void SetHttpContext()
        {
            var httpRequest = new HttpRequest("", "http://tempuri.org", string.Empty)
            {
                Browser = new HttpBrowserCapabilities
                {
                    Capabilities = new Dictionary<string, string> { ["browser"] = "chrome" }
                }
            };
            var httpResponse = new HttpResponse(new StringWriter());
            var httpContext = new HttpContext(httpRequest, httpResponse);
            var httpContextBase = Substitute.For<HttpContextBase>();

            HttpContext.Current = httpContext;
            httpContextBase.Server.MapPath(ExpectedPath).ReturnsForAnyArgs(ExpectedPath.Replace("/", @"\"));
        }

        private static FakeSiteContext GetSiteContext(string extraRootPath = "")
        {
            // Arrange
            return new FakeSiteContext(new Sitecore.Collections.StringDictionary()
            {
                ["database"] = "master",
                ["rootPath"] = "/sitecore/content" + extraRootPath,
                ["startItem"] = "/Home",
                ["scheme"] = "https",
                ["name"] = "websiteName"
            });
        }

        private Item SetTestItem(string id, bool useRteBody = true)
        {

            var dbItem = new DbItem("ContextItem", new ID(id))
            {
                new DbField("Subject", Templates.EmailTemplate.SubjectFieldID)
                {
                    Value = "test subject {{ReplaceWithNothing}}"
                },
                new DbField("To", Templates.EmailTemplate.ToFieldID)
                {
                    Value = "a@a.com,b@b.com"
                },
                new DbField("From", Templates.EmailTemplate.FromFieldID)
                {
                    Value = "from@c.com"
                },
                new DbField("CC", Templates.EmailTemplate.CCFieldID)
                {
                    Value = "cc@d.com"
                },
                new DbField("Bcc", Templates.EmailTemplate.BCCFieldID)
                {
                    Value = "bcc@d.com"
                },
                new DbField("bodyRte", Templates.EmailTemplate.BodyRichTextFieldID)
                {
                    Value =useRteBody ? @"<h1>title</h1><p>hello {{ReplaceWithNothing}} test lorem ipsum</p>" : string.Empty
                },
                new DbField("bodyText", Templates.EmailTemplate.BodyTextTextFieldID)
                {
                    Value ="test text"
                },

            };
            _db.Add(dbItem);

            return _db.GetItem(dbItem.ID);
        }

        private static FormSubmitContext SetFormFields(Item messageModelItem, HttpPostedFileBase postedFile)
        {
            var buttonId = ID.NewID.ToString();

            var formSubmitContext = Substitute.For<FormSubmitContext>(buttonId);


            var stringInputViewModel = new StringInputViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = "textbox",
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "test",
                Value = messageModelItem != null ? messageModelItem.Fields[Templates.EmailTemplate.SubjectFieldID].Value : "test"
            };

            formSubmitContext.Fields.Add(stringInputViewModel);

            var listStringInputViewModel = new ListBoxViewModel()
            {
                AllowSave = true,
                ItemId = ID.NewID.ToString(),
                Name = "List",
                TemplateId = ID.NewID.ToString(),
                Title = "test",
                Value = new List<string>()
                {
                    "test",
                    "tes2"
                }
            };
            formSubmitContext.Fields.Add(listStringInputViewModel);

            var boolInputViewModel = new CheckBoxViewModel()
            {
                AllowSave = true,
                ItemId = ID.NewID.ToString(),
                Name = "List",
                TemplateId = ID.NewID.ToString(),
                Title = "test",
                Value = false
            };
            formSubmitContext.Fields.Add(boolInputViewModel);


            var dateTimeInputViewModel = new DateViewModel()
            {
                AllowSave = true,
                ItemId = ID.NewID.ToString(),
                Name = "datetime",
                TemplateId = ID.NewID.ToString(),
                Title = "test",
                Value = DateTime.Now
            };
            formSubmitContext.Fields.Add(dateTimeInputViewModel);

            var doubleInputViewModel = new NumberViewModel()
            {
                AllowSave = true,
                ItemId = ID.NewID.ToString(),
                Name = "datetime2",
                TemplateId = ID.NewID.ToString(),
                Title = "test2",
                Value = 2.0
            };
            formSubmitContext.Fields.Add(doubleInputViewModel);

            var attachment = new FileUpload()
            {
                File = postedFile,
                AllowSave = true,
                FieldTypeItemId = ID.NewID.ToString(),
                ItemId = ID.NewID.ToString(),
                Name = "test name",
                Title = "test title",
                TemplateId = ID.NewID.ToString(),
            };
            formSubmitContext.Fields.Add(attachment);
            return formSubmitContext;
        }
    }
}
