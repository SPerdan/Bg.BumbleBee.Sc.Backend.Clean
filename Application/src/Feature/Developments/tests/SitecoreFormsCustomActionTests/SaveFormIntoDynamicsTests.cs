using BG.Feature.Developments.CustomFields;
using BG.Feature.Developments.Models.DynamicsPhasesSearch;
using BG.Feature.Developments.Services;
using BG.Feature.Developments.SitecoreFormsCustomAction;
using BG.Feature.Developments.Tests.Helpers;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.CookiesManager.Services;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.ExternalWebAPI.Services;
using BG.Foundation.MailNotifications.Models;
using NSubstitute;
using Sitecore;
using Sitecore.ContentSearch.Utilities;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.ExperienceForms.Models;
using Sitecore.ExperienceForms.Mvc.Models.Fields;
using Sitecore.ExperienceForms.Processing;
using Sitecore.FakeDb;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Web.Mvc;
using Xunit;

namespace BG.Feature.Developments.Tests.SitecoreFormsCustomActionTests
{
    public class SaveFormIntoDynamicsTests : IDisposable
    {
        private readonly ISubmitActionData _submitActionData;
        private readonly ICookiesService _cookiesService;
        private readonly IConnectToDynamicsServices _connectToDynamicsServices;
        private readonly IDictionaryExtensions _dictionaryExtensions;
        private readonly IDynamicsPhasesSearchService _dynamicsPhasesSearchService;
        private readonly Db _db;
        private const string TrackingDetails = "utm_source=online";
        private const string RegisterInterestFormEmailTemplatePath = "/sitecore/content/RegisterInterestFormEmailTemplate";
        private const string RegisterUserInterestFormEmailTemplatePath = "/sitecore/content/RegisterUserInterestFormEmailTemplate";
        private readonly ID _dynamicsPropertyId;
        private readonly ID _dynamicsDevelopmentId;
        private readonly ID _dynamicsPhaseId;

