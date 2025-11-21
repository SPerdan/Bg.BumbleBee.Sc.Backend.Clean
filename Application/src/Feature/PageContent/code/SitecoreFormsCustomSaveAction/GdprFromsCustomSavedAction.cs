using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BG.Feature.PageContent.Extension;
using BG.Feature.PageContent.Models.SitecoreForms;
using BG.Foundation.ExternalWebAPI.Services;
using BG.Foundation.Forms.Extensions;
using Newtonsoft.Json;
using Sitecore;
using Sitecore.Data;
using Sitecore.Diagnostics;
using Sitecore.ExperienceForms.Models;
using Sitecore.ExperienceForms.Mvc.Models.Fields;
using Sitecore.ExperienceForms.Processing;
using Sitecore.ExperienceForms.Processing.Actions;

namespace BG.Feature.PageContent.SitecoreFormsCustomSaveAction
{
    public class GdprFromsCustomSavedAction : SubmitActionBase<string>
    {
        public GdprFromsCustomSavedAction(ISubmitActionData submitActionData) : base(submitActionData)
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
                var formValues = GetRegisterInterestFormValues(formSubmitContext);

                var model = formValues.GetRegisterInterestSerializableModel();
                var serializedModel = JsonConvert.SerializeObject(model);
               
                var connectToDynamicsService = GetConnectToDynamicsService();

                connectToDynamicsService?.SendDataToDynamics(serializedModel);
            }
            catch (Exception ex)
            {
                Log.Error($"[SavedGDPRFormIntoDynamics Action] Error: ", ex, this);
                formSubmitContext.Abort();
                return false;
            }

            return true;
        }

        private static GdprFormValues GetRegisterInterestFormValues(FormSubmitContext formSubmitContext)
        {
            var formValues = new GdprFormValues
            {
                EmailAddress = SitecoreFormsExtension.GetFormFieldValue(Constants.GdprFormFields.FormFieldsNames.EmailAddress, formSubmitContext),
                AgreeTerms = SitecoreFormsExtension.GetFormFieldValue(Constants.GdprFormFields.FormFieldsNames.AgreeTerms, formSubmitContext),
                ContactTypeList = SitecoreFormsExtension.GetFormFieldValue(Constants.GdprFormFields.FormFieldsNames.ContactTypeList, formSubmitContext)
            };
            
           return formValues;
        }

        protected override bool TryParse(string value, out string target)
        {
            target = string.Empty;
            return true;
        }

        private static IConnectToDynamicsServices GetConnectToDynamicsService()
        {
            return DependencyResolver.Current.GetService<IConnectToDynamicsServices>();
        }

    }
}