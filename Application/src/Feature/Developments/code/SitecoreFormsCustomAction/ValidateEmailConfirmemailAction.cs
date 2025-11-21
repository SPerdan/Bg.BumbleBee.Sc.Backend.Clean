using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.Forms.Extensions;
using Sitecore.ExperienceForms.Models;
using Sitecore.ExperienceForms.Mvc.Models.Fields;
using Sitecore.ExperienceForms.Processing;
using System;
using System.Text;
using System.Web.Mvc;

namespace BG.Feature.Developments.SitecoreFormsCustomAction
{
    public class ValidateEmailConfirmEmailAction : ValidateFieldsBaseAction
    {
        private IDictionaryExtensions _dictionaryService =>
            DependencyResolver.Current.GetService<IDictionaryExtensions>();

        public ValidateEmailConfirmEmailAction(ISubmitActionData submitActionData) : base(submitActionData) { }

        protected override bool Execute(string data, FormSubmitContext formSubmitContext)
        {
            var emailAddress = SitecoreFormsExtension.GetFormFieldValue(Constants.RegisterInterestForm.FormFieldsNames.EmailAddress, formSubmitContext);
            var confirmEmailAddress = SitecoreFormsExtension.GetFormFieldValue(Constants.RegisterInterestForm.FormFieldsNames.ConfirmEmail, formSubmitContext);
            if (emailAddress.Equals(confirmEmailAddress, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            var errorStringBuilder = new StringBuilder();
            errorStringBuilder.AppendFormat(_dictionaryService.Dictionary("/RegisterInterestForm/EmailConfirmEmailError", "{0} and {1}  values does not match"),
                ((InputViewModel<string>)SitecoreFormsExtension.GetFieldByName(Constants.RegisterInterestForm.FormFieldsNames.EmailAddress, formSubmitContext.Fields)).Title,
                ((InputViewModel<string>)SitecoreFormsExtension.GetFieldByName(Constants.RegisterInterestForm.FormFieldsNames.ConfirmEmail, formSubmitContext.Fields)).Title);

            SetErrorMessage(errorStringBuilder.ToString());
            
            return false;
        }
    }
}