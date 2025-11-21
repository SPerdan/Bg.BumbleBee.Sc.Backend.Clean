using BG.Feature.Developments.Extension;
using BG.Feature.Developments.Models.SitecoreForms;
using BG.Feature.Developments.Services;
using BG.Feature.Developments.Utils;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Common.Services;
using BG.Foundation.CookiesManager.Services;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.ExternalWebAPI.Services;
using BG.Foundation.Forms.Extensions;
using BG.Foundation.QueryStringsManager.Utils;
using BG.Foundation.SessionManager.Models;
using BG.Foundation.SessionManager.Repositories;
using BG.Foundation.SessionManager.Services;
using BG.Foundation.Utilities.Extensions;
using Newtonsoft.Json;
using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.ExperienceForms.Models;
using Sitecore.ExperienceForms.Processing;
using Sitecore.ExperienceForms.Processing.Actions;
using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BG.Feature.Developments.SitecoreFormsCustomAction
{
    public class SaveFormIntoDynamics : SubmitActionBase<string>
    {
        public SaveFormIntoDynamics(ISubmitActionData submitActionData) : base(submitActionData)
        {
        }

        protected override bool Execute(string data, FormSubmitContext formSubmitContext)
        {
            Assert.ArgumentNotNull(formSubmitContext, nameof(formSubmitContext));

            var currentPage = Context.Item;
            var contextItemIdStr = HttpContext.Current.Request.Params[Foundation.Forms.Constants.SetParametersConstants.ContextItem];

            if (currentPage == null && !string.IsNullOrEmpty(contextItemIdStr))
            {
                currentPage = Context.Site.Database.GetItem(new ShortID(contextItemIdStr).ToID());
            }

            if (currentPage == null)
            {
                Log.Error($"[SavedFormIntoDynamics Action] Error: currentPage is null", this);
                formSubmitContext.Abort();
                return false;
            }

            try
            {
                var formValues = GetRegisterInterestFormValues(currentPage, formSubmitContext);

                var model = formValues.GetRegisterInterestSerializableModel();
                var serializedModel = JsonConvert.SerializeObject(model);
                var emailModel = DevelopmentItemHelper.GetEmailDataModel(formValues);
                var emailUserModel = DevelopmentItemHelper.GetEmailUserDataModel(formValues, formSubmitContext);

                var connectToDynamicsService = GetConnectToDynamicsService();

                connectToDynamicsService?.SendDataToDynamics(serializedModel, emailModel, emailUserModel);

                var sessionManager = new SessionManagerService(new SessionManagerRepository(), new DictionaryExtensions());
                var leadData = new GtmLeadDataModel
                {
                    EnquiryId = "undefined",
                    Email = model.Email,
                    Phone = model.Phone,
                    FirstName = model.FirstName,
                    Lastname = model.Lastname
                };
                sessionManager.SetSessionValue(ref leadData, BG.Foundation.SessionManager.Constants.SessionKeys.GmtLeadDataKey);
            }
            catch (Exception ex)
            {
                Log.Error($"[SavedFormIntoDynamics Action] Error: ", ex, this);
                formSubmitContext.Abort();
                return false;
            }

            return true;
        }

        private static RegisterInterestFormValues GetRegisterInterestFormValues(Item currentPage, FormSubmitContext formSubmitContext)
        {
            var cookieService = GetCookieService();
            var gaCookieValue = cookieService?.GetCookieValue(Foundation.CookiesManager.Constants.CookieSettings.GoogleAnalyticsUniqueUserTracker);

            var formValues = new RegisterInterestFormValues
            {
                Item = currentPage,
                DevelopmentEmail = SitecoreFormsExtension.GetFormFieldValue(Constants.RegisterInterestForm.FormFieldsNames.DevelopmentEmail, formSubmitContext),
                CurrentPageUrl = SitecoreFormsExtension.GetFormFieldValue(Constants.RegisterInterestForm.FormFieldsNames.CurrentPageUrl, formSubmitContext),
                DynamicDevelopmentId = SitecoreFormsExtension.GetFormFieldValue(Constants.RegisterInterestForm.FormFieldsNames.DynamicDevelopmentId, formSubmitContext),
                FirstName = SitecoreFormsExtension.GetFormFieldValue(Constants.RegisterInterestForm.FormFieldsNames.FirstName, formSubmitContext),
                Surname = SitecoreFormsExtension.GetFormFieldValue(Constants.RegisterInterestForm.FormFieldsNames.Surname, formSubmitContext),
                EmailAddress = SitecoreFormsExtension.GetFormFieldValue(Constants.RegisterInterestForm.FormFieldsNames.EmailAddress, formSubmitContext),
                PhoneNoOpt = SitecoreFormsExtension.GetFormFieldValue(Constants.RegisterInterestForm.FormFieldsNames.PhoneNoOpt, formSubmitContext),
                CheckboxRequestViewing = SitecoreFormsExtension.GetCheckBoxValue(Constants.RegisterInterestForm.FormFieldsNames.CheckboxRequestViewing, formSubmitContext),
                CheckBoxCallBack = SitecoreFormsExtension.GetCheckBoxValue(Constants.RegisterInterestForm.FormFieldsNames.CheckBoxCallBack, formSubmitContext),
                CheckboxRequestBrochure = SitecoreFormsExtension.GetCheckBoxValue(Constants.RegisterInterestForm.FormFieldsNames.CheckboxRequestBrochure, formSubmitContext),
                PhoneNoMandatory = SitecoreFormsExtension.GetFormFieldValue(Constants.RegisterInterestForm.FormFieldsNames.PhoneNoMandatory, formSubmitContext),
                CallbackTimeRadioButtons = SitecoreFormsExtension.GetFormFieldValue(Constants.RegisterInterestForm.FormFieldsNames.CallbackTimeRadioButtons, formSubmitContext),
                Brochure = SitecoreFormsExtension.GetFormFieldValue(Constants.RegisterInterestForm.FormFieldsNames.BrochureName, formSubmitContext),
                BrochurePostcode = SitecoreFormsExtension.GetFormFieldValue(Constants.RegisterInterestForm.FormFieldsNames.BrochurePostcode, formSubmitContext),
                FirstAddressLine = SitecoreFormsExtension.GetFormFieldValue(Constants.RegisterInterestForm.FormFieldsNames.FirstAddressLine, formSubmitContext),
                SecondAddressLine = SitecoreFormsExtension.GetFormFieldValue(Constants.RegisterInterestForm.FormFieldsNames.SecondAddressLine, formSubmitContext),
                Town = SitecoreFormsExtension.GetFormFieldValue(Constants.RegisterInterestForm.FormFieldsNames.Town, formSubmitContext),
                County = SitecoreFormsExtension.GetFormFieldValue(Constants.RegisterInterestForm.FormFieldsNames.County, formSubmitContext),
                Postcode = SitecoreFormsExtension.GetFormFieldValue(Constants.RegisterInterestForm.FormFieldsNames.Postcode, formSubmitContext),
                Countries = SitecoreFormsExtension.GetFormFieldValue(Constants.RegisterInterestForm.FormFieldsNames.Countries, formSubmitContext),
                AgreeTerms = SitecoreFormsExtension.GetFormFieldValue(Constants.RegisterInterestForm.FormFieldsNames.AgreeTerms, formSubmitContext),
                ContactAboutNews = SitecoreFormsExtension.GetFormFieldValue(Constants.RegisterInterestForm.FormFieldsNames.ContactAboutNews, formSubmitContext),
                ContactTypeList = SitecoreFormsExtension.GetFormFieldValue(Constants.RegisterInterestForm.FormFieldsNames.ContactTypeList, formSubmitContext),
                VisitType = SitecoreFormsExtension.GetFormFieldValue(Constants.RegisterInterestForm.FormFieldsNames.VisitType, formSubmitContext),
                RecommendFriendEmail = SitecoreFormsExtension.GetFormFieldValue(Constants.RegisterInterestForm.FormFieldsNames.RecommendFriendEmail, formSubmitContext),
                GAClientID = gaCookieValue
            };

            var arrangeViewingDate = SitecoreFormsExtension.GetFormFieldValue(Constants.RegisterInterestForm.FormFieldsNames.ArrangeViewingDate, formSubmitContext);
            formValues.ArrangeViewingDate = !string.IsNullOrWhiteSpace(arrangeViewingDate) ? GetDateTime(arrangeViewingDate) : string.Empty;

            if (currentPage.Template.ID.Equals(Templates.Pages.DevelopmentPage.ID))
            {
                formValues.DevelopmentMarketingName = GetDevelopmentMarketingName(currentPage);
            }
            else if (currentPage.Template.ID.Equals(Templates.Pages.PhasePage.ID))
            {
                formValues.DevelopmentMarketingName = GetDevelopmentMarketingName(currentPage.Parent);
                formValues.PhaseMarketingName = GetPhaseMarketingName(currentPage);
            }
            else if (currentPage.Template.ID.Equals(Templates.Pages.PropertyPage.ID))
            {
                if (QueryStringsHelper.QueryStringContainsKey(Foundation.BumbleBeeScSettings.Constants.QueryStrings.PropertyId))
                {
                    GetPropertyRelatedData(formValues,
                        QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.PropertyId));
                }

                if (QueryStringsHelper.QueryStringContainsKey(Foundation.BumbleBeeScSettings.Constants.QueryStrings.DevelopmentId))
                {
                    GetDevelopmentMarketingNameForPropertyPage(formValues,
                        QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.DevelopmentId));
                }
            }
            else
            {
                var developmentItem = currentPage.Axes.GetAncestors()
                    .FirstOrDefault(x => x.TemplateID.Equals(Templates.Pages.DevelopmentPage.ID));
                formValues.DevelopmentMarketingName = developmentItem != null ? GetDevelopmentMarketingName(developmentItem) : string.Empty;
            }

            var trackingDetailsCookieService = GetTrackingDetailsCookieService();
            if (trackingDetailsCookieService != null)
            {
                formValues.TrackingDetails = trackingDetailsCookieService.GetUtmParams();
            }


            return formValues;
        }

        #region Form methods

        private static string GetDateTime(string dateSelected)
        {
            return DateTime.TryParse(dateSelected, out var date) ? date.ToString(Constants.RegisterInterestForm.DateDocFormatter) : string.Empty;
        }

        protected override bool TryParse(string value, out string target)
        {
            target = string.Empty;
            return true;
        }

        #endregion Form methods

        #region Development related methods

        private static void GetDevelopmentMarketingNameForPropertyPage(RegisterInterestFormValues formValues, string developmentShortId)
        {
            if (string.IsNullOrWhiteSpace(developmentShortId))
            {
                formValues.DevelopmentMarketingName = string.Empty;
            }

            var developmentId = GetNormalId(developmentShortId);

            var development = !ID.IsNullOrEmpty(developmentId) ? ItemExtensions.GetItemById(developmentId) : null;

            formValues.DevelopmentMarketingName = development != null ? GetDevelopmentMarketingName(development) : string.Empty;
        }

        private static string GetDevelopmentMarketingName(Item developmentItem)
        {
            var developmentDynamicImportedDevelopment =
                developmentItem.Fields[Templates.Pages.DevelopmentPage.Fields.RelatedDevelopment]?.Value;

            ID.TryParse(developmentDynamicImportedDevelopment, out var dynamicsDevelopmentId);

            var importedDevelopment = !ID.IsNullOrEmpty(dynamicsDevelopmentId)
                ? ItemExtensions.GetItemById(dynamicsDevelopmentId)
                : null;

            return importedDevelopment != null
                ? importedDevelopment.Fields[Templates.DynamicsData.Development.Fields.DevelopmentMarketingName]?.Value : string.Empty;
        }

        private static string GetPhaseMarketingNameFromSearchQuery(string dynamicsPhaseId)
        {
            var dynamicsPhasesSearchService = GetDynamicsPhasesSearchService() ?? new DynamicsPhasesSearchService();
            var dynamicsPhaseQuery = Helper.BuildDynamicsPhasesQuery(dynamicsPhaseId);
            var dynamicsPhase = dynamicsPhasesSearchService.SearchDynamicsPhase(dynamicsPhaseQuery);

            var dynamicsPhaseMarketingName = dynamicsPhase != null ? dynamicsPhase.PhaseMarketingName : string.Empty;

            return dynamicsPhaseMarketingName;
        }

        private static string GetPhaseMarketingName(Item phaseItem)
        {
            var phaseDynamicImportedDevelopment =
                phaseItem.Fields[Templates.Pages.PhasePage.Fields.RelatedPhase]?.Value;

            ID.TryParse(phaseDynamicImportedDevelopment, out var dynamicsPhaseId);

            var importedPhase = !ID.IsNullOrEmpty(dynamicsPhaseId) ? ItemExtensions.GetItemById(dynamicsPhaseId) : null;

            return importedPhase != null
                ? importedPhase.Fields[Templates.DynamicsData.Phase.Fields.PhaseMarketingName]?.Value
                : string.Empty;
        }

        private static void GetPropertyRelatedData(RegisterInterestFormValues formValues, string propertyShortId)
        {
            if (string.IsNullOrWhiteSpace(propertyShortId))
            {
                formValues.PropertyPlotCode = string.Empty;
                formValues.PropertySiteCode = string.Empty;
                formValues.PhaseMarketingName = string.Empty;
            }

            var propertyId = GetNormalId(propertyShortId);

            var property = !ID.IsNullOrEmpty(propertyId) ? ItemExtensions.GetItemById(propertyId) : null;

            if (property == null)
            {
                return;
            }

            var propertyPlotCode = property.Fields[Templates.DynamicsData.Property.Fields.PlotCode]?.Value;
            formValues.PropertyPlotCode =
                !string.IsNullOrWhiteSpace(propertyPlotCode) ? propertyPlotCode : string.Empty;

            var propertySiteCode = property.Fields[Templates.DynamicsData.Property.Fields.SiteCode]?.Value;
            formValues.PropertySiteCode = !string.IsNullOrWhiteSpace(propertySiteCode) ? propertySiteCode : string.Empty;

            var dynamicsPhaseId = property.Fields[Templates.DynamicsData.Property.Fields.PhaseID]?.Value;
            formValues.PhaseMarketingName = !string.IsNullOrWhiteSpace(dynamicsPhaseId)
                ? GetPhaseMarketingNameFromSearchQuery(dynamicsPhaseId)
                : string.Empty;
        }

        private static ID GetNormalId(string shortIdValue)
        {
            if (!string.IsNullOrWhiteSpace(shortIdValue) && ShortID.TryParse(shortIdValue, out var shortId))
            {
                return shortId.ToID();
            }

            return null;
        }

        #endregion Development related methods

        #region Services

        private static IConnectToDynamicsServices GetConnectToDynamicsService()
        {
            return DependencyResolver.Current.GetService<IConnectToDynamicsServices>();
        }

        private static ICookiesService GetCookieService()
        {
            return DependencyResolver.Current.GetService<ICookiesService>();
        }

        private static IDynamicsPhasesSearchService GetDynamicsPhasesSearchService()
        {
            return DependencyResolver.Current.GetService<IDynamicsPhasesSearchService>();
        }

        private static ITrackingDetailsCookieService GetTrackingDetailsCookieService()
        {
            return DependencyResolver.Current.GetService<ITrackingDetailsCookieService>();
        }

        #endregion Services
    }
}