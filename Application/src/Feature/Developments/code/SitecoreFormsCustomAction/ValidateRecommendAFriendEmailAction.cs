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
    public class ValidateRecommendAFriendEmailAction : ValidateFieldsBaseAction
    {
        private IDictionaryExtensions _dictionaryService =>
            DependencyResolver.Current.GetService<IDictionaryExtensions>();

        public ValidateRecommendAFriendEmailAction(ISubmitActionData submitActionData) : base(submitActionData)
        {
        }

        protected override bool Execute(string data, FormSubmitContext formSubmitContext)
        {
            var emailAddress = SitecoreFormsExtension.GetFormFieldValue(Constants.RegisterInterestForm.FormFieldsNames.EmailAddress, formSubmitContext);
            var recommendFriendEmailAddress = SitecoreFormsExtension.GetFormFieldValue(Constants.RegisterInterestForm.FormFieldsNames.RecommendFriendEmail, formSubmitContext);
            if (!emailAddress.Equals(recommendFriendEmailAddress, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            var errorStringBuilder = new StringBuilder();
            errorStringBuilder.AppendFormat(_dictionaryService.Dictionary("/RegisterInterestForm/RecommendAFriendEmailError", "{0} and {1} must be different"),
                ((StringInputViewModel)SitecoreFormsExtension.GetFieldByName(Constants.RegisterInterestForm.FormFieldsNames.RecommendFriendEmail, formSubmitContext.Fields)).PlaceholderText,
                ((StringInputViewModel)SitecoreFormsExtension.GetFieldByName(Constants.RegisterInterestForm.FormFieldsNames.EmailAddress, formSubmitContext.Fields)).PlaceholderText);

            SetErrorMessage(errorStringBuilder.ToString());

            return false;
        }
    }
}