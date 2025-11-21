using BG.Feature.Developments.Extension;
using BG.Feature.Developments.Models.SitecoreForms;
using BG.Foundation.CookiesManager.Services;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.ExternalWebAPI.Services;
using BG.Foundation.Forms.Extensions;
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
using System.Web;
using System.Web.Mvc;

namespace BG.Feature.Developments.SitecoreFormsCustomAction
{
    public class SavePortfolioRequestFormIntoDynamics : SubmitActionBase<string>
    {
        public SavePortfolioRequestFormIntoDynamics(ISubmitActionData submitActionData) : base(submitActionData)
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
                Log.Error($"[SavedPortfolioRequestFormIntoDynamics Action] Error: currentPage is null", this);
                formSubmitContext.Abort();
                return false;
            }

            try
            {
                var userEmailTemplatePath = Sitecore.Configuration.Settings.GetSetting(Constants.PortfolioRequestForm.PortfolioRequestUserEmailTemplateSetting);
                var userEmailMessageTemplateItem = Foundation.BumbleBeeScSettings.Extensions.ItemExtensions.GetItemByPath(userEmailTemplatePath, false);

                var formValues = GetPortfolioRequestFormValues(currentPage, formSubmitContext, userEmailMessageTemplateItem);

                var model = formValues.GetPortfolioRequestSerializableModel(userEmailMessageTemplateItem);
                var serializedModel = JsonConvert.SerializeObject(model);
                var emailModel = DevelopmentItemHelper.GetPortfolioRequestEmailDataModel(formValues);
                var emailUserModel = DevelopmentItemHelper.GetPortfolioRequestEmailUserDataModel(formValues, userEmailMessageTemplateItem, formSubmitContext);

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
                Log.Error($"[SavedPortfolioRequestFormIntoDynamics Action] Error: ", ex, this);
                formSubmitContext.Abort();
                return false;
            }

            return true;
        }

        private static PortfolioRequestFormValues GetPortfolioRequestFormValues(Item currentPage, FormSubmitContext formSubmitContext, Item emailMessageTemplateItem)
        {
            var cookieService = GetCookieService();
            var gaCookieValue = cookieService?.GetCookieValue(Foundation.CookiesManager.Constants.CookieSettings.GoogleAnalyticsUniqueUserTracker);

            var formValues = new PortfolioRequestFormValues
            {
                Item = currentPage,
                DynamicDevelopmentId = emailMessageTemplateItem[Templates.PortfolioRequestFormEmailTemplate.Fields.DevId],
                FirstName = SitecoreFormsExtension.GetFormFieldValue(Constants.PortfolioRequestForm.FormFieldsNames.FirstName, formSubmitContext),
                Surname = SitecoreFormsExtension.GetFormFieldValue(Constants.PortfolioRequestForm.FormFieldsNames.Surname, formSubmitContext),
                EmailAddress = SitecoreFormsExtension.GetFormFieldValue(Constants.PortfolioRequestForm.FormFieldsNames.EmailAddress, formSubmitContext),
                PhoneNoOpt = SitecoreFormsExtension.GetFormFieldValue(Constants.PortfolioRequestForm.FormFieldsNames.PhoneNoOpt, formSubmitContext),
                PhoneNoMandatory = SitecoreFormsExtension.GetFormFieldValue(Constants.PortfolioRequestForm.FormFieldsNames.PhoneNoMandatory, formSubmitContext),
                FirstAddressLine = SitecoreFormsExtension.GetFormFieldValue(Constants.PortfolioRequestForm.FormFieldsNames.FirstAddressLine, formSubmitContext),
                SecondAddressLine = SitecoreFormsExtension.GetFormFieldValue(Constants.PortfolioRequestForm.FormFieldsNames.SecondAddressLine, formSubmitContext),
                Town = SitecoreFormsExtension.GetFormFieldValue(Constants.PortfolioRequestForm.FormFieldsNames.Town, formSubmitContext),
                County = SitecoreFormsExtension.GetFormFieldValue(Constants.PortfolioRequestForm.FormFieldsNames.County, formSubmitContext),
                Postcode = SitecoreFormsExtension.GetFormFieldValue(Constants.PortfolioRequestForm.FormFieldsNames.PostCode, formSubmitContext),
                Countries = SitecoreFormsExtension.GetFormFieldValue(Constants.PortfolioRequestForm.FormFieldsNames.Countries, formSubmitContext),
                ContactTypeList = SitecoreFormsExtension.GetFormFieldValue(Constants.PortfolioRequestForm.FormFieldsNames.ContactTypeList, formSubmitContext),
                PortfolioType = SitecoreFormsExtension.GetFormFieldValue(Constants.PortfolioRequestForm.FormFieldsNames.PortfolioType, formSubmitContext),
                GAClientID = gaCookieValue
            };

            var trackingCookieValue = cookieService?.GetCookieValue(Foundation.CookiesManager.Constants.CookieSettings.TrackingDetailsCookie.Name);
            var cleanCookieValue = SiteHtmlHelper.InputEscapedText(trackingCookieValue, Constants.PortfolioRequestForm.RegexRuleForTrackingCookie);
            formValues.TrackingDetails = cleanCookieValue;

            return formValues;
        }

        #region Form methods

        protected override bool TryParse(string value, out string target)
        {
            target = string.Empty;
            return true;
        }

        #endregion Form methods

        #region Services

        private static IConnectToDynamicsServices GetConnectToDynamicsService()
        {
            return DependencyResolver.Current.GetService<IConnectToDynamicsServices>();
        }

        private static ICookiesService GetCookieService()
        {
            return DependencyResolver.Current.GetService<ICookiesService>();
        }

        #endregion Services
    }
}