        public SaveFormIntoDynamicsTests()
        {
            _db = new Db();
            _dynamicsPropertyId = ID.NewID;
            _dynamicsDevelopmentId = ID.NewID;
            _dynamicsPhaseId = ID.NewID;
            _submitActionData = Substitute.For<ISubmitActionData>();
            _cookiesService = Substitute.For<ICookiesService>();
            _connectToDynamicsServices = Substitute.For<IConnectToDynamicsServices>();
            _dictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            _dynamicsPhasesSearchService = Substitute.For<IDynamicsPhasesSearchService>();

            var dependencyResolver = Substitute.For<IDependencyResolver>();
            dependencyResolver.GetService<ICookiesService>().Returns(_cookiesService);
            dependencyResolver.GetService<IConnectToDynamicsServices>().Returns(_connectToDynamicsServices);
            dependencyResolver.GetService<IDictionaryExtensions>().Returns(_dictionaryExtensions);
            dependencyResolver.GetService<IDynamicsPhasesSearchService>().Returns(_dynamicsPhasesSearchService);
            DependencyResolver.SetResolver(dependencyResolver);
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

        [Theory]
        [InlineData("development")]
        [InlineData("phase")]
        [InlineData("landing")]
        public void Execute_Default_ReturnsData(string testCheck)
        {
            SetSubmitActionData();

            var currentItem = SetContextItem(testCheck);

            FormsHelper.SetHttpContext();
            _ = new SaveFormIntoDynamics(_submitActionData);

            var contactTypeList = new List<string>()
            {
                "Post",
                "Text"
            };

            var formSubmitContext = SetFormFields(currentItem, contactTypeList, true);

            var siteContext = FormsHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = currentItem;

                SetConfigAndEmailTemplates();

                var fakeClass = (SaveFormIntoDynamics)FormatterServices.GetSafeUninitializedObject(typeof(SaveFormIntoDynamics));
                var method = fakeClass.GetType().GetMethod("Execute", BindingFlags.Instance | BindingFlags.NonPublic);
                var arguments = new object[] { string.Empty, formSubmitContext };

                _cookiesService
                    .GetCookieValue(Foundation.CookiesManager.Constants.CookieSettings.TrackingDetailsCookie.Name)
                    .ReturnsForAnyArgs(TrackingDetails);

                _connectToDynamicsServices.SendDataToDynamics("", new EmailMessage()).ReturnsForAnyArgs(false);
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
        public void Execute_Property_ReturnsData()
        {
            SetSubmitActionData();

            var currentItem = SetContextItem("property");
            var querystring = $"{Foundation.BumbleBeeScSettings.Constants.QueryStrings.DevelopmentId}={_dynamicsDevelopmentId}&{Foundation.BumbleBeeScSettings.Constants.QueryStrings.PropertyId}={_dynamicsPropertyId}";

            FormsHelper.SetHttpContext(querystring);
            _ = new SaveFormIntoDynamics(_submitActionData);

            var formSubmitContext = SetFormFields(currentItem, new List<string>());

            var siteContext = FormsHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = currentItem;

                SetConfigAndEmailTemplates();

                var indexItems = GetPhaseItemsFromIndex().ToList();

                var query = new DynamicsPhasesQuery()
                {
                    PhaseId = IdHelper.NormalizeGuid(indexItems.FirstOrDefault()?.PhaseId)
                };

                _dynamicsPhasesSearchService.SearchDynamicsPhase(query).ReturnsForAnyArgs(new DynamicsPhaseItem()
                {
                    Id = _dynamicsPhaseId
                });

                var fakeClass = (SaveFormIntoDynamics)FormatterServices.GetSafeUninitializedObject(typeof(SaveFormIntoDynamics));
                var method = fakeClass.GetType().GetMethod("Execute", BindingFlags.Instance | BindingFlags.NonPublic);
                var arguments = new object[] { string.Empty, formSubmitContext };

                _connectToDynamicsServices.SendDataToDynamics("", new EmailMessage()).ReturnsForAnyArgs(false);
                _cookiesService
                    .GetCookieValue(Foundation.CookiesManager.Constants.CookieSettings.TrackingDetailsCookie.Name)
                    .ReturnsForAnyArgs(TrackingDetails);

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
        public void Execute_PropertyRelatedPhaseEmptyId_ReturnsData()
        {
            SetSubmitActionData();

            var dbDynamicDevelopmentItem = new DbItem("dynamicDevelopmentItem", _dynamicsDevelopmentId, ID.NewID)
                {
                    new DbField("marketingName", Templates.DynamicsData.Development.Fields.DevelopmentMarketingName)
                    {
                        Value = "related marketing name"
                    }
                };

            _db.Add(dbDynamicDevelopmentItem);

            var dbDynamicPropertyItem = new DbItem("dynamicPropertyItem", _dynamicsPropertyId, ID.NewID)
                    {
                        new DbField("dynamics developmentId", Templates.DynamicsData.Property.Fields.DevelopmentID)
                        {
                            Value = _dynamicsDevelopmentId.ToString()
                        },
                        new DbField("plotcode", Templates.DynamicsData.Property.Fields.PlotCode)
                        {
                            Value = "p111"
                        },
                        new DbField("plotcode", Templates.DynamicsData.Property.Fields.SiteCode)
                        {
                            Value = "s111"
                        },
                        new DbField("relatedphaseId", Templates.DynamicsData.Property.Fields.PhaseID)
                        {
                            Value =  string.Empty
                        }
                    };
            _db.Add(dbDynamicPropertyItem);

            var dbPropertyItem = new DbItem("Propertyage", ID.NewID, Templates.Pages.PropertyPage.ID);
            _db.Add(dbPropertyItem);

            var currentItem = _db.GetItem(dbPropertyItem.ID);
            var querystring = $"{Foundation.BumbleBeeScSettings.Constants.QueryStrings.DevelopmentId}={_dynamicsDevelopmentId}&{Foundation.BumbleBeeScSettings.Constants.QueryStrings.PropertyId}={_dynamicsPropertyId}";
            FormsHelper.SetHttpContext(querystring);
            _ = new SaveFormIntoDynamics(_submitActionData);

            var formSubmitContext = SetFormFields(currentItem, new List<string>());

            var siteContext = FormsHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = currentItem;
                SetConfigAndEmailTemplates();

                var fakeClass = (SaveFormIntoDynamics)FormatterServices.GetSafeUninitializedObject(typeof(SaveFormIntoDynamics));
                var method = fakeClass.GetType().GetMethod("Execute", BindingFlags.Instance | BindingFlags.NonPublic);
                var arguments = new object[] { string.Empty, formSubmitContext };

                _connectToDynamicsServices.SendDataToDynamics("", new EmailMessage()).ReturnsForAnyArgs(false);
                _cookiesService
                    .GetCookieValue(Foundation.CookiesManager.Constants.CookieSettings.TrackingDetailsCookie.Name)
                    .ReturnsForAnyArgs(TrackingDetails);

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
        public void Execute_CurrentPageNull_ThrowsException()
        {
            var currentItem = SetContextItem("development");
            var contactTypeList = new List<string>()
            {
                "Post",
                "Text"
            };
            var formSubmitContext = SetFormFields(currentItem, contactTypeList);
            var siteContext = FormsHelper.SetFakeContext();

            using (new SiteContextSwitcher(siteContext))
            {
                var fakeClass = (SaveFormIntoDynamics)FormatterServices.GetSafeUninitializedObject(typeof(SaveFormIntoDynamics));
                var method = fakeClass.GetType().GetMethod("Execute", BindingFlags.Instance | BindingFlags.NonPublic);
                var arguments = new object[] { string.Empty, formSubmitContext };

                if (method != null)
                {
                    Assert.ThrowsAny<Exception>(() => method.Invoke(fakeClass, arguments));
                }
                //assert
                Assert.NotNull(method);
            }

            Assert.NotNull(formSubmitContext);
        }

        [Fact]
        public void Execute_QsEmpty_ReturnsNotNull()
        {
            var querystring = $"{Foundation.BumbleBeeScSettings.Constants.QueryStrings.DevelopmentId}=&{Foundation.BumbleBeeScSettings.Constants.QueryStrings.PropertyId}=";

            var currentItem = SetContextItem("property");
            FormsHelper.SetHttpContext(querystring);

            var formSubmitContext = SetFormFields(currentItem, new List<string>());
            var siteContext = FormsHelper.SetFakeContext();

            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = currentItem;
                _connectToDynamicsServices.SendDataToDynamics("", new EmailMessage()).ReturnsForAnyArgs(false);
                var fakeClass = (SaveFormIntoDynamics)FormatterServices.GetSafeUninitializedObject(typeof(SaveFormIntoDynamics));
                var method = fakeClass.GetType().GetMethod("Execute", BindingFlags.Instance | BindingFlags.NonPublic);
                var arguments = new object[] { string.Empty, formSubmitContext };

                if (method != null)
                {
                    method.Invoke(fakeClass, arguments);
                }
                //assert
                Assert.NotNull(method);
            }
            Assert.NotNull(formSubmitContext);
        }

        [Theory]
        [InlineData("development")]
        [InlineData("phase")]
        [InlineData("landing")]
        public void GetRegisterInterestFormValues_Default_ReturnsData(string testCheck)
        {
            SetSubmitActionData();

            var currentItem = SetContextItem(testCheck);

            FormsHelper.SetHttpContext();
            _ = new SaveFormIntoDynamics(_submitActionData);

            var contactTypeList = new List<string>()
            {
                "Post",
                "Text"
            };

            var formSubmitContext = SetFormFields(currentItem, contactTypeList, true);

            var siteContext = FormsHelper.SetFakeContext();
            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = currentItem;

                SetConfigAndEmailTemplates();

                var fakeClass = (SaveFormIntoDynamics)FormatterServices.GetSafeUninitializedObject(typeof(SaveFormIntoDynamics));
                var method = fakeClass.GetType().GetMethod("GetRegisterInterestFormValues", BindingFlags.Static | BindingFlags.Instance | BindingFlags.NonPublic);
                var arguments = new object[] { currentItem, formSubmitContext };

                _cookiesService
                    .GetCookieValue(Foundation.CookiesManager.Constants.CookieSettings.TrackingDetailsCookie.Name)
                    .ReturnsForAnyArgs(TrackingDetails);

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

        private static FormSubmitContext SetFormFields(Item contextItem, List<string> contactTypeList, bool checkedRequestBrochure = false)
        {
            var buttonId = ID.NewID.ToString();

            var formSubmitContext = Substitute.For<FormSubmitContext>(buttonId);

            var developmentEmail = new StringInputViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = Constants.RegisterInterestForm.FormFieldsNames.DevelopmentEmail,
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "DevelopmentEmail",
                Value = "development@email.com"
            };
            formSubmitContext.Fields.Add(developmentEmail);

            var currentPageUrl = new StringInputViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = Constants.RegisterInterestForm.FormFieldsNames.CurrentPageUrl,
                TemplateId = ID.NewID.ToString(),
                Title = "CurrentPageUrl",
                Value = contextItem.Url()
            };
            formSubmitContext.Fields.Add(currentPageUrl);

            var dynamicDevelopmentId = new StringInputViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = Constants.RegisterInterestForm.FormFieldsNames.DynamicDevelopmentId,
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "dynamicDevelopmentId",
                Value = ID.NewID.ToString()
            };
            formSubmitContext.Fields.Add(dynamicDevelopmentId);

            var titleDropdownList = new DropDownListViewModel()
            {
                ItemId = ID.NewID.ToString(),
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "DevelopmentEmail",
                Value = new List<string>()
                {
                    "Chief",
                    "Seikh"
                }
            };
            formSubmitContext.Fields.Add(titleDropdownList);

            var firstName = new StringInputViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = Constants.RegisterInterestForm.FormFieldsNames.FirstName,
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "FirstName",
                Value = "crazy"
            };
            formSubmitContext.Fields.Add(firstName);

            var lastName = new StringInputViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = Constants.RegisterInterestForm.FormFieldsNames.Surname,
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "Surname",
                Value = "Surname"
            };
            formSubmitContext.Fields.Add(lastName);

            var emailAddress = new StringInputViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = Constants.RegisterInterestForm.FormFieldsNames.EmailAddress,
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "EmailAddress",
                Value = "user@email.com"
            };
            formSubmitContext.Fields.Add(emailAddress);

            var phoneNoOpt = new StringInputViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = Constants.RegisterInterestForm.FormFieldsNames.PhoneNoOpt,
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "PhoneNoOpt",
                Value = ""
            };
            formSubmitContext.Fields.Add(phoneNoOpt);

            var checkboxRequestViewing = new CheckBoxViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = Constants.RegisterInterestForm.FormFieldsNames.CheckboxRequestViewing,
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "CheckboxRequestViewing",
                Value = true
            };
            formSubmitContext.Fields.Add(checkboxRequestViewing);

            var checkBoxCallBack = new CheckBoxViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = Constants.RegisterInterestForm.FormFieldsNames.CheckBoxCallBack,
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "CheckBoxCallBack",
                Value = true
            };
            formSubmitContext.Fields.Add(checkBoxCallBack);

            var checkboxRequestBrochure = new CheckBoxViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = Constants.RegisterInterestForm.FormFieldsNames.CheckboxRequestBrochure,
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "CheckboxRequestBrochure",
                Value = checkedRequestBrochure
            };
            formSubmitContext.Fields.Add(checkboxRequestBrochure);

            var phoneNoMandatory = new StringInputViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = Constants.RegisterInterestForm.FormFieldsNames.PhoneNoMandatory,
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "PhoneNoMandatory",
                Value = "123456"
            };
            formSubmitContext.Fields.Add(phoneNoMandatory);

            var callbackTimeRadioButtons = new CheckBoxListViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = Constants.RegisterInterestForm.FormFieldsNames.CallbackTimeRadioButtons,
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "CallbackTimeRadioButtons",
                Value = new List<string>()
                {
                    "Morning",
                    "Evening"
                }
            };
            formSubmitContext.Fields.Add(callbackTimeRadioButtons);

            var brochures = new CheckboxListRequestBrochure()
            {
                ItemId = ID.NewID.ToString(),
                Name = Constants.RegisterInterestForm.FormFieldsNames.CheckboxListRequestBrochure,
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "CheckboxListRequestBrochure",
                Value = new List<string>()
                {
                    "Brochure1",
                    "Brochure2"
                }
            };
            formSubmitContext.Fields.Add(brochures);

            var firstAddressLine = new StringInputViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = Constants.RegisterInterestForm.FormFieldsNames.FirstAddressLine,
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "FirstAddressLine",
                Value = "address"
            };
            formSubmitContext.Fields.Add(firstAddressLine);

            var secondAddressLine = new StringInputViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = Constants.RegisterInterestForm.FormFieldsNames.SecondAddressLine,
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "SecondAddressLine",
                Value = "address2"
            };
            formSubmitContext.Fields.Add(secondAddressLine);

            var town = new StringInputViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = Constants.RegisterInterestForm.FormFieldsNames.Town,
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "Town",
                Value = "my Town"
            };
            formSubmitContext.Fields.Add(town);

            var county = new StringInputViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = Constants.RegisterInterestForm.FormFieldsNames.County,
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "County",
                Value = "my county"
            };
            formSubmitContext.Fields.Add(county);

            var postcode = new StringInputViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = Constants.RegisterInterestForm.FormFieldsNames.Postcode,
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "Postcode",
                Value = "zip223"
            };
            formSubmitContext.Fields.Add(postcode);

            var countries = new DropDownListViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = Constants.RegisterInterestForm.FormFieldsNames.Countries,
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "Countries",
                Value = new List<string>()
                {
                    "Country1",
                    "Country2"
                }
            };
            formSubmitContext.Fields.Add(countries);

            var enquirySubject = new StringInputViewModel()
            {
                ItemId = ID.NewID.ToString(),
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "EnquirySubject",
                Value = "EnquirySubject"
            };
            formSubmitContext.Fields.Add(enquirySubject);

            var agreeTerms = new CheckBoxViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = Constants.RegisterInterestForm.FormFieldsNames.AgreeTerms,
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "AgreeTerms",
                Value = true
            };
            formSubmitContext.Fields.Add(agreeTerms);

            var contactAboutNews = new CheckBoxViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = Constants.RegisterInterestForm.FormFieldsNames.ContactAboutNews,
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "ContactAboutNews",
                Value = true
            };
            formSubmitContext.Fields.Add(contactAboutNews);

            var contactList = new CheckBoxListViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = Constants.RegisterInterestForm.FormFieldsNames.ContactTypeList,
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "ContactTypeList",
                Value = contactTypeList
            };
            formSubmitContext.Fields.Add(contactList);

            var arrangeViewingDate = new DateViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = Constants.RegisterInterestForm.FormFieldsNames.ArrangeViewingDate,
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "arrangeViewingDate",
                Value = DateTime.Now.AddDays(2)
            };
            formSubmitContext.Fields.Add(arrangeViewingDate);

            var developmentMarketingName = new StringInputViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = "DevelopmentMarketingName",
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "DevelopmentMarketingName",
                Value = "Development Marketing Name"
            };
            formSubmitContext.Fields.Add(developmentMarketingName);

            var trackingDetails = new StringInputViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = "TrackingDetails",
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "TrackingDetails",
                Value = TrackingDetails
            };
            formSubmitContext.Fields.Add(trackingDetails);

            var propertyPlotCode = new StringInputViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = "PropertyPlotCode",
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "PropertyPlotCode",
                Value = ""
            };
            formSubmitContext.Fields.Add(propertyPlotCode);

            var propertySiteCode = new StringInputViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = "PropertySiteCode",
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "PropertySiteCode",
                Value = ""
            };
            formSubmitContext.Fields.Add(propertySiteCode);

            var phaseMarketingName = new StringInputViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = "PhaseMarketingName",
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "PhaseMarketingName",
                Value = ""
            };
            formSubmitContext.Fields.Add(phaseMarketingName);

            var visitType = new StringInputViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = Constants.RegisterInterestForm.FormFieldsNames.VisitType,
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "VisitType",
                Value = "VisitType"
            };
            formSubmitContext.Fields.Add(visitType);

            var recommendFriendEmail = new StringInputViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = Constants.RegisterInterestForm.FormFieldsNames.RecommendFriendEmail,
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "RecommendFriendEmail",
                Value = "RecommendFriendEmail"
            };
            formSubmitContext.Fields.Add(recommendFriendEmail);

            var gaClientID = new StringInputViewModel()
            {
                ItemId = ID.NewID.ToString(),
                Name = Constants.RegisterInterestForm.FormFieldsNames.GAClientID,
                TemplateId = ID.NewID.ToString(),
                AllowSave = true,
                Title = "GAClientID",
                Value = "GAClientID"
            };
            formSubmitContext.Fields.Add(gaClientID);

            return formSubmitContext;
        }

        private Item SetContextItem(string testCheck)
        {
            #region DynamicsFields

            var dbDynamicDevelopmentItem = new DbItem("dynamicDevelopmentItem", _dynamicsDevelopmentId, ID.NewID)
            {
                new DbField("marketingName", Templates.DynamicsData.Development.Fields.DevelopmentMarketingName)
                {
                    Value = "related marketing name"
                }
            };

            _db.Add(dbDynamicDevelopmentItem);

            var dbDynamicPhaseItem = new DbItem("dynamicPhaseItem", ID.NewID, ID.NewID)
            {
                new DbField("marketingName", Templates.DynamicsData.Phase.Fields.PhaseMarketingName)
                {
                    Value = "phase marketing name"
                }
            };

            _db.Add(dbDynamicPhaseItem);

            var dbDynamicPropertyItem = new DbItem("dynamicPropertyItem", _dynamicsPropertyId, ID.NewID)
            {
                new DbField("dynamics developmentId", Templates.DynamicsData.Property.Fields.DevelopmentID)
                {
                    Value = dbDynamicDevelopmentItem.ID.ToString()
                },
                new DbField("plotcode", Templates.DynamicsData.Property.Fields.PlotCode)
                {
                Value = "p111"
                },
                new DbField("sitecode", Templates.DynamicsData.Property.Fields.SiteCode)
                {
                    Value = "s111"
                },
                new DbField("relatedphaseId", Templates.DynamicsData.Property.Fields.PhaseID)
                {
                    Value =  _dynamicsPhaseId.ToString()
                }
            };
            _db.Add(dbDynamicPropertyItem);

            var dynamicsDevelopmentItem = _db.GetItem(dbDynamicDevelopmentItem.ID);
            var dynamicsPhaseItem = _db.GetItem(dbDynamicPhaseItem.ID);
            _ = _db.GetItem(dbDynamicPropertyItem.ID);

            #endregion DynamicsFields

            #region Items

            var dbDevelopmentItem = new DbItem("DevelopmentPage", ID.NewID, Templates.Pages.DevelopmentPage.ID)
            {
                new DbField("relatedDevelopment", Templates.Pages.DevelopmentPage.Fields.RelatedDevelopment)
                {
                    Value = dynamicsDevelopmentItem.ID.ToString()
                }
            };

            var dbPhaseItem = new DbItem("PhasePage", ID.NewID, Templates.Pages.PhasePage.ID)
            {
                new DbField("relatedPhase", Templates.Pages.PhasePage.Fields.RelatedPhase)
                {
                    Value = dynamicsPhaseItem.ID.ToString()
                }
            };

            var dbPropertyItem = new DbItem("Propertyage", ID.NewID, Templates.Pages.PropertyPage.ID);

            var dbLandingItem = new DbItem("LandingPage", ID.NewID, Templates.Pages.DevelopmentLandingPage.ID);

            dbDevelopmentItem.Add(dbPhaseItem);
            _db.Add(dbDevelopmentItem);
            _db.Add(dbPropertyItem);
            _db.Add(dbLandingItem);

            #endregion Items

            Item returnedItem = null;
            switch (testCheck)
            {
                case "development":
                    returnedItem = _db.GetItem(dbDevelopmentItem.ID);
                    break;

                case "phase":
                    returnedItem = _db.GetItem(dbPhaseItem.ID);
                    break;

                case "property":
                    returnedItem = _db.GetItem(dbPropertyItem.ID);
                    break;

                case "landing":
                    returnedItem = _db.GetItem(dbLandingItem.ID);
                    break;
            }

            return returnedItem;
        }

        private IEnumerable<DynamicsPhasesSearchResultItem> GetPhaseItemsFromIndex()
        {
            return new List<DynamicsPhasesSearchResultItem>
            {
                new DynamicsPhasesSearchResultItem
                {
                    AllTemplates = new List<string> { IdHelper.NormalizeGuid(Templates.DynamicsData.Phase.ID) },
                    Language = "en",
                    PageId = ID.NewID,
                    IsLatestVersion = true,
                    PhaseId = IdHelper.NormalizeGuid(_dynamicsPhaseId),
                    DevelopmentId = IdHelper.NormalizeGuid(_dynamicsDevelopmentId),
                    PhaseMarketingName = "Phase 1"
                },
                new DynamicsPhasesSearchResultItem
                {
                    AllTemplates = new List<string> { IdHelper.NormalizeGuid(Templates.DynamicsData.Phase.ID) },
                    Language = "en",
                    PageId = ID.NewID,
                    IsLatestVersion = true,
                    PhaseId = IdHelper.NormalizeGuid(ID.NewID),
                    DevelopmentId = IdHelper.NormalizeGuid(ID.NewID),
                    PhaseMarketingName = "Phase 2"
                }
            };
        }

        private void SetEmailTemplateItem()
        {
            var dbEmailTemplate =
                new DbItem("RegisterInterestFormEmailTemplate", ID.NewID)
                {
                    new DbField("richText", Templates.RegisterInterestFormEmailTemplate.Fields.BodyRichText)
                    {
                        Value = "Test rte"
                    },
                    new DbField("subject", Templates.RegisterInterestFormEmailTemplate.Fields.Subject)
                    {
                        Value = "subject"
                    },
                    new DbField("from", Templates.RegisterInterestFormEmailTemplate.Fields.From)
                    {
                        Value = "from@a.com"
                    },
                    new DbField("bodyText", Templates.RegisterInterestFormEmailTemplate.Fields.BodyText)
                    {
                        Value = ""
                    }
            };

            _db.Add(dbEmailTemplate);
        }

        private void SetEmailUserTemplateItem()
        {
            var dbEmailUserTemplate =
                new DbItem("RegisterUserInterestFormEmailTemplate", ID.NewID)
                {
                    new DbField("SendingMailToUser", Templates.RegisterInterestUserFormEmailTemplate.Fields.SendingMailToUser)
                    {
                        Value = "1"
                    }
            };

            _db.Add(dbEmailUserTemplate);
        }

        private void SetConfigAndEmailTemplates()
        {
            _db.Configuration.Settings[Constants.RegisterInterestForm.RegisterInterestEmailTemplateSetting] =
                   RegisterInterestFormEmailTemplatePath;
            _db.Configuration.Settings[Constants.RegisterInterestForm.RegisterInterestUserEmailTemplateSetting] =
               RegisterUserInterestFormEmailTemplatePath;
            SetEmailTemplateItem();
            SetEmailUserTemplateItem();
        }

        private void SetSubmitActionData()
        {
            _submitActionData.Name = "SaveFormIntoDynamics";
            _submitActionData.DisplayName = "Save Form Into Dynamics";
            _submitActionData.ErrorMessage = "error";
            _submitActionData.ItemId = ID.NewID.ToString();
        }
    }
}